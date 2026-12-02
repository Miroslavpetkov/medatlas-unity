using System;
using System.Runtime.InteropServices;

namespace MedAtlas.Sims
{
    /// <summary>Runs the medAtlas web physiology models (bundled JavaScript, medphysio.js) from Unity.
    /// Available in the WebGL build (the browser runs the original model code).</summary>
    public static class PhysioBridge
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int MedPhysio_Ready();
        [DllImport("__Internal")] static extern IntPtr MedPhysio_List();
        [DllImport("__Internal")] static extern IntPtr MedPhysio_Def(string id);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_Scenarios();
        [DllImport("__Internal")] static extern int MedPhysio_Create(string id, string values);
        [DllImport("__Internal")] static extern void MedPhysio_Set(int h, string values);
        [DllImport("__Internal")] static extern void MedPhysio_Act(int h, string id);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_Step(int h, double dt, int maxSamples);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_Curve(int h, int i);
        [DllImport("__Internal")] static extern void MedPhysio_Free(IntPtr p);

        [DllImport("__Internal")] static extern IntPtr MedPhysio_SceneBuild(int h);
        [DllImport("__Internal")] static extern void MedPhysio_SceneDispose(int h);
        [DllImport("__Internal")] static extern int MedPhysio_SceneFrame(int h, float dt);
        [DllImport("__Internal")] static extern int MedPhysio_SceneCopyFrame(int h, float[] dst, int cap);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_SceneStructure(int h);
        [DllImport("__Internal")] static extern int MedPhysio_SceneGeom(int h, int gid, float[] dst, int cap);
        [DllImport("__Internal")] static extern int MedPhysio_SceneIndex(int h, int gid, int tri, int[] dst, int cap);
        [DllImport("__Internal")] static extern int MedPhysio_SceneTex(int h, int tid, byte[] dst, int cap);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_SceneFit(int h, float aspect, float fov);
        [DllImport("__Internal")] static extern void MedPhysio_SceneCam(int h, float x, float y, float z);
        [DllImport("__Internal")] static extern void MedPhysio_LodBias(float b);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_SceneTool(int h, string cmd, string arg);

        [DllImport("__Internal")] static extern int MedPhysio_View2dHas(string id);
        [DllImport("__Internal")] static extern int MedPhysio_View2dOpen(int h);
        [DllImport("__Internal")] static extern void MedPhysio_View2dRect(float x, float y, float w, float h);
        [DllImport("__Internal")] static extern void MedPhysio_View2dFrame(int h, float dt, int playing);
        [DllImport("__Internal")] static extern void MedPhysio_View2dClose();
        [DllImport("__Internal")] static extern int MedPhysio_View2dPoll();
        [DllImport("__Internal")] static extern IntPtr MedPhysio_PartCard(int h, string pid, string src);
        [DllImport("__Internal")] static extern void MedPhysio_LearnRect(float x, float y, float w, float h);
        [DllImport("__Internal")] static extern int MedPhysio_LearnQuiz(int h);
        [DllImport("__Internal")] static extern int MedPhysio_LearnTap(string pid);
        [DllImport("__Internal")] static extern int MedPhysio_LearnOpen();
        [DllImport("__Internal")] static extern IntPtr MedPhysio_LearnPoll();
        [DllImport("__Internal")] static extern void MedPhysio_LearnClose();
        [DllImport("__Internal")] static extern int MedPhysio_LearnTour(int force);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_Marks();
        [DllImport("__Internal")] static extern IntPtr MedPhysio_MarkToggle(string id, string m);
        [DllImport("__Internal")] static extern int MedPhysio_Theme();
        [DllImport("__Internal")] static extern void MedPhysio_SetTheme(int light);
        [DllImport("__Internal")] static extern int MedPhysio_Muscle2dOpen();
        [DllImport("__Internal")] static extern void MedPhysio_Muscle2dFrame(float dt);
        [DllImport("__Internal")] static extern int MedPhysio_MuscleOpen(string tab, int phone);
        [DllImport("__Internal")] static extern int MedPhysio_MuscleAct(string cmd, string arg, int phone);
        [DllImport("__Internal")] static extern IntPtr MedPhysio_MuscleView();
        [DllImport("__Internal")] static extern IntPtr MedPhysio_MusclePart(string id);
        [DllImport("__Internal")] static extern int MedPhysio_MuscleChart(string kind, int w, int h, byte[] dst, int cap);
        [DllImport("__Internal")] static extern float MedPhysio_MuscleChartLen(float x, int w);

