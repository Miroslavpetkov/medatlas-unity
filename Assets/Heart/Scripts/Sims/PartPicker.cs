using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MedAtlas.Heart;

namespace MedAtlas.Sims
{
    /// <summary>Tap (or click) a part of the 3D scene to read about it: the model's own parts list (name, Latin name,
    /// description, function) is shown in a small card and the part is outlined. A short tap counts; a drag still orbits.
    /// A tap on empty space closes the card.</summary>
    public class PartPicker : MonoBehaviour
    {
        Camera cam; Transform canvas;
        readonly List<Dictionary<string, object>> parts = new List<Dictionary<string, object>>();
        RectTransform card; Text title, latin, body;
        // the web card (physio/partCard.ts): "Лекции | Учебник", live numbers, "Още" sections, source badge
        UIKit.Btn srcLec, srcBook, moreBtn, toBookBtn; Text liveTxt, moreTxt, badgeTxt;
        string curPid; bool curMore; float liveT;
        /// <summary>The source the student chose ("lec" = МУ Плевен lectures, "book" = textbook); it holds for every sim, as on the web.</summary>
        public static string Src = "lec";
        /// <summary>The "Провери се" quiz takes a tap ("tap in the 3D" questions): part id, or "" for nothing; true = used, no card.</summary>
        public System.Func<string, bool> Intercept;
        /// <summary>Optional: the web card for a part id and source (JSON from the bridge, partcard.ts). Without it the card shows the parts list.</summary>
        public System.Func<string, string, string> CardData;
        Transform halo; Material haloMat; Renderer picked;
        Vector2 downPos; float downTime; bool armed;

        // Z-Anatomy / scene object words -> part ids of the web models (first id that the model has wins)
        static readonly (string key, string ids)[] Aliases =
        {
            ("left ventricle", "lv|heart"), ("right ventricle", "rv|heart"), ("left atrium", "la|heart"), ("right atrium", "ra|heart"),
            ("aorta", "aorta|artery|vessels|vessel|blood"), ("vena cava", "cava|vessels|vein|vessel|blood"),
            ("left lung", "left-lung|lungs|lung"), ("right lung", "right-lung|lungs|lung"), ("lobe of", "lungs|lung|right-lung"),
            ("trachea", "trachea|airway|lungs"), ("bronch", "bronchi|bronchus|airway|trachea|lungs"), ("diaphragm", "diaphragm|lungs"), ("liver", "liver|lobule"), ("gallbladder", "bile|liver"), ("pancreas", "pancreas|beta"),
            ("spleen", "spleen"), ("stomach", "stomach|gut"), ("oesophagus", "oesophagus|gut"),
            ("duodenum", "intestine|gut"), ("jejunum", "intestine|gut"), ("colon", "intestine|gut|rectum"), ("appendix", "intestine|gut"),
            ("anal", "rectum|intestine"), ("pharynx", "oesophagus"), ("tongue", "tongue|bud|epi"), ("palate", "oesophagus"), ("epiglottis", "oesophagus|airway"),
            ("kidney", "kidney|kidneys"), ("renal", "kidney|kidneys|ureter"), ("ureter", "ureter|kidneys"), ("bladder", "bladder"), ("urethra", "bladder|duct"),
            ("suprarenal", "adrenal"), ("thyroid", "thyroid"), ("parathyroid", "parathyroid"), ("hypophysis", "pituitary|hypothalamus"),
            ("thalamus", "thalamus|scn|vlpo|arousal"), ("cerebellum", "cerebellum"), ("medulla", "medulla|centre|nts"), ("pons", "medulla|arousal"),
            ("midbrain", "snc|arousal"), ("corpus callosum", "cortex|brain"), ("testis", "testis"), ("epididymis", "duct"), ("ductus deferens", "duct"),
            ("ejaculatory", "duct"), ("prostate", "prostate"), ("seminal", "prostate"), ("penis", "testis"), ("glans", "testis"),
            ("uterus", "uterus|endometrium"), ("cervix", "cervix|uterus"), ("ovary", "ovary|follicle"), ("uterine tube", "tube"),
            ("femur", "bone"), ("tibia", "bone"), ("fibula", "bone"), ("patella", "tendon|bone"),
            ("rectus femoris", "quad|muscle"), ("vastus", "quad|muscle"), ("biceps femoris", "ham|muscle"), ("gastrocnemius", "muscle|pool"), ("soleus", "muscle|pool"),
            ("femoral nerve", "ia|nerve"), ("sciatic", "nerve|motor"), ("saphenous", "vein|pool"), ("popliteal vein", "vein|valve"), ("femoral vein", "vein|valve"),
            ("cornea", "cornea"), ("sclera", "cornea"), ("iris", "iris"), ("lens", "lens"), ("retina", "retina|fovea"), ("vitreous", "lens"), ("optic nerve", "retina"),
            ("rectus muscle", "eyes|muscle"), ("oblique muscle", "eyes|muscle"), ("levator", "eyes"),
            ("tympanic", "drum"), ("malleus", "ossicle"), ("incus", "ossicle"), ("stapes", "ossicle|oval"), ("cochlea", "bm|ihc|ohc|wave"),
            ("vestibule", "canals|macula|cupula"), ("vestibular nerve", "nerve"), ("cochlear nerve", "nerve"),
            ("olfactory", "bulb|orn|crib"), ("nasal", "epi|orn|cilia"), ("concha", "epi"),
            ("sympathetic", "chain"), ("vagus", "vagus"), ("spinal cord", "cord|horn"),
        };

