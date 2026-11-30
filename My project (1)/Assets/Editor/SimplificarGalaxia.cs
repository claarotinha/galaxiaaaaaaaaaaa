using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class SimplificarGalaxia
{
    static SimplificarGalaxia() {
        EditorSceneManager.sceneOpened += (scene, mode) => EditorApplication.delayCall += Aplicar;
        EditorApplication.delayCall += Aplicar;
    }
    [MenuItem("Galaxia/Simplificar cena")]
    public static void Aplicar() {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "SampleScene" || !scene.isLoaded) return;
        foreach (var root in scene.GetRootGameObjects()) {
            var g = root.GetComponent<GalaxiaEspiral>();
            if (g == null) continue;
            var systems = g.GetComponentsInChildren<ParticleSystem>(true);
            bool changed = false;
            foreach (var ps in systems) {
                if (ps.gameObject == g.gameObject) continue;
                int n = GalaxiaEspiral.Limite(ps.name);
                if (n == 0) { Object.DestroyImmediate(ps.gameObject); changed = true; }
                else if (ps.main.maxParticles != n && !SessionState.GetBool("GalaxiaDensidadeV2", false)) { var m = ps.main; m.maxParticles = n; changed = true; }
            }
            SessionState.SetBool("GalaxiaDensidadeV2", true);
            if (!changed) continue;
            var disk = g.transform.Find("Inclinacao/Disco em orbita");
            if (disk != null) {
                foreach (var name in new[]{"02 - Poeira","01 - Disco e gas","03 - Estrelas","04 - Nucleo"}) {
                    var group = disk.Find(name);
                    if (group != null && group.childCount == 0) Object.DestroyImmediate(group.gameObject);
                }
            }
            var axis = g.transform.Find("Inclinacao");
            var q = Quaternion.AngleAxis(g.inclinacao,Vector3.right);
            if (axis != null) axis.localRotation = q;
            var cam = Camera.main;
            if (cam != null) { cam.transform.SetPositionAndRotation(g.transform.position + q * new Vector3(0,0,-24),q); cam.orthographic = true; cam.orthographicSize = 8.5f; }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
