using System;
using System.Collections.Generic;
using System.Linq;
using ExileCore.PoEMemory.Components;
using ExileCore.PoEMemory.Elements.InventoryElements;
using ExileCore.PoEMemory;
using ExileCore.Shared.Enums;
using ExileCore;
using ExileCore.Shared.Helpers;
using ExileCore.PoEMemory.MemoryObjects;
using ExileCore.PoEMemory.Elements;
using SharpDX;
using ExileCore.Shared.Interfaces;
using System.Text.RegularExpressions;
using ExileCore.Shared.AtlasHelper;
namespace ExileMaps_POE1;

public class ExileMaps_POE1 : BaseSettingsPlugin<ExileMaps_POE1Settings>
{
    public AtlasPanel Atlas => GameController.IngameState.IngameUi.Atlas;

    // Use the Completion count as the reference point
    public Element ReferencePoint =>
        Atlas.FindChildRecursive(e =>
            !string.IsNullOrEmpty(e.Text) &&
            Regex.IsMatch(e.Text, @"^\d{1,3}/\d{1,3}$"));

    

    public ExileMaps_POE1() 
    {
        Name = "Exile Maps";
    }

    // Use a Dictionary for fast lookup by (X, Y) coordinates
    public Dictionary<(int X, int Y), MapCacheItem> MapCache { get; } = new();

    // Helper method to get a map by coordinates
    public bool TryGetMap(int x, int y, out MapCacheItem map)
    {
        return MapCache.TryGetValue((x, y), out map);
    }

    // Helper method to add or update a map in the cache
    public void SetMap(int x, int y, MapCacheItem map)
    {
        MapCache[(x, y)] = map;
    }

    public override bool Initialise()
    {
        //Perform one-time initialization here

        //Maybe load you custom config (only do so if builtin settings are inadequate for the job)
        //var configPath = Path.Join(ConfigDirectory, "custom_config.txt");
        //if (File.Exists(configPath))
        //{
        //    var data = File.ReadAllText(configPath);
        //}

        return true;
    }

    public override Job Tick()
    {
        //Perform non-render-related work here, e.g. position calculation.
        //This method is still called on every frame, so to really gain
        //an advantage over just throwing everything in the Render method
        //you have to return a custom job, but this is a bit of an advanced technique
        //here's how, just in case:
        //return new Job($"{nameof(ExileMaps_POE1)}MainJob", () =>
        //{
        //    var a = Math.Sqrt(7);
        //});

        //otherwise, just run your code here
        //var a = Math.Sqrt(7);
        Element hoverElement = GameController.IngameState.UIHoverElement;
        if (IsMapHovered(hoverElement))
        {
            var referenceCenter = ReferencePoint.GetClientRect().Center;
            var hoverCenter = hoverElement.GetClientRect().Center;
            var adjustedX = (int)((hoverCenter.X - referenceCenter.X) / ReferencePoint.Scale);
            var adjustedY = (int)((hoverCenter.Y - referenceCenter.Y) / ReferencePoint.Scale);

            var tooltip = hoverElement.Tooltip;
            int tier = 0;
            var tierText = tooltip.FindChildRecursive(e => e.Text?.StartsWith("Tier") == true)?.Text;
            if (!string.IsNullOrEmpty(tierText))
                int.TryParse(tierText.Replace("Tier ", ""), out tier);

            var title = tooltip.GetChildAtIndex(1)?.GetChildAtIndex(0)?.TextNoTags ?? "Unknown Map";
            SetMap(adjustedX, adjustedY, new MapCacheItem { Title = title, Tier = tier });
            
        }
        
        return null;
    }

    private bool IsMapHovered(Element hoverElement)
    {
        return hoverElement != null &&
               hoverElement.Parent != null &&
               hoverElement.Parent.PathFromRoot != null &&
               hoverElement.PathFromRoot.Contains("Atlas") &&
               hoverElement.Width == 53 && hoverElement.Height == 53;
    }

    public override void Render()
    {
        if (!Atlas.IsVisible)
            return;

        if (ReferencePoint != null)
        {
            var radius = 10f;
            var color = Color.Red;
            var thickness = 3;

            Graphics.DrawCircle(new(ReferencePoint.GetClientRect().Center.X, ReferencePoint.GetClientRect().Center.Y), radius, color, thickness);
        }

        foreach (var ((x, y), map) in MapCache)
        {
            if (!string.IsNullOrEmpty(map.Title))
            {
            var refCenter = ReferencePoint.GetClientRect().Center;
            var scale = ReferencePoint.Scale;
            var pos = new Vector2(refCenter.X + x * scale, refCenter.Y + y * scale);
            Graphics.DrawText(map.Title, pos, Color.White, 16, FontAlign.Center);
            }
        }


    }
}