        // class of an organ part (OrganView) -> part ids
        static readonly (string cls, string ids)[] ClassIds =
        {
            ("heart", "heart|lv"), ("lung", "lungs|lung|right-lung|left-lung"), ("artery", "aorta|artery|vessels|vessel"), ("vein", "vein|vessels|cava|vessel"),
            ("kidney", "kidney|kidneys"), ("cortex", "cortex|brain|prefrontal"), ("cerebellum", "cerebellum"), ("brainstem", "medulla|arousal"), ("deep", "thalamus|striatum"),
            ("gland", "pituitary|adrenal|prostate"), ("bone", "bone"), ("muscle", "muscle|quad"), ("muscle2", "muscle|ham"), ("nerve", "nerve"),
            ("intestine", "intestine|gut"), ("cord", "cord"), ("airway", "trachea|airway"),
        };

        /// <summary>Called with the part id when a known part is tapped (the model may do an action for it).</summary>
        public System.Action<string> OnPart;

        /// <summary>Called with the tapped object (any part, also those the model does not describe), and with null when
        /// a tap hits nothing; `twice` is a second tap on the same object within 0.35 s (focus).</summary>
        public System.Action<Renderer, bool> OnPicked;

        /// <summary>Optional: a hit point the live section has cut away does not count.</summary>
        public System.Func<Vector3, bool> Keep;
        Renderer lastTap; float lastTapTime;
        /// <summary>The part card (the tools bar sits under it).</summary>
        public RectTransform Card => card;

        /// <summary>Landscape: x of the card's centre on the canvas (the free 3D area between the side panels), not the screen centre.</summary>
        public System.Func<float> CenterX;
        /// <summary>Landscape: width of that free area (the tools bar is scaled down to fit it).</summary>
        public System.Func<float> FreeWidth;

        /// <summary>The name on the card of the last tapped part.</summary>
        public string Title => title != null ? title.text : "";

        /// <summary>Parts (object names) that are picked by their box, label included, not only by their triangles:
        /// small targets such as the thin auscultation rings, which a tap in the ring's middle would otherwise miss
        /// (the web picks them by the ring and its letter label).</summary>
        public readonly HashSet<string> BoxPick = new HashSet<string>();

