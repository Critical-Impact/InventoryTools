using System;
using System.Collections.Generic;
using System.Linq;
using AllaganLib.GameSheets.Caches;
using AllaganLib.GameSheets.ItemSources;
using AllaganLib.GameSheets.Sheets;
using CriticalCommonLib.Models;
using CriticalCommonLib.Services.Mediator;
using DalaMock.Host.Mediator;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Bindings.ImGui;
using InventoryTools.Compendium.Types;
using InventoryTools.Mediator;

namespace InventoryTools.Logic.ItemRenderers;

public class ItemGearsetUseRenderer : ItemInfoRenderer<ItemGearsetSource>
{
    public ItemGearsetUseRenderer(ItemSheet itemSheet, MapSheet mapSheet, ITextureProvider textureProvider,
        IDalamudPluginInterface dalamudPluginInterface) : base(textureProvider, dalamudPluginInterface, itemSheet, mapSheet)
    {
    }

    public override RendererType RendererType => RendererType.Use;
    public override ItemInfoType Type => ItemInfoType.Gearset;
    public override string SingularName => "Gearset";
    public override string HelpText => "Is this item part of a gearset?";

    public override bool ShouldGroup => true;

    public override Func<ItemSource, (Type, uint)>? RelatedType => source =>
    {
        var asSource = AsSource(source);
        return (asSource.Gearset.GetType(), (uint)asSource.GearsetIndex);
    };

    public override Func<ItemSource, List<MessageBase>?>? OnClick => source =>
    {
        var asSource = AsSource(source);
        return [new OpenCompendiumViewByTypeMessage(typeof(GearsetCompendiumType), (uint)asSource.GearsetIndex)];
    };

    public override Action<ItemSource> DrawTooltip => source =>
    {
        var asSource = AsSource(source);
        if (asSource.SetItems.Count > 1)
        {
            ImGui.Text("Set Name: " +  asSource.Gearset.Name);
            this.DrawItems("Set Items:", asSource.RelatedItems.First().Value);
        }
    };

    public override Func<ItemSource, string> GetName => source => AsSource(source).Gearset.Name;
    public override Func<ItemSource, int> GetIcon => gearset => Icons.ArmorIcon;

    public override Func<ItemSource, string> GetDescription => source =>
    {
        var asSource = AsSource(source);
        return "Contains " + string.Join(", ", asSource.SetItems.Select(c => c.NameString));
    };
}