using System.Collections.Generic;
using UnityEngine;

namespace CatTanks
{
    // Cửa sổ giải thích: các đoạn luật chơi trước đây nằm rải rác trên từng màn được gom về đây,
    // mở bằng nút "?" của màn đó. Nó nằm trên cả popup khác (ví dụ Chuẩn bị xuất kích) và không đóng popup bên dưới.
    public sealed partial class PopupScreens
    {
        internal const string HelpView = "help";

        internal static class HelpTopic
        {
            public const string Summon = "summon";
            public const string Arena = "arena";
            public const string Squad = "squad";
            public const string Capture = "capture";
            public const string Pets = "pets";
            public const string Fortress = "fortress";
            public const string CatGrowth = "cat";
            public const string Nexus = "nexus";
            public const string Skills = "skills";
        }

        sealed class HelpPage
        {
            public string title, intro, picture;
            public string[] captions;
            public (string icon, string head, string body)[] rows;
        }

        // Nút "?" tròn nhỏ. Trả về true ở lượt bấm (đã tự mở cửa sổ).
        internal bool HelpButton(float x, float y, string topic, float size = 56)
        {
            bool clicked = ui.IllustratedButton(x, y, size, size, "?", "Interface/Cats/InfoIcon", content: StudioButtonLayout.Content.Symbol, normalSpriteKey: "blue");
            ui.Enlarge(30);
            if (clicked)
                game.help = topic;
            return clicked;
        }

