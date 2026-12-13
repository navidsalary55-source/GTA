using UnityEngine;

public class Bootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureWorld()
    {
        if (FindObjectOfType<WorldBuilder>() != null) return;
        var root = new GameObject("MetroLifeWorld");
        root.AddComponent<WorldBuilder>();
    }
}
