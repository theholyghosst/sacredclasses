using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

#nullable disable

namespace sacredlib.src
{
    public class FlowerSeedingBlock : Block
    {
        public override bool TryPlaceBlock(IWorldAccessor world, IPlayer byPlayer, ItemStack itemstack, BlockSelection blockSel, ref string failureCode)
        {
            BlockPos belowPos = blockSel.Position.DownCopy();
            Block belowBlock = world.BlockAccessor.GetBlock(belowPos);

            if (belowBlock.Fertility == 0 || !belowBlock.SideIsSolid(belowPos, 1))
            {
                failureCode = "cannot-place-on-planted-flower";
                return false;
            }
            if (itemstack?.Class == EnumItemClass.Block)
            {
                if (itemstack.Block?.Class == Class)
                {
                    return false;
                }
            }
            return base.TryPlaceBlock(world, byPlayer, itemstack, blockSel, ref failureCode);
        }

        public override void OnBlockPlaced(IWorldAccessor world, BlockPos blockPos, ItemStack byItemStack = null)
        {
            base.OnBlockPlaced(world, blockPos, byItemStack);

            BlockEntity be = world.BlockAccessor.GetBlockEntity(blockPos);
            if (be is FlowerSeedingBlockEntity blockEntity)
            {
                string plantVariant = byItemStack?.Item?.Variant["type"];

                if (plantVariant != null)
                {
                    blockEntity.SetFlowerVariant(plantVariant);
                }
            }

        }

        public override Cuboidf[] GetSelectionBoxes(IBlockAccessor blockAccessor, BlockPos pos)
        {
            return new Cuboidf[] { new(0.2f, 0f, 0.2f, 0.8f, 0.1875f, 0.8f) };
        }
        public override Cuboidf[] GetCollisionBoxes(IBlockAccessor blockAccessor, BlockPos pos)
        {
            return new Cuboidf[] { new(0.2f, 0f, 0.2f, 0.8f, 0.1875f, 0.8f) };
        }
    }
}