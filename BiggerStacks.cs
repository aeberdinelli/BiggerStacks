using ModAPI.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TheForest.Items;
using TheForest.Items.Inventory;
using TheForest.Utils;
using UnityEngine;
using System.Reflection;
using System.Text.RegularExpressions;

namespace pepe123
{
    public class BiggerStacks : MonoBehaviour
    {
        [ExecuteOnGameStart]
        private static void AddMeToScene()
        {
            GameObject game = new GameObject("pepe123");

            DontDestroyOnLoad(game);

            game.AddComponent<BiggerStacks>();
        }

        private void Start()
        {
            StartCoroutine(ApplyWhenReady());
        }

        private IEnumerator ApplyWhenReady()
        {
            while (ItemDatabase.Items == null || ItemDatabase.Items.Length == 0)
            {
                yield return null;
            }

            ApplyStackChange("Dynamite", 15);
            ApplyStackChange("Rock", 15);
        }

        private void ApplyStackChange(string itemName, int newMax)
        {
            var item = ItemDatabase.Items.FirstOrDefault(
                i => string.Equals(i._name, itemName, StringComparison.OrdinalIgnoreCase)
            );

            if (item == null)
            {
                Debug.Log($"[RealisticStacks] Item not found: {itemName}");
                return;
            }

            if (TrySetMaxAmount(item, newMax))
            {
                Debug.Log($"[RealisticStacks] Set {item._name} max to {newMax}");
                return;
            }

            Debug.Log($"[RealisticStacks] Failed to set max for {item._name} (field/property not found or not writable).");
        }

        private bool TrySetMaxAmount(Item item, int newMax)
        {
            var t = item.GetType();

            var prop = t.GetProperty("MaxAmount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(item, newMax, null);
                return true;
            }

            var field = t.GetField("MaxAmount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(item, newMax);
                return true;
            }

            field = t.GetField("_maxAmount", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(item, newMax);
                return true;
            }

            field = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .FirstOrDefault(f => f.FieldType == typeof(int) && f.Name.IndexOf("max", StringComparison.OrdinalIgnoreCase) >= 0);

            if (field == null)
            {
                return false;
            }

            field.SetValue(item, newMax);
            return true;
        }
    }
}