        HelpPage Page(string topic)
        {
            var db = game.db;
            string cage = "item-beastCage", moon = "item-moonCage";
            switch (topic)
            {
                case HelpTopic.Summon:
                    return new HelpPage
                    {
                        title = "Tỉ lệ gọi mèo",
                        intro = "Mỗi vé gọi được một chú mèo. Mèo càng hiếm thì chỉ số gốc càng cao.",
                        rows = new[]
                        {
                            ("Interface/Cats/TicketIcon", "Thường 51,5%  ·  Hiếm 36,1%  ·  Elite 12,4%", "Tỉ lệ của từng lượt gọi, không đổi theo số vé."),
                            ("Interface/Cats/CatDetailStar", "Bảo hiểm Elite", "Sau 10 lượt chưa ra Elite thì lượt kế chắc chắn là Elite. Gọi 10 lần luôn có ít nhất 1 Elite."),
                            ("item-soulEssence", "Mèo trùng thành bản sao", "Bản sao dùng để thăng bậc, hoặc tái chế lấy tinh chất."),
                            ("Interface/Cats/GemIcon", "Kiếm vé ở đâu?", "Rương ngày và trạm Tiếp tế.")
                        }
                    };
                case HelpTopic.Arena:
                    return new HelpPage
                    {
                        title = "Luật đấu trường",
                        intro = "Đấu với đội quái của một chỉ huy máy. Thắng thì lên điểm và nhận huy hiệu.",
                        rows = new[]
                        {
                            ("Battle", "Chọn đối thủ vừa sức", "Đối thủ càng cao điểm thì thắng được càng nhiều, thua mất càng ít."),
                            ("item-arenaToken", "Tối đa 40 huy hiệu mỗi ngày", "Huy hiệu đổi đồ hiếm ở trạm Tiếp tế."),
                            ("Interface/Cats/CoinIcon", "Thưởng thêm 5 trận thắng đầu", "Mỗi ngày, 5 trận thắng đầu tiên có thêm xu và bụi."),
                            ("skill-shield", "Đối thủ biết dùng kỹ năng", "Đội quái của họ mạnh dần theo tiến độ ải của bạn."),
                            ("Badge_Crown", "Mỗi tuần một mùa giải", "Hết Chủ nhật, nhận ngọc và huy hiệu theo hạng cao nhất trong mùa; điểm lùi về nửa đường tới 1.000.")
                        }
                    };
                case HelpTopic.Squad:
                    return new HelpPage
                    {
                        title = "Xếp đội hình",
                        intro = "Mỗi tầng pháo đài cần một khẩu pháo và một chú mèo vận hành. Bộ binh đánh ở mặt đất.",
                        rows = new[]
                        {
                            ("Interface/Cats/Sword", $"Đúng chuyên môn: +{db.B("cats.specialtyBonus"):0%} ATK và HP", "Thẻ mèo có dòng \"Hợp ô này\" là mèo đúng chuyên môn với ô đang chọn."),
                            ("Interface/Cats/Heart", "Mèo ra trận cộng máu cho pháo đài", "HP của mọi mèo trong đội được cộng vào máu pháo đài."),
                            ("Lock", "Ghế pháo trống: còn 70% sát thương", "Pháo không có mèo vận hành vẫn bắn nhưng yếu hơn."),
                            ("Interface/Cats/Tab-squad", "Ô bộ binh trống: không có lính", "Xếp đủ 5 ô để có lính chặn quái trước pháo đài."),
                            ("Interface/Cats/Tab-presets", "Đội lưu", "Lưu vài đội hình để đổi nhanh giữa các ải.")
                        }
                    };
                case HelpTopic.Capture:
                    return new HelpPage
                    {
                        title = "Cách bắt quái",
                        intro = "Quái bắt được sẽ về Hang quái và ra trận cùng bạn.",
                        picture = "Interface/Help/Capture",
                        captions = new[] { "1 · Khóa mục tiêu", "2 · Đánh cho kiệt sức", "3 · Ném lồng" },
                        rows = new[]
                        {
                            ("Battle", "Chạm vào quái để khóa mục tiêu", "Cả đội dồn hỏa lực vào con đó."),
                            ("Interface/Cats/Heart", $"Còn {Battle.CaptureHealthThreshold(false):0%} máu thì quái kiệt sức", $"Trùm phải còn dưới {Battle.CaptureHealthThreshold(true):0%}. Quái đứng choáng vài giây: ném lồng ngay lúc đó."),
                            (cage, "Lồng thú", "Máu quái càng thấp thì càng dễ bắt. Quái hiếm khó bắt hơn."),
                            (moon, "Lồng trăng", "Tỉ lệ bắt cao hơn nhiều, nên để dành cho quái hiếm và trùm.")
                        }
                    };
                case HelpTopic.Pets:
                    return new HelpPage
                    {
                        title = "Nuôi quái đồng hành",
                        intro = "Ba quái xếp ở hàng trên cùng sẽ ra trận. Bắt trùng loài thì nhận mảnh.",
                        rows = new[]
                        {
                            ("item-monsterChow", "Huấn luyện", "Dùng thức ăn để lên cấp. Trần cấp tăng theo số sao."),
                            ("Interface/Cats/CatDetailStar", "Nâng sao", "Dùng mảnh của chính loài đó. Mỗi sao +14% chỉ số."),
                            ("item-moonCage", "Tiến hóa", "Lần 1: 3 sao, cấp 40, 50 mảnh. Lần 2: 5 sao, cấp 80, 100 mảnh."),
                            ("Interface/Cats/PowerIcon", "Tư chất", "Mỗi con có tư chất HP / ATK / DEF / SPD riêng từ 0 đến 15; càng cao càng mạnh."),
                            ("Interface/Cats/Speed", "Đặc tính", "Một số con có đặc tính (Nhanh nhẹn, Hung hãn, Lì đòn, Thiên phú): +8% một chỉ số."),
                            ("Chest_Gold", "Bộ sưu tập", "Bắt đủ số loài theo từng mốc để nhận thưởng.")
                        }
                    };
                case HelpTopic.Fortress:
                    return new HelpPage
                    {
                        title = "Pháo đài",
                        intro = "Pháo đài là máu của cả đội. Mỗi tầng lắp một khẩu pháo và hai chim chiến hỗ trợ.",
                        rows = new[]
                        {
                            ("Interface/Cats/Shield", "Gia cố", "Tăng cấp giáp để thêm máu cho pháo đài."),
                            ("Interface/Cats/Tab-fortress", "Tầng mới ở cấp 20 / 40 / 60 / 80", "Cấp chỉ huy càng cao thì mở thêm tầng, lắp thêm pháo."),
                            ("Interface/Cats/Heart", "Mèo ra trận cộng máu", "HP của mèo trong đội hình được cộng vào máu pháo đài."),
                            ("item-forgeStone", "Nâng cấp và nâng sao pháo", "Nâng cấp tốn xu và bụi; nâng sao tốn xu và đá rèn.")
                        }
                    };
                case HelpTopic.CatGrowth:
                    return new HelpPage
                    {
                        title = "Nuôi mèo",
                        intro = "Mèo mạnh lên bằng bốn cách: nâng cấp, thăng bậc, di vật và trang bị.",
                        rows = new[]
                        {
                            ("item-catXp", "Nâng cấp", "Tốn xu và XP mèo. Mỗi bậc có một trần cấp."),
                            ("item-soulEssence", "Thăng bậc", "Cần bản sao của chính mèo đó và tinh chất. Bậc cao hơn mở trần cấp mới."),
                            ("item-relicStone", "Di vật", "Dùng đá di vật, tối đa 10 lần, mỗi lần cộng thêm chỉ số."),
                            ("Interface/Cats/Tab-gear", "Trang bị", "Chạm bốn ô quanh mèo để mặc vũ khí, mũ, áo giáp, giày."),
                            ("Interface/Cats/CoinIcon", "Tái chế bản sao", "Bản sao thừa đổi thành 20 tinh chất mỗi cái.")
                        }
                    };
                case HelpTopic.Nexus:
                    return new HelpPage
                    {
                        title = "Cộng hưởng ánh trăng",
                        intro = "Mèo đặt vào ô cộng hưởng được nâng lên ngang cấp cộng hưởng mà không tốn XP.",
                        rows = new[]
                        {
                            ("Interface/Cats/Tab-nexus", "5 mèo neo", "Năm mèo cấp cao nhất là neo. Cấp cộng hưởng bằng cấp của neo thấp nhất."),
                            ("item-soulEssence", "Ô cộng hưởng", "Mèo trong ô nhận cấp cộng hưởng, nhưng không vượt trần cấp theo bậc của nó."),
                            ("Lock", "Mở thêm ô", "Vượt ải " + string.Join(" / ", Profile.NexusUnlockStages()) + " để mở thêm ô.")
                        }
                    };
                default:
                    return new HelpPage
                    {
                        title = "Kỹ năng chiến thuật",
                        intro = "Mang bốn kỹ năng vào trận. Kỹ năng tốn năng lượng và có thời gian hồi.",
                        rows = new[]
                        {
                            ("Interface/Cats/Tab-skills", "Xếp bộ kỹ năng", "Chọn một ô ở hàng trên, rồi chọn kỹ năng ở lưới bên dưới và bấm DÙNG."),
                            ("item-skillCore", "Lõi kỹ năng", "Nhận ở các ải trùm, dùng để nâng cấp kỹ năng."),
                            ("Lock", "Kỹ năng khóa", "Mở dần khi vượt ải hoặc lên cấp chỉ huy.")
                        }
                    };
            }
        }

