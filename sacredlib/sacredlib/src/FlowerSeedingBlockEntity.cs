using System.Collections.Generic;
using System.Data;
using System.Text;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.API.Util;

#nullable disable

namespace sacredlib.src
{
    public class FlowerSeedingBlockEntity : BlockEntity
    {
        private double growthTime; //const value of growing
        private double readyTime;
        private double remainingTime;

        private string flowerType;


        public void SetFlowerVariant(string variant)
        {
            flowerType = variant;
            MarkDirty(true);
        }

        public string GetFlowerVariant()
        {
            return flowerType;
        }

        public override void Initialize(ICoreAPI api)
        {
            base.Initialize(api);
            growthTime = 240.0; //10 days in hours
            RegisterGameTickListener(UpdateGrowth, 1000, 0);
        }

        private void UpdateGrowth(float dt)
        {
            if (Api.Side != EnumAppSide.Server)
                return;

            float temperature = Api.World.BlockAccessor.GetClimateAt(Pos, EnumGetClimateMode.NowValues).Temperature;

            if (readyTime > Api.World.Calendar.TotalHours)
            {
                return;
            }

            if (temperature < 0.0)
            {
                return;
            }

            GrowPlant();
            MarkDirty(true);
        }

        private void GrowPlant()
        {
            if (Api?.World == null) return;
            if (Api?.Side != EnumAppSide.Server) return;

            BlockPos pos = Pos;
            string tmp = "flower-" + flowerType + "-free";
            Block plantBlock = Api.World.GetBlock(AssetLocation.Create(tmp));

            if (plantBlock != null)
            {
                Api.World.BlockAccessor.SetBlock(plantBlock.BlockId, pos);
            }
        }

        public override void OnBlockPlaced(ItemStack byItemStack = null)
        {
            if (Api.Side == EnumAppSide.Server)
            {
                readyTime = Api.World.Calendar.TotalHours + growthTime;
                remainingTime = (readyTime - Api.World.Calendar.TotalHours);
            }
        }

        public override void GetBlockInfo(IPlayer forPlayer, StringBuilder dsc)
        {
            double daysRemaining = (readyTime - Api.World.Calendar.TotalHours) / (double)Api.World.Calendar.HoursPerDay;
            if (daysRemaining >= 1.0)
            {
                dsc.AppendLine(Lang.Get("seeding-flower-block-remaining-time") + ((int)daysRemaining).ToString());
            }
            else
            {
                dsc.AppendLine(Lang.Get("seeding-flower-block-less-than-one-day-left"));
            }
            if (Api.World.BlockAccessor.GetClimateAt(Pos, EnumGetClimateMode.NowValues).Temperature < 0.0)
            {
                dsc.AppendLine(Lang.Get("seeding-flower-block-too-cold"));
            }
        }

        public override void ToTreeAttributes(ITreeAttribute tree)
        {
            base.ToTreeAttributes(tree);
            tree.SetString("flowerType", flowerType);
            tree.SetDouble("readyTime", readyTime);
            tree.SetDouble("remainingTime", remainingTime);
        }

        public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
        {
            base.FromTreeAttributes(tree, worldAccessForResolve);
            flowerType = tree.GetString("flowerType");
            readyTime = tree.GetDouble("readyTime");
            remainingTime = tree.GetDouble("remainingTime");
        }
    }
}