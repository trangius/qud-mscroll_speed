using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using XRL;

namespace Earendil.ScrollSpeed
{
    [HasOptionFlagUpdate(Prefix = "Option_Earendil_ScrollSpeed_")]
    public static class ScrollSpeedOptions
    {
        [OptionFlag] public static int Sensitivity = 30;

        public static float Multiplier => Sensitivity / 100f;

        [OptionFlagUpdate]
        public static void OnChanged() => ScrollSpeedBootstrap.ApplyNow();
    }

    [HasModSensitiveStaticCache]
    public static class ScrollSpeedBootstrap
    {
        static GameObject _host;
        static ScrollSpeedPatcher _patcher;

        [ModSensitiveCacheInit]
        public static void Init()
        {
            if (_host != null) return;
            _host = new GameObject("ScrollSpeed_Patcher");
            Object.DontDestroyOnLoad(_host);
            _patcher = _host.AddComponent<ScrollSpeedPatcher>();
        }

        public static void ApplyNow() => _patcher?.ApplyOnce();
    }

    public class ScrollSpeedPatcher : MonoBehaviour
    {
        void OnEnable() => StartCoroutine(Loop());

        public void ApplyOnce()
        {
            var target = ScrollSpeedOptions.Multiplier;
            foreach (var r in Resources.FindObjectsOfTypeAll<ScrollRect>())
                if (r != null) r.scrollSensitivity = target;
        }

        IEnumerator Loop()
        {
            var wait = new WaitForSeconds(0.5f);
            while (true) { ApplyOnce(); yield return wait; }
        }
    }
}