        static string Take(IntPtr p) { var s = Marshal.PtrToStringUTF8(p); MedPhysio_Free(p); return s; }

        public static bool Available => MedPhysio_Ready() == 1;
        public static string List() => Take(MedPhysio_List());
        public static string Def(string id) => Take(MedPhysio_Def(id));
        /// <summary>Clinical scenarios with one tap: [{model, preset, label, title}] (web physio/scenarios.ts).</summary>
        public static string Scenarios() => Take(MedPhysio_Scenarios());
        public static int Create(string id, string values) => MedPhysio_Create(id, values);
        public static void Set(int h, string values) => MedPhysio_Set(h, values);
        public static void Act(int h, string id) => MedPhysio_Act(h, id);
        public static string Step(int h, double dt, int maxSamples) => Take(MedPhysio_Step(h, dt, maxSamples));
        public static string Curve(int h, int i) => Take(MedPhysio_Curve(h, i));
        // scene mirror (SceneMirror.cs): the web version's own 3D scene for instance h
        public static string SceneBuild(int h) => Take(MedPhysio_SceneBuild(h));
        public static void SceneDispose(int h) => MedPhysio_SceneDispose(h);
        public static int SceneFrame(int h, float dt) => MedPhysio_SceneFrame(h, dt);
        public static int SceneCopyFrame(int h, float[] dst) => MedPhysio_SceneCopyFrame(h, dst, dst.Length);
        public static string SceneStructure(int h) => Take(MedPhysio_SceneStructure(h));
        public static int SceneGeom(int h, int gid, float[] dst) => MedPhysio_SceneGeom(h, gid, dst, dst.Length);
        public static int SceneIndex(int h, int gid, bool tri, int[] dst) => MedPhysio_SceneIndex(h, gid, tri ? 1 : 0, dst, dst.Length);
        public static int SceneTex(int h, int tid, byte[] dst) => MedPhysio_SceneTex(h, tid, dst, dst.Length);
        public static string SceneFit(int h, float aspect, float fov) => Take(MedPhysio_SceneFit(h, aspect, fov));
        /// <summary>Unity's camera in the scene (three.js world coordinates): heavy meshes pick their level of detail from it.</summary>
        public static void SceneCam(int h, float x, float y, float z) => MedPhysio_SceneCam(h, x, y, z);
        /// <summary>Below 1 the lighter levels of detail show sooner (Low quality profile).</summary>
        public static void LodBias(float b) => MedPhysio_LodBias(b);
        /// <summary>3D tools of the mirrored scene (hide / see-through / isolate, layers, section): see mirrorTool in mirror.ts.</summary>
        public static string SceneTool(int h, string cmd, string arg) => Take(MedPhysio_SceneTool(h, cmd, arg ?? ""));
        // 2D schematic mode (View2D.cs): the web 2D view in an HTML layer over the 3D area
        public static bool View2dHas(string id) => MedPhysio_View2dHas(id) == 1;
        public static bool View2dOpen(int h) => MedPhysio_View2dOpen(h) == 1;
        public static void View2dRect(float x, float y, float w, float h) => MedPhysio_View2dRect(x, y, w, h);
        public static void View2dFrame(int h, float dt, bool playing) => MedPhysio_View2dFrame(h, dt, playing ? 1 : 0);
        public static void View2dClose() => MedPhysio_View2dClose();
        /// <summary>True once after the student pressed "3D сцена" on the 2D layer.</summary>
        public static bool View2dPoll() => MedPhysio_View2dPoll() == 1;
        /// <summary>The web part card for part pid: src "lec" (lectures) or "book" (textbook); JSON, see partcard.ts.</summary>
        public static string PartCard(int h, string pid, string src) => Take(MedPhysio_PartCard(h, pid, src));
        // learning tools (instructions v4, part IV; Tools/physio-bridge/learn.ts)
        public static void LearnRect(float x, float y, float w, float h) => MedPhysio_LearnRect(x, y, w, h);
        public static bool LearnQuiz(int h) => MedPhysio_LearnQuiz(h) == 1;
        public static bool LearnTap(string pid) => MedPhysio_LearnTap(pid ?? "") == 1;
        public static bool LearnOpen() => MedPhysio_LearnOpen() == 1;
        public static string LearnPoll() => Take(MedPhysio_LearnPoll());
        public static void LearnClose() => MedPhysio_LearnClose();
        public static bool LearnTour(bool force) => MedPhysio_LearnTour(force ? 1 : 0) == 1;
        public static string Marks() => Take(MedPhysio_Marks());
        public static string MarkToggle(string id, string m) => Take(MedPhysio_MarkToggle(id, m));
        /// <summary>The web's light/dark setting ("medatlas-theme" in the browser, shared with the web version).</summary>
        public static bool LightTheme() => MedPhysio_Theme() == 1;
        public static void SetLightTheme(bool light) => MedPhysio_SetTheme(light ? 1 : 0);
        public static bool Muscle2dOpen() => MedPhysio_Muscle2dOpen() == 1;
        public static void Muscle2dFrame(float dt) => MedPhysio_Muscle2dFrame(dt);
        // muscle section (MuscleApp.cs)
        public static int MuscleOpen(string tab, bool phone) => MedPhysio_MuscleOpen(tab ?? "", phone ? 1 : 0);
        public static int MuscleAct(string cmd, string arg, bool phone) => MedPhysio_MuscleAct(cmd, arg ?? "", phone ? 1 : 0);
        public static string MuscleView() => Take(MedPhysio_MuscleView());
        public static string MusclePart(string id) => Take(MedPhysio_MusclePart(id));
        public static int MuscleChart(string kind, int w, int h, byte[] dst) => MedPhysio_MuscleChart(kind, w, h, dst, dst.Length);
        public static float MuscleChartLen(float x, int w) => MedPhysio_MuscleChartLen(x, w);
#else
        public static bool Available => false;
        public static string List() => "[]";
        public static string Def(string id) => null;
        public static string Scenarios() => "[]";
        public static int Create(string id, string values) => -1;
        public static void Set(int h, string values) { }
        public static void Act(int h, string id) { }
        public static string Step(int h, double dt, int maxSamples) => null;
        public static string Curve(int h, int i) => "[]";
        public static string SceneBuild(int h) => null;
        public static void SceneDispose(int h) { }
        public static int SceneFrame(int h, float dt) => 0;
        public static int SceneCopyFrame(int h, float[] dst) => 0;
        public static string SceneStructure(int h) => "{}";
        public static int SceneGeom(int h, int gid, float[] dst) => 0;
        public static int SceneIndex(int h, int gid, bool tri, int[] dst) => 0;
        public static int SceneTex(int h, int tid, byte[] dst) => 0;
        public static string SceneFit(int h, float aspect, float fov) => "[]";
        public static void SceneCam(int h, float x, float y, float z) { }
        public static void LodBias(float b) { }
        public static string SceneTool(int h, string cmd, string arg) => "";
        public static bool View2dHas(string id) => false;
        public static bool View2dOpen(int h) => false;
        public static void View2dRect(float x, float y, float w, float h) { }
        public static void View2dFrame(int h, float dt, bool playing) { }
        public static void View2dClose() { }
        public static bool View2dPoll() => false;
        public static string PartCard(int h, string pid, string src) => null;
        public static void LearnRect(float x, float y, float w, float h) { }
        public static bool LearnQuiz(int h) => false;
        public static bool LearnTap(string pid) => false;
        public static bool LearnOpen() => false;
        public static string LearnPoll() => "";
        public static void LearnClose() { }
        public static bool LearnTour(bool force) => false;
        public static string Marks() => "{}";
        public static string MarkToggle(string id, string m) => "";
        static bool editorLight;
        public static bool LightTheme() => editorLight;
        public static void SetLightTheme(bool light) => editorLight = light;
        public static bool Muscle2dOpen() => false;
        public static void Muscle2dFrame(float dt) { }
        public static int MuscleOpen(string tab, bool phone) => -1;
        public static int MuscleAct(string cmd, string arg, bool phone) => -1;
        public static string MuscleView() => "{}";
        public static string MusclePart(string id) => "null";
        public static int MuscleChart(string kind, int w, int h, byte[] dst) => 0;
        public static float MuscleChartLen(float x, int w) => 2.1f;
#endif
    }
}
