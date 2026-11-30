using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(ParticleSystem))]
public class GalaxiaEspiral : MonoBehaviour
{
    [Range(0f, 0.5f)] public float velocidadeAngular = .12f;
    [Range(.2f, 1f)] public float tamanhoGalaxia = .65f;
    [Range(0f, 85f)] public float inclinacao = 60f;
    [Range(0f, 360f)] public float angulo = 18f;
    [Range(.1f, 1f)] public float densidade = 1f;
    System.Random rng = new System.Random(881126);
    Transform disco;
    Material suave, estrela, halo, poeira;
    const float Vida = 3600f;

    void Start()
    {
        var original = GetComponent<ParticleSystem>();
        original.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        var camera = Camera.main;
        if (camera != null)
        {
            camera.transform.SetPositionAndRotation(transform.position + Quaternion.AngleAxis(inclinacao, Vector3.right) * new Vector3(0,0,-24), Quaternion.AngleAxis(inclinacao, Vector3.right));
            camera.orthographic = true;
            camera.orthographicSize = 8.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.003f,.004f,.012f,1);
            camera.allowHDR = false;
            var data = camera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            if (data != null) data.renderPostProcessing = false;
        }
        foreach (var ps in GetComponentsInChildren<ParticleSystem>(true)) {
            if (ps.gameObject == gameObject) continue;
            int limite = Limite(ps.gameObject.name);
            if (limite == 0) { ps.gameObject.SetActive(false); continue; }
        }
        var fundo = transform.Find("Espaco");
        if (fundo != null && camera != null) fundo.rotation = camera.transform.rotation;
        Sistema(fundo,"Estrelas distantes",750,()=>Fundo(camera != null ? camera.orthographicSize * camera.aspect * 1.05f : 16f, 9f, 13f),estrela,C("6E8ECF",.24f),C("E8F4FF",.82f),.013f,.060f,-30);
        var eixo = transform.Find("Inclinacao");
        eixo.localRotation = Quaternion.AngleAxis(inclinacao,Vector3.right);
        disco = eixo.Find("Disco em orbita");
        disco.localScale = Vector3.one * tamanhoGalaxia;
        if (velocidadeAngular < .05f) velocidadeAngular = .12f;
        var g = disco.Find("01 - Disco e gas");
        Sistema(g,"Gas espiral azul",6200,()=>U()<.62f ? DiscoPreenchido(7.7f,.10f) : Braco(.65f,7.9f,.67f,.04f,.10f),suave,C("234B90",.028f),C("7BAEFF",.11f),.32f,.90f,-18);
        g=disco.Find("02 - Poeira");
        g=disco.Find("03 - Estrelas");
        Sistema(g,"Estrelas dos bracos",15000,()=>U()<.55f ? DiscoPreenchido(7.7f,.09f) : Braco(.7f,7.8f,.48f,-.05f,.09f),estrela,C("709EFF",.14f),C("E9F2FF",.60f),.012f,.048f,-12);
        g=disco.Find("04 - Nucleo");
        Sistema(g,"Bojo dourado",2500,()=>Bojo(1.25f,.22f),suave,C("D18D38",.020f),C("FFE1A0",.060f),.22f,.74f,-9);
        Sistema(g,"Centro branco luminoso",1700,()=>Bojo(.46f,.13f),suave,C("FFF4CF",.055f),C("FFFDF9",.16f),.10f,.36f,-7);
    }
    public static int Limite(string nome) {
        switch(nome) {
            case "Estrelas distantes": return 900;
            case "Gas espiral azul": return 18000;
            case "Estrelas dos bracos": return 18000;
            case "Bojo dourado": return 2200;
            case "Centro branco luminoso": return 1200;
            default: return 0;
        }
    }
    void Update(){ if(disco!=null) disco.Rotate(0,0,velocidadeAngular*Mathf.Rad2Deg*Time.deltaTime,Space.Self); }
    Transform Grupo(Transform p,string n){var t=new GameObject(n).transform;t.SetParent(p,false);return t;}
    float U()=> (float)rng.NextDouble();
    float G()=>Mathf.Sqrt(-2f*Mathf.Log(Mathf.Max(.000001f,U())))*Mathf.Cos(2f*Mathf.PI*U());
    Color C(string h,float a){ColorUtility.TryParseHtmlString("#"+h,out Color c);c.a=a;return c;}
    Vector3 Fundo(float x,float y,float z)=>new Vector3((U()*2-1)*x,(U()*2-1)*y,z+U());
    Vector3 Disco(float max,float escala,float altura){float r;do{r=-escala*Mathf.Log(Mathf.Max(.00001f,U()*U()));}while(r>max);float a=U()*Mathf.PI*2;return new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),G()*altura);}
    Vector3 DiscoPreenchido(float max,float altura) {
        float r = max * Mathf.Sqrt(U());
        float a = U() * Mathf.PI * 2f;
        return new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),G()*altura);
    }
    Vector3 Bojo(float escala,float altura){float x,y;do{x=G()*escala;y=G()*escala*.82f;}while(x*x+y*y>escala*escala*8);return new Vector3(x,y,G()*altura);}
    Vector3 Braco(float min,float max,float largura,float deslocamento,float altura){
        float r=Mathf.Lerp(min,max,Mathf.Pow(U(),.90f));int arm=U()<.5f?0:1;float ramo=U()<.20f?0.85f:0;
        float a=6.1f*Mathf.Log((r+1.25f)/1.75f)+arm*Mathf.PI+ramo+deslocamento;
        a+=G()*largura/Mathf.Max(.6f,r)+.085f*Mathf.Sin(r*2.2f+arm);
        r=Mathf.Max(.03f,r+G()*largura*.55f);return new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),G()*altura);
    }
    void Sistema(Transform pai,string nome,int quantidade,Func<Vector3> ponto,Material mat,Color a,Color b,float min,float max,int ordem){
        var child = pai.Find(nome);
        if (child == null || !child.gameObject.activeInHierarchy) return;
        var ps = child.GetComponent<ParticleSystem>();
        if (ps == null) return;
        ps.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        quantidade = Mathf.Max(1, Mathf.RoundToInt(ps.main.maxParticles * densidade));
        ps.Play(false);
        for (int i=0;i<quantidade;i++) {
            var ep = new ParticleSystem.EmitParams { position = ponto(), applyShapeToPosition = ps.shape.enabled };
            ps.Emit(ep,1);
        }
    }

}