        public static PartPicker Attach(GameObject host, Camera cam, Transform canvas, List<object> partsList)
        {
            var p = host.AddComponent<PartPicker>(); p.cam = cam; p.canvas = canvas;
            if (partsList != null) foreach (var o in partsList) { var d = MiniJson.O(o); if (d != null) p.parts.Add(d); }
            p.BuildCard();
            return p;
        }

        void BuildCard()
        {
            card = UIKit.Rect("PartCard", canvas, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(720, 200));
            UIKit.PanelImage(card, UIKit.Card);
            var line = UIKit.Rect("Accent", card, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(5, 0));
            UIKit.PanelImage(line, UIKit.Accent, false);
            title = UIKit.LabelAt(card, "", 26, UIKit.TextMain, new Vector2(24, -16), new Vector2(672, 34), UIKit.SemiBold);
            latin = UIKit.LabelAt(card, "", 17, UIKit.Accent, new Vector2(24, -52), new Vector2(672, 24), UIKit.Italic);
            body = UIKit.LabelAt(card, "", 17, UIKit.TextMain, new Vector2(24, -82), new Vector2(672, 100));
            liveTxt = UIKit.LabelAt(card, "", 16, UIKit.Accent, Vector2.zero, new Vector2(672, 24), UIKit.SemiBold);
            moreTxt = UIKit.LabelAt(card, "", 16, UIKit.TextMain, Vector2.zero, new Vector2(672, 24)); moreTxt.supportRichText = true;
            badgeTxt = UIKit.LabelAt(card, "", 14, UIKit.TextDim, Vector2.zero, new Vector2(480, 22), UIKit.Italic);
            srcLec = CardBtn("Лекции", () => { Src = "lec"; curMore = false; Render(); });
            srcBook = CardBtn("Учебник", () => { Src = "book"; curMore = false; Render(); });
            moreBtn = CardBtn("Още ↓", () => { curMore = !curMore; Render(); });
            toBookBtn = CardBtn("Виж в учебника →", () => { Src = "book"; curMore = false; Render(); });
            card.gameObject.SetActive(false);
            haloMat = Opacity.Glass(new Color(1f, 0.95f, 0.6f), 0.05f, 0.45f);
            var h = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(h.GetComponent<Collider>());
            h.name = "PickHalo"; h.GetComponent<Renderer>().sharedMaterial = haloMat; halo = h.transform; h.SetActive(false);
        }

        UIKit.Btn CardBtn(string label, UnityEngine.Events.UnityAction a)
        {
            var b = UIKit.Button(card, label, Vector2.zero, new Vector2(120, 36), a, 15);
            var rt = b.Button.GetComponent<RectTransform>(); rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
            b.Button.gameObject.SetActive(false);
            return b;
        }

        static void Put(UIKit.Btn b, float x, float y, float w, float h, int font)
        {
            var rt = b.Button.GetComponent<RectTransform>(); rt.anchoredPosition = new Vector2(x, y); rt.sizeDelta = new Vector2(w, h);
            b.Text.fontSize = font; b.Button.gameObject.SetActive(true);
        }

        static float Fit(Text t, float x, float y, float w)
        {
            t.rectTransform.anchoredPosition = new Vector2(x, y); t.rectTransform.sizeDelta = new Vector2(w, 100);
            float h = string.IsNullOrEmpty(t.text) ? 0 : t.preferredHeight + 2; t.rectTransform.sizeDelta = new Vector2(w, h);
            t.gameObject.SetActive(h > 0);
            return h;
        }

