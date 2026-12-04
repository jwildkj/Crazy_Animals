using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[System.Serializable]
public class Category
{
    [SerializeField] public List<ProductData> products = new List<ProductData>();
}
[System.Serializable]
public class SpriteGroup
{
    [SerializeField] public string GroupName;
    [SerializeField] public List<Sprite> sprites = new List<Sprite>();
}

public class Resourcemanager : MonoBehaviour
{
    public static Resourcemanager instance;
    [Header("Customers")]
    [Space(20)]
    public CustomerData[] allCustomers;

    [Header("Recipes")]
    [Space(20)]
    public RecipeData[] allRecipes;
    public Dictionary<string, RecipeData> recipeLookUp = new Dictionary<string, RecipeData>();
    public RecipeData[] FailedDrinks = new RecipeData[2];

    [Header("Products")]
    [Space(20)]
    public ProductData[] ApplyedProduct = new ProductData[(int)CATEGORY.END]; //현재 적용된 템
    public ProductData[] Starters = new ProductData[(int)CATEGORY.END]; //기본템
    public Dictionary<string, bool> NametoOwned = new Dictionary<string, bool>(); //이름 -> 보유 여부
    
    //여기부턴 그냥 정렬 다른 데이터들
    public ProductData[] AllProducts; //모든 상품
    public Dictionary<string, ProductData> NametoProducts = new Dictionary<string, ProductData>(); //이름 -> 상품
    public Dictionary<string, int> NametoPrice = new Dictionary<string, int>(); //이름 -> 가격
    public Category[] CategoryOrderedProducts = new Category[(int)CATEGORY.END]; //카테고리별 정렬된 상품

    [Header("Sounds")]
    [Space(20)]
    public List<AudioClip> BGM;
    public List<AudioClip> SFX;
    private Dictionary<string, int> SFXNameIdx = new Dictionary<string, int>();

    [Header("Sprites")]
    [Space(20)]
    public SpriteGroup[] sprites;
    private Dictionary<string, int> GroupNameIdx = new Dictionary<string, int>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        allCustomers = Resources.LoadAll<CustomerData>("Customers");
        allCustomers = allCustomers.OrderBy(x => x.CustomerID).ToArray();

        allRecipes = Resources.LoadAll<RecipeData>("Recipes");

        foreach (var recipe in allRecipes)
        {
            recipeLookUp.Add(GenerateKey(recipe.requiredBases, recipe.requiredToppings), recipe);
        }

        AllProducts = Resources.LoadAll<ProductData>("Products");

        foreach (var product in AllProducts)
        {
            NametoProducts.Add(product.name, product);
            NametoPrice.Add(product.name, product.Price);
            NametoOwned.Add(product.name, false);

            CategoryOrderedProducts[(int)product.Category].products.Add(product);
        }

        for (int i = 0; i < Starters.Length; i++)
        {
            if (null != Starters[i]) NametoOwned[Starters[i].name] = true;
        }
        Starters.CopyTo(ApplyedProduct, 0);

        AudioClip[] bgms = Resources.LoadAll<AudioClip>("Sounds/BGM");
        foreach (var item in bgms) BGM.Add(item);
        AudioClip[] vfxs = Resources.LoadAll<AudioClip>("Sounds/VFX");
        for(int i = 0; i < vfxs.Length;i++)
        {
            SFX.Add(vfxs[i]);
            SFXNameIdx.Add(vfxs[i].name, i);
        }


        for (int i = 0;i < sprites.Length;i++) {
            GroupNameIdx.Add(sprites[i].GroupName, i);
        }

    }

    string GenerateKey(List<BASE> bases, List<TOPPING> toppings)
    {
        bases.Sort();
        toppings.Sort();
        return $"B:{string.Join(",", bases)}|T:{string.Join(",", toppings)}";
    }

    public Sprite GetSprite(string _groupname, int _idx)
    {
        return sprites[GroupNameIdx[_groupname]].sprites[_idx];
    }

    public AudioClip GetSFX(string _name)
    {
        return SFX[SFXNameIdx[_name]];
    }
}
