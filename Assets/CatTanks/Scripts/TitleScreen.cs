using UnityEngine;

namespace CatTanks
{
    // Màn mở đầu kiểu game idle: cảnh ải làm nền, logo lớn, thanh tải kèm mẹo, rồi "CHẠM ĐỂ BẮT ĐẦU".
    // Vẽ đè lên màn chính ở lớp popup; màn chính bị khoá thao tác cho tới khi người chơi chạm.
    public sealed partial class TitleScreen : GamePart
    {
        internal const string TitleView = "title";
        const float TitleLoadSeconds = 1.6f;
        // Công cụ kiểm tra UI trong Editor tắt màn này để vào thẳng màn chính.
        public bool titleScreen = true;
        float titleStart = -1;
        static readonly string[] TitleTips =
        {
            "Mèo đúng chuyên môn nhận thêm chỉ số khi vận hành pháo.",
            "Rương AFK tích tài nguyên tối đa 12 giờ, nhớ quay lại nhận.",
            "Mỗi 5 ải có một trận trùm. Chuẩn bị Lồng trăng nếu muốn bắt trùm.",
            "Gọi đồng đội 10 lần chắc chắn có mèo Elite.",
            "Tiếp tế làm mới hằng ngày, huy hiệu đấu trường đổi được lõi kỹ năng."
        };
        internal void TitleOverlay()
        {
            if (titleStart < 0)
                titleStart = Time.unscaledTime;
            float progress = Mathf.Clamp01((Time.unscaledTime - titleStart) / TitleLoadSeconds);
            ui.SelectView(TitleView, "popup");
            ui.uiInputAllowed = true;
            ui.useCodeGeometry = true;
            if (!ui.dispatchOnly && ui.uiParent.GetSiblingIndex() != ui.uiParent.parent.childCount - 1)
                ui.uiParent.SetAsLastSibling();
            // Cả màn là một nút chạm (chỉ nhận khi đã tải xong).
            if (ui.ScrimButton() && progress >= 1)
            {
                titleScreen = false;
                return;
            }

            if (!ui.dispatchOnly && ui.lastButton != null && ui.lastButton.image)
                ui.lastButton.image.color = new Color(.05f, .04f, .14f, .35f);
            // MÀN DỌC 900×1600: logo, linh vật, thanh tải, mẹo xếp theo một cột.
            // Có splash art (Interface/Title/Splash) thì tranh phủ kín màn: logo lên dải trời phía trên,
            // nút và mẹo xuống dải đất tối phía dưới, bỏ linh vật đứng giữa. Chưa có tranh thì giữ bố cục cũ.
            bool splash = ui.HasArt("Interface/Title/Splash");
            float logoY = splash ? 96 : 250, startY = splash ? 1206 : 872;
            if (splash)
                ui.Art(0, 0, 900, 1600, "Interface/Title/Splash");
            ui.Art(30, logoY, 840, 210, "Interface/Cats/Brand");
            if (!splash)
                ui.Text(20, logoY + 224, 860, "Giữ pháo đài dưới ánh trăng xanh", ui.subtitle, 40, align: TextAnchor.UpperCenter, size: 30);
            if (!splash)
                ui.Art(250, 536, 400, 320, ui.MascotArt("mascot_ready"));

            if (progress < 1)
            {
                ui.Bar(100, startY + 28, 700, 24, progress, ui.gold);
                ui.Text(100, startY + 62, 700, $"Đang chuẩn bị pháo đài… {Mathf.RoundToInt(progress * 100)}%", ui.small, 30, align: TextAnchor.UpperCenter);
            }
            else
            {
                ui.Surface(150, startY, 600, 96, Color.white, catsFrame: "Gold");
                ui.Pulse(.035f);
                ui.Text(150, startY, 600, "CHẠM ĐỂ BẮT ĐẦU", ui.title, 96, align: TextAnchor.MiddleCenter, size: 40);
                ui.Pulse(.035f);
            }

            int tip = Mathf.FloorToInt((Time.unscaledTime - titleStart) / 4f) % TitleTips.Length;
            ui.Surface(20, 1340, 860, 96, Color.white, catsFrame: "Ink");
            ui.Text(40, 1352, 820, "MẸO: " + TitleTips[tip], ui.small, 72, align: TextAnchor.UpperCenter);
            ui.Text(680, 1556, 200, "v" + Application.version, ui.small, 30, align: TextAnchor.UpperRight);
        }
    }
}