        /// <summary>Draw the web card for the current part from the bridge (as openCard() on the web).</summary>
        void Render()
        {
            var d = curPid != null && CardData != null ? MiniJson.O(MiniJson.Parse(CardData(curPid, Src))) : null;
            if (d == null) return;
            bool portrait = Screen.height > Screen.width;
            float k = portrait ? 1.55f : 1f;
            var crt = (RectTransform)canvas;
            float w = Mathf.Min(portrait ? 1000f : 720f, crt.rect.width - 32f);
            if (!portrait && FreeWidth != null) w = Mathf.Min(w, Mathf.Max(420f, FreeWidth()));   // stay between the side panels
            float iw = w - 48, x = 24;
            title.text = MiniJson.S(d, "name"); latin.text = MiniJson.S(d, "latin");
            title.fontSize = Mathf.RoundToInt(26 * k); latin.fontSize = Mathf.RoundToInt(17 * k); body.fontSize = Mathf.RoundToInt(17 * k);
            liveTxt.fontSize = moreTxt.fontSize = Mathf.RoundToInt(16 * k); badgeTxt.fontSize = Mathf.RoundToInt(14 * k);
            float y = -16;
            y -= Fit(title, x, y, iw);
            y -= Fit(latin, x, y, iw) + 8;
            bool lec = d.TryGetValue("lectures", out var lo) && lo is bool lb && lb;
            string src = MiniJson.S(d, "src");
            if (lec)
            {
                float bh = 36 * k, bw = 120 * k;
                Put(srcLec, x, y, bw, bh, Mathf.RoundToInt(15 * k)); Put(srcBook, x + bw + 6, y, bw, bh, Mathf.RoundToInt(15 * k));
                srcLec.On = src == "lec"; srcBook.On = src == "book";
                y -= bh + 10;
            }
            else { srcLec.Button.gameObject.SetActive(false); srcBook.Button.gameObject.SetActive(false); }
            var parts = new List<string>();
            foreach (var o in MiniJson.L(d.ContainsKey("live") ? d["live"] : null)) { var l = MiniJson.O(o); parts.Add(MiniJson.S(l, "label") + " " + MiniJson.S(l, "value") + (MiniJson.S(l, "unit") != "" ? " " + MiniJson.S(l, "unit") : "")); }
            liveTxt.text = string.Join("  ·  ", parts);
            if (!portrait || curMore) { float lh = Fit(liveTxt, x, y, iw); if (lh > 0) y -= lh + 6; } else liveTxt.gameObject.SetActive(false);
            string text = MiniJson.S(d, "text");
            body.supportRichText = true; body.color = text != "" ? UIKit.TextMain : UIKit.TextDim;
            body.text = text != "" ? text : MiniJson.S(d, "none");
            y -= Fit(body, x, y, iw) + 8;
            bool toBook = text == "" && d.TryGetValue("toBook", out var tb) && tb is bool tbb && tbb;
            if (toBook) { Put(toBookBtn, x, y, 220 * k, 36 * k, Mathf.RoundToInt(15 * k)); y -= 36 * k + 8; } else toBookBtn.Button.gameObject.SetActive(false);
            var more = MiniJson.L(d.ContainsKey("more") ? d["more"] : null);
            if (curMore && text != "")
            {
                var sb = new System.Text.StringBuilder();
                foreach (var o in more) { var m = MiniJson.O(o); if (sb.Length > 0) sb.Append("\n\n"); sb.Append("<b>").Append(MiniJson.S(m, "h")).Append("</b>\n").Append(MiniJson.S(m, "t")); }
                moreTxt.text = more.Count > 0 ? sb.ToString() : "Това е всичко, което източникът казва за тази част.";
                y -= Fit(moreTxt, x, y, iw) + 8;
            }
            else moreTxt.gameObject.SetActive(false);
            badgeTxt.text = MiniJson.S(d, "badge");
            float fh = 0;
            if (text != "") { moreBtn.Text.text = curMore ? "По-малко ↑" : "Още ↓"; Put(moreBtn, x + iw - 150 * k, y, 150 * k, 34 * k, Mathf.RoundToInt(15 * k)); fh = 34 * k; }
            else moreBtn.Button.gameObject.SetActive(false);
            float bwid = text != "" ? iw - 160 * k : iw;
            float bh2 = Fit(badgeTxt, x, y - 6, bwid);
            y -= Mathf.Max(fh, bh2 + 6) + 16;
            card.anchoredPosition = new Vector2(portrait || CenterX == null ? 0 : CenterX(), portrait ? -210 : -120);
            card.sizeDelta = new Vector2(w, -y);
            card.SetAsLastSibling(); card.gameObject.SetActive(true);
        }

