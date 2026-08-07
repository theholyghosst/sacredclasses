using System;
using System.Linq;
using System.Net.Http.Headers;
using sacredlib.src;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.API.Util;

#nullable disable

namespace sacredlib.src
{
    public class FlowerSeedBag : Item
    {
        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
        {
            if (blockSel == null || (byEntity?.World) == null)
            {
                base.OnHeldInteractStart(slot, byEntity, blockSel, entitySel, firstEvent, ref handling);
                return;
            }

            //add if statement for cattails and custom textures
            string ID = sacredlibModSystem.MOD_ID;

            // safely get variant "type" (fallback to "default" if missing)
            string seedType = Variant != null && Variant.ContainsKey("type") ? Variant["type"] : "default";
            Block seedingBlock = byEntity.World.GetBlock(AssetLocation.Create("flower-seedling-" + seedType, ID));

            if (seedingBlock != null)
            {
                IPlayer byPlayer = null;
                if (byEntity is EntityPlayer ep) byPlayer = byEntity.World.PlayerByUid(ep.PlayerUID);

                blockSel = blockSel.Clone();
                blockSel.Position.Up();

                string failureCode = "";

                if (!seedingBlock.TryPlaceBlock(api.World, byPlayer, slot.Itemstack, blockSel, ref failureCode))
                {
                    if (api is ICoreClientAPI capi && failureCode != null && failureCode != "__ignore__")
                    {
                        capi.TriggerIngameError(this, failureCode, Lang.Get("placefailure-" + failureCode));
                    }
                }
                else
                {
                    BlockPos pos = blockSel.Position;
                    byEntity.World.PlaySoundAt(new AssetLocation("sounds/block/dirt1"), blockSel.Position.X + 0.5f, blockSel.Position.InternalY, blockSel.Position.Z + 0.5f, byPlayer);

                    ((byEntity as EntityPlayer)?.Player as IClientPlayer)?.TriggerFpAnimation(EnumHandInteract.HeldItemInteract);

                    if (byPlayer?.WorldData?.CurrentGameMode != EnumGameMode.Creative)
                    {
                        slot.TakeOut(1);
                        slot.MarkDirty();
                    }
                }
                handling = EnumHandHandling.PreventDefault;
            }
        }

        public override WorldInteraction[] GetHeldInteractionHelp(ItemSlot inSlot)
        {
            var baseHelp = base.GetHeldInteractionHelp(inSlot) ?? Array.Empty<WorldInteraction>();
            var mine = new WorldInteraction[] {
                new() {
                    ActionLangCode = "heldhelp-plant",
                    MouseButton = EnumMouseButton.Right
                }
            };

            return mine.Concat(baseHelp).ToArray();
        }
    }
}