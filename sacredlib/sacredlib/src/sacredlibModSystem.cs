using HarmonyLib;
using System.Collections.Generic;
using System.Security.Cryptography;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

#nullable disable

namespace sacredlib.src
{
    public class sacredlibModSystem : ModSystem
    {
        public static string MOD_ID = "sacredlib";

        public static ISet<string> treeTypes;

        private ICoreServerAPI sApi;

        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            api.RegisterItemClass("FlowerSeedBag", typeof(FlowerSeedBag));
            api.RegisterBlockEntityClass("FlowerSeedingBlockEntity", typeof(FlowerSeedingBlockEntity));
            api.RegisterBlockClass("FlowerSeedingBlock", typeof(FlowerSeedingBlock));
        }

    }
}