        static bool OverUI(Vector2 screen)
        {
            var es = EventSystem.current; if (es == null) return false;
            var results = new List<RaycastResult>();
            es.RaycastAll(new PointerEventData(es) { position = screen }, results);
            return results.Exists(r => r.module is GraphicRaycaster);
        }

        void Update()
        {
            var ptr = Pointer.current;
            if (ptr != null)
            {
                var pos = ptr.position.ReadValue();
                if (ptr.press.wasPressedThisFrame) { downPos = pos; downTime = Time.unscaledTime; armed = !OverUI(pos); }
                if (ptr.press.wasReleasedThisFrame && armed)
                {
                    armed = false;
                    float slop = Mathf.Max(10f, Screen.dpi > 0 ? Screen.dpi * 0.08f : 12f);   // a short tap, not an orbit drag
                    if ((pos - downPos).magnitude < slop && Time.unscaledTime - downTime < 0.45f) Tap(pos);
                }
            }
            if (curPid != null && card.gameObject.activeSelf && liveTxt.text != "")
            {
                liveT += Time.unscaledDeltaTime;
                if (liveT > 0.5f) { liveT = 0; Render(); }   // the live numbers on the card follow the model
            }
            if (halo.gameObject.activeSelf)
            {
                if (picked == null || !picked.gameObject.activeInHierarchy) { Hide(); return; }
                var b = picked.bounds; halo.position = b.center;
                halo.localScale = b.size * (1.08f + 0.04f * Mathf.Sin(Time.unscaledTime * 5f)) + Vector3.one * 0.04f;
            }
        }

        // Picking ray-casts the meshes themselves (bounds first, then the triangles): the WebGL build strips the engine's
        // primitive colliders, so physics ray casts find nothing there.
        readonly Dictionary<Mesh, (Vector3[] v, int[] t)> meshCache = new Dictionary<Mesh, (Vector3[], int[])>();

        static bool RayTri(Ray r, Vector3 a, Vector3 b, Vector3 c, out float t)
        {
            t = 0; var e1 = b - a; var e2 = c - a; var p = Vector3.Cross(r.direction, e2); float det = Vector3.Dot(e1, p);
            if (Mathf.Abs(det) < 1e-9f) return false;
            float inv = 1f / det; var s = r.origin - a; float u = Vector3.Dot(s, p) * inv; if (u < 0 || u > 1) return false;
            var q = Vector3.Cross(s, e1); float v = Vector3.Dot(r.direction, q) * inv; if (v < 0 || u + v > 1) return false;
            t = Vector3.Dot(e2, q) * inv; return t > 0;
        }

        bool HitMesh(Renderer r, Ray world, out float dist)
        {
            dist = float.MaxValue;
            Mesh mesh = r is SkinnedMeshRenderer smr ? smr.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh;
            if (mesh == null || !mesh.isReadable) return r.bounds.IntersectRay(world, out dist);   // built-in primitives may not be readable in a build: their box is close enough
            if (!meshCache.TryGetValue(mesh, out var md)) { md = (mesh.vertices, mesh.triangles); meshCache[mesh] = md; }
            var tr = r.transform;
            var local = new Ray(tr.InverseTransformPoint(world.origin), tr.InverseTransformVector(world.direction));   // with the scale: flattened parts (the diaphragm dome) need it
            bool hit = false; float best = float.MaxValue;
            for (int i = 0; i + 2 < md.t.Length; i += 3)
                if (RayTri(local, md.v[md.t[i]], md.v[md.t[i + 1]], md.v[md.t[i + 2]], out float tl) && tl < best) { best = tl; hit = true; }
            if (hit) dist = Vector3.Distance(world.origin, tr.TransformPoint(local.origin + local.direction * best));
            return hit;
        }

