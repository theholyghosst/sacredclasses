using System;
using System.Runtime.InteropServices;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

#nullable disable

namespace sacredlib.src;

public class TowniePathSpeedSystem : ModSystem
{
    private ICoreServerAPI sapi;

    // Trait marker from your trait JSON
    private const string TraitAttribute = "sacredlib:onTheRoad";

    // Vanilla player stat to modify
    private const string WalkSpeedStat = "walkspeed";

    // Unique modifier key owned only by Sacred Lib
    private const string ModifierKey = "sacredlib:towniePathBonus";

    public override void StartServerSide(ICoreServerAPI api)
    {
        sapi = api;

        // Check 4 times per second
        api.Event.RegisterGameTickListener(OnServerTick, 250);

        api.Logger.Notification("[sacredlib] TowniePathSpeedSystem loaded");
    }

    private void OnServerTick(float dt)
    {
        foreach (IServerPlayer player in sapi.World.AllOnlinePlayers)
        {
            EntityPlayer entity = player.Entity;
            if (entity == null) continue;

            float bonus = entity.Stats.GetBlended(TraitAttribute);

            if (bonus > 0f && IsStandingOnPath(entity))
            {
                // Adds extra speed on top of vanilla path speed
                entity.Stats.Set(WalkSpeedStat, ModifierKey, bonus, true);
            }
            else
            {
                // Removes only Sacred Lib's bonus, not vanilla path speed
                entity.Stats.Remove(WalkSpeedStat, ModifierKey);
            }
        }
    }

    private bool IsStandingOnPath(EntityPlayer entity)
    {
        BlockPos feetPos = new BlockPos(
            (int)Math.Floor(entity.Pos.X),
            (int)Math.Floor(entity.Pos.Y - 0.05),
            (int)Math.Floor(entity.Pos.Z)
        );

        BlockPos belowPos = feetPos.DownCopy();

        return IsPathBlock(feetPos) || IsPathBlock(belowPos);
    }

    private bool IsPathBlock(BlockPos pos)
    {
        Block block = sapi.World.BlockAccessor.GetBlock(pos);
        if (block?.Code == null) return false;

        string code = block.Code.ToString().ToLowerInvariant();

        return code.Contains("path");
    }
}