// Stub interfaces for compilation - these will be replaced by actual BepInEx/Unity at runtime

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BepInEx
{
    public class BaseUnityPlugin
    {
        protected Logging.ManualLogSource Logger { get; set; }
    }

    public class BepInPlugin : System.Attribute
    {
        public BepInPlugin(string guid, string name, string version) { }
    }

    public static class Paths
    {
        public static string ConfigPath => "";
    }

    namespace Logging
    {
        public class ManualLogSource
        {
            public void LogDebug(object message) { }
            public void LogInfo(object message) { }
            public void LogWarning(object message) { }
            public void LogError(object message) { }
        }
    }
}

namespace HarmonyLib
{
    public class Harmony
    {
        public Harmony(string id) { }
        public void PatchAll(Type type) { }
    }

    public class HarmonyPatch : Attribute
    {
        public HarmonyPatch() { }
        public HarmonyPatch(Type declaringType, string methodName) { }
    }
}

namespace UnityEngine
{
    public class MonoBehaviour
    {
        public GameObject gameObject { get; set; }
        public Transform transform { get; set; }
        public T GetComponent<T>() => default(T);
        public T GetComponentInChildren<T>() => default(T);
        public T AddComponent<T>() => default(T);
    }

    public class Object
    {
        public static void DontDestroyOnLoad(Object target) { }
    }

    public class GameObject : Object
    {
        public GameObject(string name) { }
        public string name { get; set; }
        public string tag { get; set; }
        public bool activeInHierarchy { get; set; }
        public SceneManagement.Scene scene { get; set; }
        public static GameObject FindWithTag(string tag) => null;
        public static GameObject Find(string name) => null;
        public T GetComponent<T>() => default(T);
        public T AddComponent<T>() => default(T);
        public T[] GetComponents<T>() => new T[0];
    }

    public class Transform
    {
    }

    public class Collider2D
    {
        public GameObject gameObject { get; set; }
        public int OverlapCollider(ContactFilter2D filter, Collider2D[] results) => 0;
    }

    public struct ContactFilter2D
    {
    }

    public class Collision2D
    {
        public Collider2D collider { get; set; }
    }

    public static class Input
    {
        public static bool GetKeyDown(KeyCode key) => false;
    }

    public enum KeyCode
    {
        F1, F2, F3, F4
    }

    public static class GUI
    {
        public static void Box(Rect position, string text) { }
        public static void Label(Rect position, string text) { }
        public static bool Button(Rect position, string text) => false;
    }

    public struct Rect
    {
        public Rect(float x, float y, float width, float height) { }
    }

    namespace SceneManagement
    {
        public static class SceneManager
        {
            public static event System.Action<Scene, LoadSceneMode> sceneLoaded;
            public static Scene GetActiveScene() => new Scene();
        }

        public struct Scene
        {
            public string name { get; set; }
        }

        public enum LoadSceneMode
        {
            Single,
            Additive
        }
    }
}

namespace System.Text.RegularExpressions
{
    public static class Regex
    {
        public static bool IsMatch(string input, string pattern, RegexOptions options = RegexOptions.None) => false;
    }

    public enum RegexOptions
    {
        None,
        IgnoreCase
    }
}