        void Tap(Vector2 screen)
        {
            var ray = cam.ScreenPointToRay(screen);
            var hits = new List<(Renderer r, float d)>();
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
                bool box = BoxPick.Count > 0 && BoxPick.Contains(r.gameObject.name);
                if (r.gameObject.layer == 2 && !box) continue;   // Ignore Raycast: labels, particles and lines of the web scene
                if (r.transform == halo || !r.enabled || !r.gameObject.activeInHierarchy || r.GetComponentInParent<Canvas>() != null) continue;
                if (box)
                {
                    var bb = r.bounds; bb.Expand(bb.size.magnitude * 0.35f);   // a little slack around a small target
                    if (bb.IntersectRay(ray, out float bd)) hits.Add((r, bd));
                    continue;
                }
                if (!r.bounds.IntersectRay(ray)) continue;
                if (HitMesh(r, ray, out float d) && (Keep == null || Keep(ray.GetPoint(d)))) hits.Add((r, d));
            }
            hits.Sort((a, b) => a.d.CompareTo(b.d));
            Renderer best = null; Renderer smallestGlass = null; float glassVol = float.MaxValue;
            foreach (var (r, _) in hits)
            {
                bool glass = r.sharedMaterial != null && r.sharedMaterial.renderQueue >= 3000;
                if (!glass) { best = r; break; }   // the first solid thing behind any glass is what was meant
                var s = r.bounds.size; float v = s.x * s.y * s.z;
                if (v < glassVol) { glassVol = v; smallestGlass = r; }
            }
            if (best == null) best = smallestGlass;
            if (Intercept != null && Intercept(best == null ? "" : PartIdOf(best))) { Hide(); lastTap = null; return; }
            if (best == null) { Hide(); OnPicked?.Invoke(null, false); lastTap = null; return; }
            bool twice = best == lastTap && Time.unscaledTime - lastTapTime < 0.35f;
            lastTap = best; lastTapTime = Time.unscaledTime;
            Show(best);
            OnPicked?.Invoke(best, twice);
        }

        string PartIdOf(Renderer r)
        {
            string name = r.gameObject.name, cls = null;
            var ov = r.GetComponentInParent<OrganView>();
            if (ov != null) { var pt = ov.Parts.Find(x => x.Name == name); if (pt != null) cls = pt.Cls; }
            var part = Find(name, cls);
            return part != null ? MiniJson.S(part, "id") : name;
        }