        internal void HelpPopup()
        {
            var page = Page(game.help);
            bool picture = page.picture != null && ui.HasArt(page.picture);
            const float rowH = 118;
            float body = 190 + (picture ? 300 : 0) + page.rows.Length * rowH + 130;
            float top = Mathf.Max(150, 800 - body / 2);
            ui.PopupFrame(40, top, 820, body, page.title, false);
            if (ui.IllustratedButton(798, top - 36, 80, 80, "X", "UiClose", content: StudioButtonLayout.Content.Symbol, normalSpriteKey: "blue"))
                game.help = "";
            ui.Enlarge(30);
            // Mèo hướng dẫn: có ảnh riêng thì dùng, chưa có thì mượn mèo chỉ huy.
            ui.Art(60, top + 44, 140, 140, ui.HasArt("Interface/Help/Guide") ? "Interface/Help/Guide" : ui.MascotArt("mascot_commander"));
            ui.Bob(3, 2.6f);
            ui.Surface(212, top + 56, 624, 116, Color.white, catsFrame: "Ink");
            ui.Text(232, top + 62, 588, page.intro, ui.label, 104, align: TextAnchor.MiddleLeft, size: 24);
            float y = top + 196;
            if (picture)
            {
                ui.Art(70, y, 760, 240, page.picture);
                for (int i = 0; i < page.captions.Length; i++)
                    ui.Text(70 + i * 760f / page.captions.Length, y + 244, 760f / page.captions.Length, page.captions[i], ui.subtitle, 40, align: TextAnchor.MiddleCenter, size: 22);
                y += 300;
            }

            for (int i = 0; i < page.rows.Length; i++)
            {
                var row = page.rows[i];
                ui.Surface(60, y, 780, rowH - 8, Color.white, catsFrame: "Tile");
                ui.PopIn(.05f + i * .05f, game.help, .7f);
                ui.Art(74, y + 23, 64, 64, row.icon);
                ui.Text(152, y + 8, 676, row.head, ui.subtitle, 36, size: 24);
                ui.Text(152, y + 42, 676, row.body, ui.small, 64, size: 20);
                y += rowH;
            }

            if (ui.Button(60, y + 14, 780, 92, "ĐÃ HIỂU", true, true))
                game.help = "";
            ui.Enlarge(28);
        }
    }
}
