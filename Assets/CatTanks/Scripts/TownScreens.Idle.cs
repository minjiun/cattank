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
        internal void ClaimIdle()
        {
            game.profile.ClaimIdle(Profile.Now);
            game.profile.Track("idle");
            game.Changed("Đã nhận chiến lợi phẩm AFK");
        }
    }
}
