using System.IO;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace LunacidHandSkin
{
    [BepInPlugin(GUID, "Lunacid Hand Skin", "0.0.1")]
    public class HandSkin : BaseUnityPlugin
    {
        public const string GUID = "DeadDreamers.lunacid.handskin";

        private const string MAT_NAME = "Hand_mat";
        private const string BASE_DIR = ".BaseTex";
        private const string USER_DIR = ".UserTex";
        private const string DUMP_NAME = "HAND2_D.png";
        private static readonly string[] Extensions = { ".png", ".jpg", ".jpeg" };
        private static ConfigEntry<bool> enabled;
        private static ConfigEntry<string> imageName;
        private static string baseDir;
        private static string userDir;
        private static Material handMat;
        private static Texture vanillaTex;
        private static Texture2D userTex;

        private static HandSkin instance;

        private void Awake()
        {
            instance = this;

            string root = Path.GetDirectoryName(Info.Location);
            baseDir = Path.Combine(root, BASE_DIR);
            userDir = Path.Combine(root, USER_DIR);
            Directory.CreateDirectory(baseDir);
            Directory.CreateDirectory(userDir);

            enabled = Config.Bind("General", "Enabled", true,
                "If True: replaces hand texture with the file named below; If False: restores games default hand texture");
            imageName = Config.Bind("General", "ImageName", "",
                "Input the image name for your texture below.");

            enabled.SettingChanged += (s, e) => Reload();
            imageName.SettingChanged += (s, e) => Reload();

            new Harmony(GUID).PatchAll(typeof(HandSkin));
            Logger.LogInfo("[HandSkin] Loaded. Textures go in " + USER_DIR);
        }

        [HarmonyPatch(typeof(Weapon_scr), "OnEnable")]
        [HarmonyPostfix]
        private static void OnWeaponEnabled(Weapon_scr __instance)
        {
            if (handMat == null) Discover(__instance);
            Apply();
        }

        private static void Discover(Weapon_scr weapon)
        {
            foreach (var renderer in weapon.GetComponentsInChildren<Renderer>(true))
            {
                var mat = renderer.sharedMaterial;
                if (mat == null || !mat.name.StartsWith(MAT_NAME)) continue;

                handMat = mat;
                if (vanillaTex == null && mat.mainTexture != userTex) vanillaTex = mat.mainTexture;
                DumpVanilla();
                Reload();
                return;
            }
        }

        private static void DumpVanilla()
        {
            if (vanillaTex == null) return;
            string path = Path.Combine(baseDir, DUMP_NAME);
            if (File.Exists(path)) return;
            var rt = RenderTexture.GetTemporary(vanillaTex.width, vanillaTex.height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var previous = RenderTexture.active;
            Texture2D readable = null;
            try
            {
                Graphics.Blit(vanillaTex, rt);
                RenderTexture.active = rt;
                readable = new Texture2D(vanillaTex.width, vanillaTex.height, TextureFormat.RGBA32, false, false);
                readable.ReadPixels(new Rect(0f, 0f, vanillaTex.width, vanillaTex.height), 0, 0);
                readable.Apply(false, false);
                File.WriteAllBytes(path, readable.EncodeToPNG());
                instance.Logger.LogInfo($"[HandSkin] Wrote {BASE_DIR}/{DUMP_NAME}");
            }
            catch (System.Exception e)
            {
                instance.Logger.LogWarning($"[HandSkin] Could not dump the original texture: {e.Message}");
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                if (readable != null) Destroy(readable);
            }
        }

        private static void Reload()
        {
            if (userTex != null)
            {
                Destroy(userTex);
                userTex = null;
            }
            if (enabled.Value) userTex = LoadUserTexture();
            Apply();
        }

        private static void Apply()
        {
            if (handMat == null) return;
            Texture wanted = enabled.Value && userTex != null ? userTex : vanillaTex;
            if (wanted == null || handMat.mainTexture == wanted) return;
            handMat.mainTexture = wanted;
        }

        private static Texture2D LoadUserTexture()
        {
            string name = imageName.Value == null ? "" : imageName.Value.Trim();
            if (name.Length == 0) return null;

            string path = Resolve(name);
            if (path == null)
            {
                instance.Logger.LogWarning($"[HandSkin] No file named '{name}' in {USER_DIR}");
                return null;
            }

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, true, false);
            if (!tex.LoadImage(File.ReadAllBytes(path)))
            {
                instance.Logger.LogWarning($"[HandSkin] '{Path.GetFileName(path)}' is not a readable png or jpg");
                Destroy(tex);
                return null;
            }

            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.anisoLevel = 1;
            tex.Apply(true, false);

            instance.Logger.LogInfo($"[HandSkin] Applied {Path.GetFileName(path)} at {tex.width}x{tex.height}");
            return tex;
        }

        private static string Resolve(string name)
        {
            string direct = Path.Combine(userDir, name);
            if (File.Exists(direct)) return direct;

            foreach (string ext in Extensions)
            {
                string probe = direct + ext;
                if (File.Exists(probe)) return probe;
            }
            return null;
        }
    }
}
