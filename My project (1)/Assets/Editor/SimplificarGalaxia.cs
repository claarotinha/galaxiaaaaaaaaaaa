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
            bool atualizarDisco = !SessionState.GetBool("GalaxiaDiscoV5", false);
            bool atualizarFundo = !SessionState.GetBool("GalaxiaFundoV3", false);
            foreach (var ps in systems) {
                if (ps.gameObject == g.gameObject) continue;
                int n = GalaxiaEspiral.Limite(ps.name);
                if (ps.name == "Estrelas distantes" && atualizarFundo) {
                    var m = ps.main;
                    m.maxParticles = 900;
                    m.startSize = new ParticleSystem.MinMaxCurve(.025f,.075f);
                    m.startColor = new ParticleSystem.MinMaxGradient(new Color(.65f,.75f,1f,.65f), Color.white);
                    m.startSpeed = 0f;
                    m.startLifetime = 3600f;
                    m.gravityModifier = 0f;
                    changed = true;
                    continue;
                }
                if (atualizarDisco && (ps.name == "Gas espiral azul" || ps.name == "Estrelas dos bracos")) {
                    var m = ps.main;
                    m.maxParticles = n;
                    if (ps.name == "Gas espiral azul") {
                        m.startSize = new ParticleSystem.MinMaxCurve(.32f,.9f);
                        m.startColor = new ParticleSystem.MinMaxGradient(new Color(.6037736f,.28952798f,.16803133f,.028f),new Color(0f,.20411676f,.5283019f,.11f));
                    }
                    changed = true;
                    continue;
                }
                if (n == 0) { Object.DestroyImmediate(ps.gameObject); changed = true; }
                else if (ps.main.maxParticles != n && !SessionState.GetBool("GalaxiaDensidadeV2", false)) { var m = ps.main; m.maxParticles = n; changed = true; }
            }
            SessionState.SetBool("GalaxiaDensidadeV2", true);
            SessionState.SetBool("GalaxiaFundoV3", true);
            SessionState.SetBool("GalaxiaDiscoV5", true);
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
