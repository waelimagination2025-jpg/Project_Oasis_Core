// احفظ الملف بدقة باسم: src/core/OasisCraftingRecipeMatrix.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Oasis.Core.Crafting
{
    public struct CraftingIngredient
    {
        public string ItemId { get; set; }
        public int RequiredQuantity { get; set; }
    }

    public class CraftingRecipeProfile
    {
        public string RecipeId { get; set; }
        public string ResultItemId { get; set; }
        public int ResultCount { get; set; }
        public List<CraftingIngredient> RequiredIngredients { get; set; }
        public int KarmaCostRequirement { get; set; }
    }

    public sealed class OasisCraftingRecipeMatrix
    {
        private readonly ConcurrentDictionary<string, CraftingRecipeProfile> _globalRecipeBook = new ConcurrentDictionary<string, CraftingRecipeProfile>();

        public OasisCraftingRecipeMatrix()
        {
            RegisterCoreFairytaleRecipes();
        }

        private void RegisterCoreFairytaleRecipes()
        {
            // 1. وصفة صياغة أداة الحصاد الفاخرة لـ مزارع الواحة
            RegisterNewRecipe(new CraftingRecipeProfile
            {
                RecipeId = "RECIPE_GOLDEN_HOE",
                ResultItemId = "ITEM_GOLDEN_HOE",
                ResultCount = 1,
                KarmaCostRequirement = 15,
                RequiredIngredients = new List<CraftingIngredient>
                {
                    new CraftingIngredient { ItemId = "ITEM_WOODEN_STICK", RequiredQuantity = 2 },
                    new CraftingIngredient { ItemId = "ITEM_GOLD_NUGGET", RequiredQuantity = 3 }
                }
            });

            // 2. وصفة دمج مجسم قصر المرايا الكرتوني المجهّز لأمازون KDP والميرش
            RegisterNewRecipe(new CraftingRecipeProfile
            {
                RecipeId = "RECIPE_MIRROR_PALACE_MESH",
                ResultItemId = "ITEM_MIRROR_PALACE_3D",
                ResultCount = 1,
                KarmaCostRequirement = 50,
                RequiredIngredients = new List<CraftingIngredient>
                {
                    new CraftingIngredient { ItemId = "ITEM_MAGIC_CRYSTAL", RequiredQuantity = 5 },
                    new CraftingIngredient { ItemId = "ITEM_SILVER_INGOT", RequiredQuantity = 2 }
                }
            });
        }

        public void RegisterNewRecipe(CraftingRecipeProfile profile)
        {
            if (profile != null && !string.IsNullOrEmpty(profile.RecipeId))
            {
                _globalRecipeBook.TryAdd(profile.RecipeId, profile);
            }
        }

        /// <summary>
        /// معالجة دمج العناصر والحدادة (Process Autonomous Crafting):
        /// فحص وتأكيد وفرز المكونات المادية محلياً، وحظر عمليات توليد الموارد غير الشرعية [1، 2]
        /// </summary>
        public bool TryExecuteCraftingTransaction(string recipeId, Dictionary<string, int> playerInventorySnapshot, int playerCurrentKarma, out List<CraftingIngredient> consumedIngredients, out string resultItemId, out int resultCount)
        {
            consumedIngredients = null;
            resultItemId = null;
            resultCount = 0;

            if (!_globalRecipeBook.TryGetValue(recipeId, out var recipe))
            {
                Console.WriteLine($"[CRAFTING MATRIX] 🚨 خطأ: الوصفة المستهدفة [{recipeId}] غير مسجلة.");
                return false;
            }

            // فحص شروط الكرمة والطاقة الكونية المقفلة بالسكربت الماستر [1، 2]
            if (playerCurrentKarma < recipe.KarmaCostRequirement)
            {
                Console.WriteLine("[CRAFTING MATRIX] حظر أمني: طاقة الكرمة الحالية غير كافية لإتمام عملية الصياغة.");
                return false;
            }

            // التحقق الهيكلي من توفر كافة المواد الخام بالكميات المطلوبة داخل مخزن اللاعب
            foreach (var ingredient in recipe.RequiredIngredients)
            {
                if (!playerInventorySnapshot.TryGetValue(ingredient.ItemId, out int availableQty) || availableQty < ingredient.RequiredQuantity)
                {
                    Console.WriteLine($"[CRAFTING MATRIX] فشل الدمج: المادة الخام [{ingredient.ItemId}] نقص بالكمية.");
                    return false;
                }
            }

            // في حال اجتياز بوابات الأمان، يتم تمرير المخرجات لـ تصفير كاش الرام والمزامنة الفورية [1، 2]
            consumedIngredients = recipe.RequiredIngredients;
            resultItemId = recipe.ResultItemId;
            resultCount = recipe.ResultCount;

            Console.WriteLine($"[CRAFTING MATRIX] 👑 [SUCCESS] تم دمج وصياغة منتج [{resultItemId}] بنجاح كوني كاش صامت!");
            return true;
        }

        public bool TryGetRecipe(string recipeId, out CraftingRecipeProfile recipe)
        {
            return _globalRecipeBook.TryGetValue(recipeId, out recipe);
        }
    }
}
