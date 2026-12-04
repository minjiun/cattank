using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CatTanks
{
    public sealed partial class TownScreens : GamePart
    {
        internal const string SummonTabLabel = "Gọi đồng đội";
        // Nhận rương AFK: dùng chung cho trang Rương AFK và ô rương trên màn chính.
        // from: chỗ rương trên màn hình (khung 900×1600); xu bay từ đó về ví xu của màn chính.
        internal void ClaimIdle(Vector2 from)
        {
            ui.FlyIcons(StudioCanvas.RewardIcon(ResourceId.Coins), from, new Vector2(308, 46), 10);
            ui.Sparkle(from, 10, 240);
            game.profile.ClaimIdle(Profile.Now);
            game.profile.Track("idle");
            game.Changed("Đã nhận chiến lợi phẩm AFK");
        }
    }
}