        void Show(Renderer r)
        {
            string name = r.gameObject.name, cls = null;
            var ov = r.GetComponentInParent<OrganView>();
            if (ov != null) { var pt = ov.Parts.Find(x => x.Name == name); if (pt != null) cls = pt.Cls; }
            var part = Find(name, cls);
            string t, l, d;
            if (part != null)
            {
                t = MiniJson.S(part, "name"); l = MiniJson.S(part, "latin");
                string desc = MiniJson.S(part, "description"), fn = MiniJson.S(part, "fn");
                d = desc + (string.IsNullOrEmpty(fn) ? "" : "\n<b>Функция:</b> " + fn);
            }
            else
            {
                // no matching entry in this model: still name what was tapped (anatomical name of the mesh)
                t = name.Contains("|") ? name.Split('|')[0] : name.Replace(".l", " (ляво)").Replace(".r", " (дясно)");
                l = ""; d = "Тази структура е част от 3D модела; моделът няма отделно описание за нея.";
            }
            if (part != null) OnPart?.Invoke(MiniJson.S(part, "id"));
            if (part != null && CardData != null)
            {
                string id = MiniJson.S(part, "id");
                if (id != curPid) curMore = false;
                curPid = id; liveT = 0;
                Render();
                picked = r; halo.gameObject.SetActive(!CoversScreen(r.bounds));
                return;
            }
            curPid = null;
            foreach (var b in new[] { srcLec, srcBook, moreBtn, toBookBtn }) b.Button.gameObject.SetActive(false);
            liveTxt.gameObject.SetActive(false); moreTxt.gameObject.SetActive(false); badgeTxt.gameObject.SetActive(false);
            body.color = UIKit.TextMain;
            title.text = t; latin.text = l; body.supportRichText = true; body.text = d;
            // portrait phones scale the 1920-wide canvas down a lot: bigger type, and the card sits below the title
            bool portrait = Screen.height > Screen.width;
            title.fontSize = portrait ? 38 : 26; latin.fontSize = portrait ? 26 : 17; body.fontSize = portrait ? 27 : 17;
            card.anchoredPosition = new Vector2(portrait || CenterX == null ? 0 : CenterX(), portrait ? -210 : -120);
            // size the card to its text and keep it inside the screen width
            var crt = (RectTransform)canvas;
            float w = Mathf.Min(720f, crt.rect.width - 32f);
            if (!portrait && FreeWidth != null) w = Mathf.Min(w, Mathf.Max(420f, FreeWidth()));
            float lh = string.IsNullOrEmpty(l) ? 0 : latin.fontSize * 1.4f;
            title.rectTransform.sizeDelta = new Vector2(w - 48, title.fontSize * 1.35f);
            float th = Mathf.Max(title.fontSize * 1.35f, title.preferredHeight + 4);   // long names wrap onto a second line
            title.rectTransform.sizeDelta = new Vector2(w - 48, th); latin.rectTransform.sizeDelta = new Vector2(w - 48, lh);
            latin.rectTransform.anchoredPosition = new Vector2(24, -16 - th);
            body.rectTransform.sizeDelta = new Vector2(w - 48, 100);
            float bh = body.preferredHeight; body.rectTransform.sizeDelta = new Vector2(w - 48, bh);
            body.rectTransform.anchoredPosition = new Vector2(24, -22 - th - lh);
            card.sizeDelta = new Vector2(w, 22 + th + lh + bh + 22);
            card.SetAsLastSibling(); card.gameObject.SetActive(true);
            picked = r; halo.gameObject.SetActive(!CoversScreen(r.bounds));
        }

        // a big part (the skin of the whole body) would get a large halo box over the view: show only the card then
        bool CoversScreen(Bounds b)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var c = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var sp = cam.WorldToScreenPoint(c); if (sp.z <= 0) return true;
                x0 = Mathf.Min(x0, sp.x); y0 = Mathf.Min(y0, sp.y); x1 = Mathf.Max(x1, sp.x); y1 = Mathf.Max(y1, sp.y);
            }
            float w = Mathf.Min(x1, Screen.width) - Mathf.Max(x0, 0), h = Mathf.Min(y1, Screen.height) - Mathf.Max(y0, 0);
            return w > 0 && h > 0 && w * h > 0.06f * Screen.width * Screen.height;
        }

        public void Hide() { if (card) card.gameObject.SetActive(false); if (halo) halo.gameObject.SetActive(false); picked = null; curPid = null; }

        Dictionary<string, object> ById(string id)
        {
            foreach (var p in parts) if (string.Equals(MiniJson.S(p, "id"), id, System.StringComparison.OrdinalIgnoreCase)) return p;
            return null;
        }

        Dictionary<string, object> FirstOf(string ids)
        {
            foreach (var id in ids.Split('|')) { var p = ById(id.Trim()); if (p != null) return p; }
            return null;
        }

        Dictionary<string, object> Find(string objName, string cls)
        {
            if (parts.Count == 0) return null;
            if (objName.Contains("|") || ById(objName) != null) { var p = FirstOf(objName); if (p != null) return p; }   // tagged cell-scene objects
            string low = objName.ToLowerInvariant();
            foreach (var (key, ids) in Aliases) if (low.Contains(key)) { var p = FirstOf(ids); if (p != null) return p; }
            if (cls != null) foreach (var (c, ids) in ClassIds) if (c == cls) { var p = FirstOf(ids); if (p != null) return p; }
            foreach (var p in parts) { var id = MiniJson.S(p, "id"); if (id != null && id.Length >= 3 && low.Contains(id.ToLowerInvariant())) return p; }
            return null;
        }
    }
}

