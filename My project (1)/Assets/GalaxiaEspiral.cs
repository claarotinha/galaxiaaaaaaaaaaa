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
            camera.transform.SetPositionAndRotation(transform.position + new Vector3(0,0,-24), Quaternion.identity);
            camera.orthographic = true;
            camera.orthographicSize = 8.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.003f,.004f,.012f,1);
            camera.allowHDR = false;
            var data = camera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            if (data != null) data.renderPostProcessing = false;
        }
        var fundo = transform.Find("Espaco");
        Sistema(fundo,"Estrelas distantes",750,()=>Fundo(13,8,13),estrela,C("6E8ECF",.24f),C("E8F4FF",.82f),.013f,.060f,-30);
        Sistema(fundo,"Estrelas quentes",65,()=>Fundo(13,8,12),estrela,C("C97B61",.46f),C("FFDDB6",.78f),.025f,.08f,-29);
        Sistema(fundo,"Estrelas brilhantes",12,()=>Fundo(11,7,11),halo,C("8CB7FF",.34f),C("FFF9FF",.82f),.12f,.38f,-28);
        var eixo = transform.Find("Inclinacao");
        eixo.localRotation = Quaternion.AngleAxis(angulo,Vector3.forward)*Quaternion.AngleAxis(inclinacao,Vector3.right);
        disco = eixo.Find("Disco em orbita");
        disco.localScale = Vector3.one * tamanhoGalaxia;
        if (velocidadeAngular < .05f) velocidadeAngular = .12f;
        var g = disco.Find("01 - Disco e gas");
        Sistema(g,"Halo azul profundo",2500,()=>Disco(8.1f,3.2f,.14f),suave,C("17294F",.026f),C("527FCB",.11f),.70f,1.72f,-20);
        Sistema(g,"Disco continuo de gas",6200,()=>Disco(7.8f,2.7f,.10f),suave,C("303A60",.028f),C("A1AFCB",.115f),.36f,1.08f,-19);
        Sistema(g,"Gas espiral azul",6200,()=>Braco(.65f,7.9f,.67f,.04f,.10f),suave,C("234B90",.028f),C("7BAEFF",.11f),.32f,.90f,-18);
        Sistema(g,"Gas azul claro",5200,()=>Braco(.8f,7.5f,.43f,-.13f,.085f),suave,C("5577BA",.028f),C("C4DDFF",.10f),.17f,.58f,-17);
        Sistema(g,"Nuvens de gas cinza",3000,()=>Braco(.8f,7f,.49f,.18f,.10f),suave,C("514A48",.040f),C("B2A39A",.12f),.25f,.74f,-16);
        g=disco.Find("02 - Poeira");
        Sistema(g,"Poeira escura",4500,()=>Braco(.9f,7.4f,.30f,.34f,.04f),poeira,C("201C24",.075f),C("51403A",.24f),.13f,.45f,-15);
        Sistema(g,"Poeira cobre",2100,()=>Braco(.45f,4.6f,.22f,.25f,.05f),poeira,C("594331",.070f),C("9B7954",.20f),.10f,.33f,-14);
        g=disco.Find("03 - Estrelas");
        Sistema(g,"Estrelas do disco",11000,()=>Disco(7.7f,3f,.10f),estrela,C("829ACB",.14f),C("D8E7FF",.48f),.012f,.047f,-13);
        Sistema(g,"Estrelas dos bracos",15000,()=>Braco(.7f,7.8f,.48f,-.05f,.09f),estrela,C("709EFF",.14f),C("E9F2FF",.60f),.012f,.048f,-12);
        Sistema(g,"Aglomerados azuis",2000,()=>Braco(1.4f,7.4f,.39f,-.17f,.10f),halo,C("497BCB",.12f),C("B5D6FF",.47f),.035f,.12f,-11);
        Sistema(g,"Estrelas jovens",160,()=>Braco(1.3f,7.6f,.42f,-.08f,.14f),halo,C("A6C8FF",.24f),C("FFF8FE",.76f),.07f,.19f,-10);
        g=disco.Find("04 - Nucleo");
        Sistema(g,"Bojo dourado",2500,()=>Bojo(1.25f,.22f),suave,C("D18D38",.020f),C("FFE1A0",.060f),.22f,.74f,-9);
        Sistema(g,"Espiral interna amarela",2200,()=>Braco(.25f,3f,.27f,-.12f,.07f),suave,C("DCA34C",.028f),C("FFF0BF",.075f),.13f,.40f,-8);
        Sistema(g,"Centro branco luminoso",1700,()=>Bojo(.46f,.13f),suave,C("FFF4CF",.055f),C("FFFDF9",.16f),.10f,.36f,-7);
        Sistema(g,"Estrelas do nucleo",2600,()=>Bojo(.95f,.17f),estrela,C("F5CD83",.22f),C("FFFFF5",.68f),.012f,.045f,-6);
    }
    void Update(){ if(disco!=null) disco.Rotate(0,0,velocidadeAngular*Mathf.Rad2Deg*Time.deltaTime,Space.Self); }
    Transform Grupo(Transform p,string n){var t=new GameObject(n).transform;t.SetParent(p,false);return t;}
    float U()=> (float)rng.NextDouble();
    float G()=>Mathf.Sqrt(-2f*Mathf.Log(Mathf.Max(.000001f,U())))*Mathf.Cos(2f*Mathf.PI*U());
    Color C(string h,float a){ColorUtility.TryParseHtmlString("#"+h,out Color c);c.a=a;return c;}
    Vector3 Fundo(float x,float y,float z)=>new Vector3((U()*2-1)*x,(U()*2-1)*y,z+U());
    Vector3 Disco(float max,float escala,float altura){float r;do{r=-escala*Mathf.Log(Mathf.Max(.00001f,U()*U()));}while(r>max);float a=U()*Mathf.PI*2;return new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),G()*altura);}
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
