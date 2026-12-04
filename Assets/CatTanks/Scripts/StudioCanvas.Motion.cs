using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CatTanks
{
    // Chuyển động của giao diện. Giao diện vẽ lại theo nhịp 0,2 giây (StudioCanvas.RefreshUi), nên chuyển động chạy
    // riêng ở đây mỗi khung hình và chỉ đụng tới những widget đang có hiệu ứng: không có gì chuyển động thì
    // StepMotion không làm gì. Bật "Giảm chuyển động" trong Cài đặt thì mọi hàm bên dưới bỏ qua.
    //
    // Các hàm gọi ngay sau khi vẽ widget, theo kiểu của các hàm vẽ khác:
    //   ui.Art(...); ui.PopIn(.1f);        // bật ra khi widget mới xuất hiện
    //   ui.Text(...); ui.PunchOnChange(n); // nảy một cái khi số đổi
    //   ui.Art(...); ui.Spin(40);          // lặp: phải gọi lại ở mỗi lượt vẽ, ngừng gọi là ngừng quay
    public sealed partial class StudioCanvas
    {
        sealed class Motion
        {
            public RectTransform rt;
            public Vector2 basePos;
            public float baseScale = 1;
            public float popStart = -1, popDur, popFrom;
            public float punchStart = -1, punchDur, punchAmp;
            public StudioPress press;
            public float pressAmount;
            public int loopSerial = -1;
            public float spin, bobAmp, bobPeriod, pulse, shake;
            public float slideStart = -1, slideDur;
            public Vector2 slideFrom;
            public CanvasGroup group;
            public float fadeStart = -1, fadeDur;
        }

        sealed class Spark
        {
            public RectTransform rt;
            public Image image;
            public Vector2 pos, vel, from, to, bend;
            public float born, life, spin, size;
            public bool flying;
            public Color color;
        }

        readonly Dictionary<RectTransform, Motion> motions = new Dictionary<RectTransform, Motion>();
        readonly List<Motion> motionList = new List<Motion>();
        readonly List<Spark> sparks = new List<Spark>();
        readonly Stack<Spark> sparkPool = new Stack<Spark>();
        readonly Dictionary<string, float[]> rolling = new Dictionary<string, float[]>();
        HashSet<string> shownWidgets = new HashSet<string>(), shownViews = new HashSet<string>();
        RectTransform sparkLayer;
        int renderSerial;
        float animateUntil;
        const float Gravity = 1500;

        // Hàm gắn vào widget vừa vẽ thì bỏ qua ở lượt dispatchOnly (lượt đó không vẽ gì). Pháo giấy, tia lấp lánh và
        // vật phẩm bay thì không: chúng được gọi từ chính lúc xử lý cú bấm.
        bool MotionOff => reduceMotion || dispatchOnly || authoringUi;

        // Vẽ lại mỗi khung hình trong khoảng thời gian này (số đang chạy, chuỗi hiệu ứng theo thời gian).
        internal void KeepAnimating(float seconds)
        {
            if (!reduceMotion)
                animateUntil = Mathf.Max(animateUntil, Time.unscaledTime + seconds);
        }

        Motion MotionFor(RectTransform rt)
        {
            if (!motions.TryGetValue(rt, out var m))
            {
                m = new Motion
                {
                    rt = rt,
                    basePos = rt.anchoredPosition,
                    baseScale = rt.localScale.x
                };
                motions.Add(rt, m);
                motionList.Add(m);
            }

            return m;
        }

        // ---- Hiệu ứng một lần ----
        // Bật ra từ nhỏ tới đúng cỡ. Chạy khi widget vừa xuất hiện, hoặc khi "epoch" đổi (ví dụ một trận mới,
        // một lượt gọi mèo mới) để chuỗi hiệu ứng chạy lại dù widget vẫn nằm đúng chỗ cũ.
        internal void PopIn(float delay = 0, object epoch = null, float from = 0, float duration = .3f)
        {
            if (MotionOff || lastWidget == null)
                return;
            var item = lastWidget;
            bool start = item.fresh || (epoch != null && !Equals(item.epoch, epoch));
            item.epoch = epoch;
            item.fresh = false;
            if (!start)
                return;
            var m = MotionFor(item.rect);
            m.popStart = Time.unscaledTime + delay;
            m.popDur = duration;
            m.popFrom = from;
        }

        internal void Punch(float amount = .2f, float duration = .32f) => Punch(lastWidget, amount, duration);
        void Punch(Widget item, float amount, float duration)
        {
            if (MotionOff || item == null)
                return;
            var m = MotionFor(item.rect);
            m.punchStart = Time.unscaledTime;
            m.punchDur = duration;
            m.punchAmp = amount;
        }

        // Nảy một cái mỗi khi giá trị theo dõi đổi (không nảy ở lần vẽ đầu).
        internal void PunchOnChange(float value, float amount = .22f)
        {
            if (dispatchOnly || lastWidget == null)
                return;
            var item = lastWidget;
            if (item.watched && !Mathf.Approximately(item.watch, value))
                Punch(item, amount, .32f);
            item.watched = true;
            item.watch = value;
        }

        // Số chạy dần tới giá trị mới (ví tiền, phần thưởng). Lần đầu thấy khoá này thì hiện luôn giá trị.
        internal float Rolling(string key, float value, float duration = .6f)
        {
            if (reduceMotion || authoringUi)
                return value;
            float now = Time.unscaledTime;
            if (!rolling.TryGetValue(key, out var s))
            {
                rolling[key] = new[] { value, value, now - duration, duration };
                return value;
            }

            float shown = Mathf.Lerp(s[0], s[1], Mathf.Clamp01((now - s[2]) / s[3]));
            if (!Mathf.Approximately(s[1], value))
            {
                s[0] = shown;
                s[1] = value;
                s[2] = now;
                s[3] = duration;
            }

            if (now - s[2] < s[3])
            {
                KeepAnimating(s[3] - (now - s[2]) + .05f);
                float u = Mathf.Clamp01((now - s[2]) / s[3]);
                return Mathf.Lerp(s[0], s[1], 1 - (1 - u) * (1 - u));
            }

            return value;
        }

        // Bắt đầu chạy số từ 0 (màn kết quả: mỗi trận một lần).
        internal float RollingFrom(string key, object epoch, float value, float delay = 0, float duration = .7f)
        {
            if (reduceMotion || authoringUi)
                return value;
            string full = key + "#" + (epoch == null ? 0 : epoch.GetHashCode());
            if (rolling.Count > 256)
                rolling.Clear();
            if (!rolling.ContainsKey(full))
            {
                rolling[full] = new[] { 0, value, Time.unscaledTime + delay, duration };
                KeepAnimating(delay + duration + .05f);
                return 0;
            }

            return Rolling(full, value, duration);
        }

        // Widget vừa được đặt lại vị trí bằng tay (không qua GetWidget): lấy vị trí đó làm gốc cho hiệu ứng đang chạy.
        internal void Rebase()
        {
            if (lastWidget != null && motions.TryGetValue(lastWidget.rect, out var m))
                m.basePos = lastWidget.rect.anchoredPosition;
        }

        // ---- Hiệu ứng lặp: gọi lại ở mỗi lượt vẽ ----
        Motion Loop()
        {
            if (MotionOff || lastWidget == null)
                return null;
            var m = MotionFor(lastWidget.rect);
            if (m.loopSerial != renderSerial)
            {
                m.loopSerial = renderSerial;
                m.spin = m.bobAmp = m.pulse = m.shake = 0;
            }

            return m;
        }

        internal void Spin(float degreesPerSecond)
        {
            var m = Loop();
            if (m != null)
                m.spin = degreesPerSecond;
        }

        internal void Bob(float amount = 6, float period = 2.4f)
        {
            var m = Loop();
            if (m != null)
            {
                m.bobAmp = amount;
                m.bobPeriod = period;
            }
        }

        internal void Pulse(float amount = .04f)
        {
            var m = Loop();
            if (m != null)
                m.pulse = amount;
        }

        // Lắc nhẹ từng đợt (rương đầy, nút cần chú ý).
        internal void Shake(float degrees = 5)
        {
            var m = Loop();
            if (m != null)
                m.shake = degrees;
        }

        // ---- View: popup bật ra, trang con và thông báo trượt vào ----
        void ViewEnter(RectTransform rt, string key, string layer)
        {
            if (MotionOff)
                return;
            if (layer == "screen" && (key is HubScreens.HomeView or "battle" || key.EndsWith("chrome", System.StringComparison.Ordinal)))
                return;
            var m = MotionFor(rt);
            float now = Time.unscaledTime;
            if (!m.group && !rt.TryGetComponent(out m.group))
                m.group = rt.gameObject.AddComponent<CanvasGroup>();
            m.fadeStart = now;
            if (layer == "popup")
            {
                m.fadeDur = .14f;
                m.popStart = now;
                m.popDur = .26f;
                m.popFrom = .9f;
            }
            else
            {
                m.fadeDur = .18f;
                m.slideStart = now;
                m.slideDur = .22f;
                m.slideFrom = layer == "screen" ? new Vector2(0, 26) : new Vector2(0, -40);
            }
        }

        internal void Pressed(StudioPress press)
        {
            if (reduceMotion || !press)
                return;
            var rt = (RectTransform)press.transform;
            // Nền mờ toàn màn hình của popup cũng là một nút; không co nó.
            if (rt.rect.width > 1000)
                return;
            if (press.TryGetComponent<UnityEngine.UI.Button>(out var button) && !button.interactable)
                return;
            MotionFor(rt).press = press;
        }

        // ---- Hạt: pháo giấy, tia lấp lánh, vật phẩm bay về ví ----
        Spark NewSpark(Sprite sprite, float size, Color color, float life)
        {
            if (!sparkLayer)
            {
                sparkLayer = new GameObject("Motion Sparks", typeof(RectTransform)).GetComponent<RectTransform>();
                sparkLayer.SetParent(uiRoot, false);
                Place(sparkLayer, 0, 0, 900, 1600);
            }

            sparkLayer.SetAsLastSibling();
            Spark s;
            if (sparkPool.Count > 0)
                s = sparkPool.Pop();
            else
            {
                var go = new GameObject("Spark", typeof(RectTransform), typeof(Image));
                s = new Spark
                {
                    rt = (RectTransform)go.transform,
                    image = go.GetComponent<Image>()
                };
                s.rt.SetParent(sparkLayer, false);
                s.rt.anchorMin = s.rt.anchorMax = new Vector2(0, 1);
                s.rt.pivot = new Vector2(.5f, .5f);
                s.image.raycastTarget = false;
            }

            s.rt.gameObject.SetActive(true);
            s.image.sprite = sprite;
            s.image.type = Image.Type.Simple;
            s.image.preserveAspect = sprite;
            s.image.color = color;
            s.rt.sizeDelta = new Vector2(size, size);
            s.size = size;
            s.color = color;
            s.born = Time.unscaledTime;
            s.life = life;
            s.flying = false;
            s.spin = 0;
            sparks.Add(s);
            return s;
        }

        static readonly Color[] ConfettiColors =
        {
            new Color(1f, .82f, .2f),
            new Color(1f, .42f, .55f),
            new Color(.38f, .9f, 1f),
            new Color(.62f, .5f, 1f),
            new Color(.55f, .95f, .45f),
            Color.white
        };

        // Pháo giấy bắn lên rồi rơi xuống (toạ độ theo khung 900×1600).
        internal void Confetti(Vector2 origin, int count = 46, float power = 900)
        {
            if (reduceMotion || authoringUi)
                return;
            for (int i = 0; i < count; i++)
            {
                var s = NewSpark(null, 10 + i % 4 * 4, ConfettiColors[i % ConfettiColors.Length], 1.9f + i % 5 * .16f);
                float angle = Mathf.Lerp(-155, -25, (i * 37 % count) / (float)count) * Mathf.Deg2Rad;
                float speed = power * (.45f + (i * 53 % 17) / 17f * .75f);
                s.pos = origin;
                s.vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
                s.spin = (i % 2 == 0 ? 1 : -1) * (200 + i % 7 * 70);
                s.rt.sizeDelta = new Vector2(s.size, s.size * (.45f + i % 3 * .25f));
            }
        }

        // Chùm tia lấp lánh toả ra tại chỗ (nâng cấp, mở khoá).
        internal void Sparkle(Vector2 origin, int count = 14, float spread = 260, string icon = "Interface/Cats/CatDetailStar")
        {
            if (reduceMotion || authoringUi)
                return;
            var sprite = UiArt(icon);
            for (int i = 0; i < count; i++)
            {
                var s = NewSpark(sprite, 22 + i % 3 * 12, Color.white, .55f + i % 4 * .09f);
                float angle = (i / (float)count * 360 + i % 2 * 13) * Mathf.Deg2Rad;
                s.pos = origin;
                s.vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * spread * (.6f + i % 3 * .3f) - Vector2.up * 120;
                s.spin = 160;
            }
        }

        // Vật phẩm bay theo đường cong tới đích (xu về ví).
        internal void FlyIcons(string icon, Vector2 from, Vector2 to, int count = 8, float size = 44)
        {
            if (reduceMotion || authoringUi)
                return;
            var sprite = UiArt(icon);
            if (!sprite)
                return;
            for (int i = 0; i < count; i++)
            {
                var s = NewSpark(sprite, size, Color.white, .55f);
                s.flying = true;
                s.born += i * .045f;
                s.from = from + new Vector2((i * 47 % 61) - 30, (i * 29 % 41) - 20);
                s.to = to;
                s.bend = Vector2.Lerp(s.from, to, .35f) + new Vector2(((i % 2) * 2 - 1) * (70 + i * 9 % 60), -90);
                s.pos = s.from;
            }

            KeepAnimating(.2f);
        }

        // ---- Chạy mỗi khung hình (sau lượt vẽ, vì lượt vẽ đặt lại vị trí và cỡ của widget) ----
        void StepMotion()
        {
            if (motionList.Count == 0 && sparks.Count == 0)
                return;
            float now = Time.unscaledTime, dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            for (int i = motionList.Count - 1; i >= 0; i--)
            {
                var m = motionList[i];
                if (!m.rt)
                {
                    motions.Remove(m.rt);
                    motionList.RemoveAt(i);
                    continue;
                }

                bool alive = false;
                float scale = 1, angle = 0;
                Vector2 offset = Vector2.zero;
                if (m.rt.gameObject.activeInHierarchy)
                {
                    if (m.popStart >= 0)
                    {
                        float u = (now - m.popStart) / m.popDur;
                        if (u < 1)
                        {
                            scale *= u <= 0 ? m.popFrom : Mathf.LerpUnclamped(m.popFrom, 1, BackOut(u));
                            alive = true;
                        }
                        else
                            m.popStart = -1;
                    }

                    if (m.punchStart >= 0)
                    {
                        float u = (now - m.punchStart) / m.punchDur;
                        if (u < 1)
                        {
                            scale *= 1 + m.punchAmp * Mathf.Sin(u * Mathf.PI) * (1 - u * .5f);
                            alive = true;
                        }
                        else
                            m.punchStart = -1;
                    }

                    if (m.press)
                    {
                        m.pressAmount = Mathf.MoveTowards(m.pressAmount, m.press.down ? 1 : 0, dt / .07f);
                        scale *= 1 - .07f * m.pressAmount;
                        if (m.pressAmount > 0 || m.press.down)
                            alive = true;
                        else
                            m.press = null;
                    }

                    if (m.slideStart >= 0)
                    {
                        float u = (now - m.slideStart) / m.slideDur;
                        if (u < 1)
                        {
                            float left = 1 - Mathf.Clamp01(u);
                            offset += m.slideFrom * (left * left * left);
                            alive = true;
                        }
                        else
                            m.slideStart = -1;
                    }

                    if (m.fadeStart >= 0)
                    {
                        float u = (now - m.fadeStart) / m.fadeDur;
                        if (m.group)
                            m.group.alpha = Mathf.Clamp01(u);
                        if (u < 1)
                            alive = true;
                        else
                            m.fadeStart = -1;
                    }

                    // Hiệu ứng lặp còn sống nếu lượt vẽ gần nhất vẫn gọi nó.
                    if (m.loopSerial == renderSerial && !reduceMotion)
                    {
                        alive = true;
                        angle += now * m.spin;
                        if (m.bobAmp != 0)
                            offset.y += Mathf.Sin(now * 6.2832f / m.bobPeriod) * m.bobAmp;
                        if (m.pulse != 0)
                            scale *= 1 + m.pulse * (.5f + .5f * Mathf.Sin(now * 5.2f));
                        if (m.shake != 0)
                        {
                            float beat = now % 2.2f;
                            if (beat < .5f)
                                angle += Mathf.Sin(beat * 44) * m.shake * (1 - beat / .5f);
                        }
                    }
                }

                if (alive)
                    Pose(m, scale, angle, offset);
                else
                {
                    Pose(m, 1, 0, Vector2.zero);
                    if (m.group)
                        m.group.alpha = 1;
                    motions.Remove(m.rt);
                    motionList.RemoveAt(i);
                }
            }

            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                var s = sparks[i];
                float age = now - s.born;
                if (age >= s.life)
                {
                    s.rt.gameObject.SetActive(false);
                    sparkPool.Push(s);
                    sparks.RemoveAt(i);
                    continue;
                }

                float u = Mathf.Clamp01(age / s.life);
                var tint = s.color;
                if (s.flying)
                {
                    float e = u * u * (3 - 2 * u);
                    s.pos = Vector2.Lerp(Vector2.Lerp(s.from, s.bend, e), Vector2.Lerp(s.bend, s.to, e), e);
                    s.rt.localScale = Vector3.one * (age < 0 ? 0 : Mathf.Lerp(1.15f, .55f, e));
                }
                else
                {
                    s.vel.y += Gravity * dt;
                    s.vel *= 1 - 1.2f * dt;
                    s.pos += s.vel * dt;
                    s.rt.localEulerAngles = new Vector3(0, 0, age * s.spin);
                    tint.a = Mathf.Clamp01((1 - u) * 3);
                }

                s.image.color = tint;
                s.rt.anchoredPosition = new Vector2(s.pos.x, -s.pos.y);
            }
        }

        // Co giãn và xoay quanh tâm widget, dù pivot của nó ở góc.
        static void Pose(Motion m, float scale, float angle, Vector2 offset)
        {
            var rt = m.rt;
            float total = m.baseScale * scale;
            var size = rt.rect.size;
            var centre = new Vector2((.5f - rt.pivot.x) * size.x, (.5f - rt.pivot.y) * size.y);
            float rad = angle * Mathf.Deg2Rad, cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            var turned = new Vector2(centre.x * cos - centre.y * sin, centre.x * sin + centre.y * cos) * total;
            rt.localScale = new Vector3(total, total, 1);
            rt.localEulerAngles = new Vector3(0, 0, angle);
            rt.anchoredPosition = m.basePos + new Vector2(offset.x, -offset.y) + centre * m.baseScale - turned;
        }

        static float BackOut(float u)
        {
            const float c1 = 1.70158f, c3 = c1 + 1;
            float v = u - 1;
            return 1 + c3 * v * v * v + c1 * v * v;
        }
    }
}
