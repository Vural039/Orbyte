using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Orbyte
{
    public class Game : MonoBehaviour
    {
        enum State { Menu, Plan, Fly, Over }

        static readonly ObjType[] Kinds = { ObjType.Small, ObjType.Big, ObjType.Repulsor };
        static readonly Vector2 Mid = Vector2.one * 0.5f, TopMid = new Vector2(0.5f, 1f), BottomMid = new Vector2(0.5f, 0f),
            TopLeft = new Vector2(0f, 1f), TopRight = Vector2.one;
        static readonly string[] Story =
        {
            "Küçük uzaylı, gemisiyle galaksiyi keşfe çıkmıştı.",
            "Bir kara delik gemiyi yakaladı ve onu evinden çok uzağa fırlattı.",
            "Eve giden tek yol, galaksileri birbirine bağlayan solucan delikleri.",
            "Geminin yakıtı bitti. Ama gezegenlerin çekimi onu taşıyabilir. Yol senin elinde!"
        };
        static readonly string[] StoryArt = { "uzay_gemisi", "kara_delik", "solucan_deligi", "uzayli" };
        static readonly string[] Finale =
        {
            "Son solucan deliği açıldı ve tanıdık bir ışık göründü...",
            "Küçük uzaylı sonunda evinde. Yolu sen çizdin, teşekkürler!"
        };
        static readonly string[] FinaleArt = { "solucan_deligi", "gezegen_kucuk" };

        Camera cam;
        RectTransform root, screen, dock, overlay;
        State state;
        Board board;
        int levelNumber;
        bool fullPreview, paused;
        Sim sim;
        Vector2 previous, current, grabOffset, dragStart;
        Piece dragged, inspected;
        float toastUntil, sadUntil;
        Text toast;
        readonly Dictionary<ObjType, RectTransform> slots = new Dictionary<ObjType, RectTransform>();
        readonly Dictionary<ObjType, Text> counts = new Dictionary<ObjType, Text>();
        Text launchLabel;

        void Awake()
        {
            Application.targetFrameRate = 60;
            Time.fixedDeltaTime = Sim.Dt;
            cam = Camera.main;
            cam.orthographic = true;
            cam.orthographicSize = Mathf.Max(8f, Sim.HalfWidth / cam.aspect);
            cam.backgroundColor = Ui.Hex("0d0f26");
            cam.transform.position = new Vector3(0f, 0f, -10f);

            var bg = new GameObject("Background").AddComponent<SpriteRenderer>();
            Ui.SetSprite(bg, "arkaplan");
            bg.sortingOrder = -10;
            Vector2 size = bg.sprite.bounds.size;
            float h = cam.orthographicSize * 2f;
            bg.transform.localScale = Vector3.one * Mathf.Max(h / size.y, h * cam.aspect / size.x);

            gameObject.AddComponent<Sfx>();
            root = Ui.CreateCanvas();
            ShowMenu();
        }

        void NewScreen()
        {
            if (screen != null) Destroy(screen.gameObject);
            screen = Ui.Rect("Screen", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            overlay = null;
            toast = null;
            paused = false;
        }

        void CloseBoard()
        {
            if (board != null) Destroy(board.gameObject);
            board = null;
            dragged = inspected = null;
        }

        void ShowMenu()
        {
            state = State.Menu;
            CloseBoard();
            NewScreen();
            Ui.Label(screen, "Orbyte", Mid, 0, 560, 1000, 200, 170, Ui.Text);
            Ui.Label(screen, "Eve giden yolu çiz", Mid, 0, 430, 1000, 80, 46, Ui.Muted, false);
            Ui.Picture(screen, "solucan_deligi", Mid, 230, 170, 300);
            Ui.Picture(screen, "gezegen_buyuk", Mid, -310, 90, 270);
            Ui.Picture(screen, "uzay_gemisi", Mid, -10, -70, 300);
            Ui.Button(screen, "Oyna", Mid, 0, -350, 620, 170, Ui.Orange, Ui.Ink, Play, 64);
            Ui.Button(screen, "Bölümler", Mid, 0, -540, 620, 140, Ui.Soft, Ui.Text, ShowMap);
            Ui.Button(screen, "Ayarlar", Mid, 0, -700, 620, 140, Ui.Soft, Ui.Text, ShowSettings);
        }

        void Play()
        {
            if (Progress.Get("story", false)) StartLevel(Progress.Next());
            else ShowStory(0);
        }

        void ShowStory(int page)
        {
            NewScreen();
            Ui.Picture(screen, StoryArt[page], Mid, 0, 260, 560);
            Ui.Label(screen, Story[page], Mid, 0, -240, 900, 340, 54, Ui.Text);
            Ui.Label(screen, page + 1 + " / 4", Mid, 0, -470, 400, 60, 36, Ui.Muted, false);
            Ui.Button(screen, page < 3 ? "Devam" : "Başla", Mid, 0, -640, 620, 160, Ui.Orange, Ui.Ink, () =>
            {
                if (page < 3) { ShowStory(page + 1); return; }
                Progress.Set("story", true);
                StartLevel(1);
            }, 60);
        }

        void ShowFinale(int page)
        {
            state = State.Menu;
            CloseBoard();
            NewScreen();
            bool home = page == Finale.Length - 1;
            Ui.Picture(screen, FinaleArt[page], Mid, 0, home ? 160 : 260, 560);
            if (home) Ui.Picture(screen, "uzayli_mutlu", Mid, 0, 520, 400);
            else Ui.Picture(screen, "uzay_gemisi_mutlu", Mid, 0, 260, 320);
            Ui.Label(screen, Finale[page], Mid, 0, -280, 900, 300, 54, Ui.Text);
            Ui.Button(screen, home ? "Bölümlere dön" : "Devam", Mid, 0, -640, 620, 160, Ui.Orange, Ui.Ink, () =>
            {
                if (home) ShowMap();
                else ShowFinale(page + 1);
            }, 56);
        }

        void ShowSettings()
        {
            NewScreen();
            Ui.Label(screen, "Ayarlar", Mid, 0, 520, 1000, 140, 96, Ui.Text);
            Toggle("Ses", "sound", 240);
            Toggle("Müzik", "music", 60);
            Ui.Button(screen, "İlerlemeyi sıfırla", Mid, 0, -160, 760, 140, Ui.Soft, Ui.Text, () =>
            {
                overlay = Dialog(620);
                Ui.Label(overlay, "Bütün yıldızların silinecek. Emin misin?", Mid, 0, 130, 760, 200, 50, Ui.Text);
                Ui.Button(overlay, "Vazgeç", Mid, -210, -150, 380, 140, Ui.Soft, Ui.Text, ShowSettings);
                Ui.Button(overlay, "Sıfırla", Mid, 210, -150, 380, 140, Ui.Orange, Ui.Ink, () => { Progress.ResetAll(); ShowSettings(); });
            });
            Ui.Button(screen, "Geri", Mid, 0, -520, 620, 140, Ui.Soft, Ui.Text, ShowMenu);
        }

        void Toggle(string label, string key, float y)
        {
            bool on = Progress.Get(key, true);
            Ui.Button(screen, label + (on ? ": açık" : ": kapalı"), Mid, 0, y, 760, 140, on ? Ui.Yellow : Ui.Soft, on ? Ui.Ink : Ui.Text, () =>
            {
                Progress.Set(key, !on);
                Sfx.Apply();
                ShowSettings();
            });
        }

        void ShowMap()
        {
            state = State.Menu;
            CloseBoard();
            NewScreen();
            Ui.IconButton(screen, "ikon_geri", TopLeft, 96, -96, Ui.Soft, Ui.Text, ShowMenu);
            Ui.Label(screen, "Bölümler", TopMid, 0, -96, 560, 100, 68, Ui.Text);
            Ui.Label(screen, Progress.Total() + " / 90 yıldız", TopMid, 0, -170, 560, 60, 36, Ui.Muted, false);
            string[] names = { "Dünya 1: Çekim", "Dünya 2: Asteroitler", "Dünya 3: Derin uzay" };
            int[] first = { 1, 7, 15, 31 };
            float y = 610;
            for (int w = 0; w < 3; w++)
            {
                Ui.Label(screen, names[w], Mid, 0, y, 1000, 70, 42, Ui.Muted);
                y -= 130;
                for (int n = first[w]; n < first[w + 1]; n++)
                {
                    int i = n - first[w], level = n;
                    bool open = Progress.Unlocked(n);
                    var b = Ui.Button(screen, open ? n.ToString() : null, Mid, (i % 6 - 2.5f) * 168, y - i / 6 * 172, 150, 154,
                        open ? Ui.Soft : Ui.Card, Ui.Text, () => StartLevel(level), 50);
                    b.interactable = open;
                    if (open) Ui.Stars(b.transform, Progress.Stars(n), -50, 34, 38);
                    else Ui.Picture(b.transform, "ikon_kilit", Mid, 0, 0, 56).color = Ui.Hex("555b96");
                }
                y -= (first[w + 1] - first[w] - 1) / 6 * 172 + 140;
            }
        }

        void StartLevel(int number)
        {
            CloseBoard();
            NewScreen();
            levelNumber = number;
            fullPreview = false;
            board = new GameObject("Board").AddComponent<Board>();
            board.Load(Resources.Load<LevelData>("Levels/Level" + number.ToString("00")));
            BuildHud();
            Plan();
            if (!string.IsNullOrEmpty(board.level.tutorial)) Toast(board.level.tutorial, 6f);
        }

        void BuildHud()
        {
            Ui.IconButton(screen, "ikon_yenile", TopLeft, 92, -92, Ui.Soft, Ui.Text, () => StartLevel(levelNumber));
            Ui.Label(screen, "Bölüm " + levelNumber, TopMid, -70, -92, 480, 100, 62, Ui.Text);
            Ui.IconButton(screen, "ikon_ipucu", TopRight, -232, -92, Ui.Yellow, Ui.Ink, Hint);
            Ui.IconButton(screen, "ikon_duraklat", TopRight, -92, -92, Ui.Soft, Ui.Text, Pause);

            dock = Ui.Rect("Dock", screen, Vector2.zero, new Vector2(1f, 0f), new Vector2(0, 120), new Vector2(0, 240));
            Ui.Panel(dock, Ui.Card);
            slots.Clear();
            counts.Clear();
            float x = 116;
            foreach (var kind in Kinds)
            {
                if (board.level.CountOf(kind) == 0) continue;
                var slot = Ui.At(kind.ToString(), dock, new Vector2(0f, 0.5f), x, 0, 184, 200);
                Ui.Panel(slot, Ui.Soft);
                Ui.Picture(slot, Board.SpriteOf(kind), Mid, 0, 26, kind == ObjType.Small ? 84 : 124);
                counts[kind] = Ui.Label(slot, "", Mid, 0, -66, 180, 50, 38, Ui.Text);
                slots[kind] = slot;
                x += 200;
            }
            var launch = Ui.Button(dock, "Fırlat", new Vector2(1f, 0.5f), -198, 0, 340, 170, Ui.Orange, Ui.Ink, LaunchOrStop, 60);
            launchLabel = launch.GetComponentInChildren<Text>();
        }

        void Plan()
        {
            state = State.Plan;
            launchLabel.text = "Fırlat";
            board.ship.localPosition = board.level.shipStart;
            board.ship.localRotation = Quaternion.identity;
            board.ship.gameObject.SetActive(true);
            board.crystal.SetActive(true);
            board.ShowArrow(true);
            board.SetFace("");
            Refresh();
        }

        void Refresh()
        {
            foreach (var pair in counts)
            {
                int left = board.level.CountOf(pair.Key) - board.Used(pair.Key);
                pair.Value.text = "× " + left;
                slots[pair.Key].GetComponent<Image>().color = left > 0 ? Ui.Soft : Ui.Ink;
            }
            board.ShowPreview(fullPreview);
        }

        void LaunchOrStop()
        {
            if (state == State.Fly)
            {
                board.ArchiveTrail();
                Plan();
                return;
            }
            if (state != State.Plan) return;
            CancelDrag();
            sadUntil = 0f;
            EndInspect();
            state = State.Fly;
            board.ShowArrow(false);
            launchLabel.text = "Durdur";
            board.HidePreview();
            board.StartTrail();
            sim = board.CreateSim();
            previous = current = board.level.shipStart;
            board.ExtendTrail(current);
            HideToast();
            Sfx.Play("firlat");
        }

        void Hint()
        {
            if (state != State.Plan || fullPreview) return;
            CancelDrag();
            RewardedAds.Show(() =>
            {
                if (state != State.Plan) return;
                fullPreview = true;
                Toast("Bu bölümde artık yolun tamamını görüyorsun.", 3f);
                Refresh();
            });
        }

        void FixedUpdate()
        {
            if (state != State.Fly || paused) return;
            bool hadCrystal = sim.crystalTaken;
            SimResult result = sim.Step();
            previous = current;
            current = new Vector2(sim.x, sim.y);
            if (sim.teleported)
            {
                previous = current;
                board.StartTrail();
                Sfx.Play("isinlan");
            }
            board.ExtendTrail(current);
            if (sim.crystalTaken && !hadCrystal)
            {
                board.crystal.SetActive(false);
                board.Explode(board.level.crystal, Ui.Hex("59d6ff"), 12, 2.5f);
                Sfx.Play("kristal");
            }
            if (result == SimResult.Goal) Win();
            else if (result != SimResult.Flying) Fail(result);
        }

        void Fail(SimResult result)
        {
            Sfx.Play(result == SimResult.Crash ? "carpma" : "kayip");
            if (result == SimResult.Crash || result == SimResult.Swallowed) board.Explode(current, Ui.Orange, 22, 4.5f);
            board.ArchiveTrail();
            Plan();
            sadUntil = Time.time + 2.5f;
            board.SetFace("_uzgun");
            Toast(result == SimResult.Crash ? "Çarptın! Yerleşimi değiştir ve tekrar dene."
                : result == SimResult.Swallowed ? "Kara delik gemiyi yuttu!"
                : result == SimResult.Lost ? "Gemi uzayda kayboldu."
                : "Süre doldu, gemi yörüngede kaldı.", 2.5f, "uzayli_uzgun");
        }

        void Win()
        {
            state = State.Over;
            Sfx.Play("basari");
            board.ship.gameObject.SetActive(false);
            bool par = board.UsedTotal() <= board.level.parPlanets;
            int stars = 1 + (sim.crystalTaken ? 1 : 0) + (par ? 1 : 0);
            Progress.Save(levelNumber, stars);
            HideToast();
            overlay = Dialog(1120);
            bool final = levelNumber == Progress.LevelCount;
            Ui.Picture(overlay, "uzayli_mutlu", Mid, 0, 370, 280);
            Ui.Label(overlay, final ? "Evine ulaştı!" : "Harika!", Mid, 0, 170, 800, 110, 84, Ui.Text);
            Ui.Stars(overlay, stars, 40, 130, 160);
            Ui.Label(overlay, (sim.crystalTaken ? "Kristal toplandı" : "Kristal kaçtı") + "\n" +
                (par ? "Az gezegen yıldızı alındı" : "En fazla " + board.level.parPlanets + " gezegenle dene"), Mid, 0, -105, 800, 120, 40, Ui.Muted, false);
            Ui.Button(overlay, final ? "Eve in" : "Sonraki bölüm", Mid, 0, -270, 760, 150, Ui.Orange, Ui.Ink, () =>
            {
                if (final) ShowFinale(0);
                else StartLevel(levelNumber + 1);
            }, 56);
            Ui.Button(overlay, "Tekrar", Mid, -195, -440, 370, 130, Ui.Soft, Ui.Text, () => StartLevel(levelNumber));
            Ui.Button(overlay, "Bölümler", Mid, 195, -440, 370, 130, Ui.Soft, Ui.Text, ShowMap);
        }

        void Pause()
        {
            if (paused || state == State.Over) return;
            CancelDrag();
            paused = true;
            overlay = Dialog(820);
            Ui.Label(overlay, "Duraklatıldı", Mid, 0, 280, 800, 110, 76, Ui.Text);
            Ui.Button(overlay, "Devam et", Mid, 0, 100, 700, 150, Ui.Orange, Ui.Ink, Resume, 56);
            Ui.Button(overlay, "Baştan başla", Mid, 0, -80, 700, 140, Ui.Soft, Ui.Text, () => StartLevel(levelNumber));
            Ui.Button(overlay, "Bölümler", Mid, 0, -250, 700, 140, Ui.Soft, Ui.Text, ShowMap);
        }

        void Resume()
        {
            Destroy(overlay.parent.gameObject);
            overlay = null;
            paused = false;
        }

        RectTransform Dialog(float height)
        {
            Transform dim = Ui.Dim(screen).transform;
            RectTransform r = Ui.At("Dialog", dim, Mid, 0, 0, 900, height);
            Ui.Panel(r, Ui.Card);
            return r;
        }

        void Toast(string message, float seconds, string art = null)
        {
            HideToast();
            var r = Ui.At("Toast", screen, TopMid, 0, -260, 980, 170);
            Color c = Ui.Card;
            c.a = 0.94f;
            Ui.Panel(r, c, false);
            if (art != null) Ui.Picture(r, art, new Vector2(0f, 0.5f), 90, 0, 140);
            toast = Ui.Label(r, message, Mid, art != null ? 60 : 0, 0, art != null ? 760 : 900, 150, 38, Ui.Text, false);
            toastUntil = Time.time + seconds;
        }

        void HideToast()
        {
            if (toast != null) Destroy(toast.transform.parent.gameObject);
            toast = null;
        }

        void Update()
        {
            if (toast != null && Time.time > toastUntil) HideToast();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Back();
            if (state == State.Fly && !paused)
            {
                float t = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
                board.ship.localPosition = Vector2.Lerp(previous, current, t);
                board.ship.localRotation = Quaternion.Euler(0f, 0f, Mathf.Clamp(-sim.vx * 6f, -25f, 25f));
                board.SetFace(board.NearDanger(current) ? "_saskin" : "_mutlu");
            }
            if (state == State.Plan && !paused)
            {
                if (sadUntil > 0f && Time.time > sadUntil) { sadUntil = 0f; board.SetFace(""); }
                Drag();
            }
        }

        void EndInspect()
        {
            if (inspected != null) board.Highlight(inspected, false, true);
            inspected = null;
        }

        void Back()
        {
            if (board == null) { ShowMenu(); return; }
            if (state == State.Over) ShowMap();
            else if (paused) Resume();
            else Pause();
        }

        void Drag()
        {
            var pointer = Pointer.current;
            if (pointer == null) return;
            Vector2 screenPoint = pointer.position.ReadValue();
            Vector2 world = cam.ScreenToWorldPoint(screenPoint);

            if (pointer.press.wasPressedThisFrame && dragged == null)
            {
                foreach (var pair in slots)
                {
                    if (!RectTransformUtility.RectangleContainsScreenPoint(pair.Value, screenPoint)) continue;
                    if (board.level.CountOf(pair.Key) - board.Used(pair.Key) <= 0) return;
                    grabOffset = Vector2.up * 1.1f;
                    dragged = board.Add(pair.Key, world + grabOffset, true, true);
                    dragStart = new Vector2(float.NaN, 0f);
                    Refresh();
                    return;
                }
                if (RectTransformUtility.RectangleContainsScreenPoint(dock, screenPoint)) return;
                dragged = board.Pick(world);
                if (dragged == null)
                {
                    inspected = board.Pick(world, false);
                    if (inspected != null) board.Highlight(inspected, true, true);
                    return;
                }
                dragStart = dragged.position;
                grabOffset = dragged.position - world;
            }
            if (inspected != null && !pointer.press.isPressed) EndInspect();
            if (dragged == null) return;

            bool overDock = RectTransformUtility.RectangleContainsScreenPoint(dock, screenPoint);
            if (pointer.press.isPressed)
            {
                Vector2 target = world + grabOffset;
                if (!overDock)
                {
                    float r = Sim.RadiusOf(dragged.type);
                    target.x = Mathf.Clamp(target.x, r - Sim.HalfWidth, Sim.HalfWidth - r);
                    target.y = Mathf.Clamp(target.y, Sim.Bottom + r, Sim.Top - r);
                }
                board.Move(dragged, target);
                board.Highlight(dragged, true, board.Valid(dragged, target));
                board.ShowPreview(fullPreview);
                return;
            }

            if (dragged.fromInventory && overDock) board.Remove(dragged);
            else if (board.Valid(dragged, dragged.position))
            {
                board.Highlight(dragged, false, true);
                Sfx.Play("yerlestir");
            }
            else { CancelDrag(); return; }
            dragged = null;
            Refresh();
        }

        void CancelDrag()
        {
            if (dragged == null) return;
            if (float.IsNaN(dragStart.x)) board.Remove(dragged);
            else
            {
                board.Move(dragged, dragStart);
                board.Highlight(dragged, false, true);
            }
            dragged = null;
            Refresh();
        }
    }
}
