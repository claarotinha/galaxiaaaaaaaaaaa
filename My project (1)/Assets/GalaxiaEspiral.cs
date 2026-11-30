using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(ParticleSystem))]
public class GalaxiaEspiral : MonoBehaviour
{
    [Range(0f, 0.2f)] public float velocidadeAngular = .027f;
    [Range(0f, 85f)] public float inclinacao = 55f;
    [Range(0f, 360f)] public float angulo = 26f;
    [Range(.1f, 1f)] public float densidade = 1f;
    System.Random rng = new System.Random(881126);
    readonly List<Material> materiais = new List<Material>();
    readonly List<Texture2D> texturas = new List<Texture2D>();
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
            camera.orthographicSize = 6.1f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.010f,.008f,.026f,1);
            camera.allowHDR = false;
            var data = camera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            if (data != null) data.renderPostProcessing = false;
        }
        suave = MaterialParticula("Gas", 128, 0, false);
        estrela = MaterialParticula("Estrela", 64, 1, false);
        halo = MaterialParticula("Halo", 128, 2, false);
        poeira = MaterialParticula("Poeira", 128, 0, true);
        var fundo = Grupo(transform, "Espaco");
        Sistema(fundo,"Estrelas distantes",1500,()=>Fundo(13,8,13),estrela,C("6E8ECF",.24f),C("E8F4FF",.82f),.013f,.060f,-30);
        Sistema(fundo,"Estrelas quentes",110,()=>Fundo(13,8,12),estrela,C("C97B61",.46f),C("FFDDB6",.78f),.025f,.08f,-29);
        Sistema(fundo,"Estrelas brilhantes",23,()=>Fundo(11,7,11),halo,C("8CB7FF",.34f),C("FFF9FF",.82f),.12f,.38f,-28);
        var eixo = Grupo(transform,"Inclinacao");
        eixo.localRotation = Quaternion.AngleAxis(angulo,Vector3.forward)*Quaternion.AngleAxis(inclinacao,Vector3.right);
        disco = Grupo(eixo,"Disco em orbita");
        var g = Grupo(disco,"01 - Disco e gas");
        Sistema(g,"Halo difuso turquesa",2500,()=>Disco(8.1f,3.2f,.14f),suave,C("173A52",.026f),C("49A7C7",.11f),.70f,1.72f,-20);
        Sistema(g,"Disco continuo de gas",6200,()=>Disco(7.8f,2.7f,.10f),suave,C("2E385E",.028f),C("8C83C9",.115f),.36f,1.08f,-19);
        Sistema(g,"Gas espiral ciano",6200,()=>Braco(.65f,7.9f,.67f,.04f,.10f),suave,C("1E5A73",.028f),C("5CC5D4",.11f),.32f,.90f,-18);
        Sistema(g,"Gas turquesa claro",5200,()=>Braco(.8f,7.5f,.43f,-.13f,.085f),suave,C("4A65A7",.028f),C("A6F0F2",.10f),.17f,.58f,-17);
        Sistema(g,"Nuvens magenta",3000,()=>Braco(.8f,7f,.49f,.18f,.10f),suave,C("663B62",.040f),C("CC8FC0",.12f),.25f,.74f,-16);
        g=Grupo(disco,"02 - Poeira");
        Sistema(g,"Poeira escura",4500,()=>Braco(.9f,7.4f,.30f,.34f,.04f),poeira,C("181221",.075f),C("47303D",.24f),.13f,.45f,-15);
        Sistema(g,"Poeira cobre",2100,()=>Braco(.45f,4.6f,.22f,.25f,.05f),poeira,C("3A2228",.070f),C("855644",.20f),.10f,.33f,-14);
        g=Grupo(disco,"03 - Estrelas");
        Sistema(g,"Estrelas do disco",11000,()=>Disco(7.7f,3f,.10f),estrela,C("7B84C1",.14f),C("D8E7FF",.48f),.012f,.047f,-13);
        Sistema(g,"Estrelas dos bracos",15000,()=>Braco(.7f,7.8f,.48f,-.05f,.09f),estrela,C("63B5D0",.14f),C("E6FBFF",.60f),.012f,.048f,-12);
        Sistema(g,"Aglomerados turquesa",2000,()=>Braco(1.4f,7.4f,.39f,-.17f,.10f),halo,C("4C86B8",.12f),C("A8FFF8",.47f),.035f,.12f,-11);
        Sistema(g,"Estrelas jovens",160,()=>Braco(1.3f,7.6f,.42f,-.08f,.14f),halo,C("8FD0E7",.24f),C("FFF8FE",.76f),.07f,.19f,-10);
        g=Grupo(disco,"04 - Nucleo");
        Sistema(g,"Bojo cobre rosado",2500,()=>Bojo(1.25f,.22f),suave,C("C47B67",.020f),C("FFD2C2",.060f),.22f,.74f,-9);
        Sistema(g,"Espiral interna salmao",2200,()=>Braco(.25f,3f,.27f,-.12f,.07f),suave,C("D08B78",.028f),C("FFE2D6",.075f),.13f,.40f,-8);
        Sistema(g,"Centro branco rosado",1700,()=>Bojo(.53f,.13f),suave,C("FFE6D8",.024f),C("FFFDF9",.080f),.10f,.36f,-7);
        Sistema(g,"Estrelas do nucleo",2600,()=>Bojo(.95f,.17f),estrela,C("E5B196",.22f),C("FFF8F1",.68f),.012f,.045f,-6);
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
        float r=Mathf.Lerp(min,max,Mathf.Pow(U(),.90f));int arm=U()<.5f?0:1;float ramo=U()<.29f?1.30f:0;
        float a=4.85f*Mathf.Log((r+.65f)/1.15f)+arm*Mathf.PI+ramo+deslocamento;
        a+=G()*largura/Mathf.Max(.6f,r)+.085f*Mathf.Sin(r*2.2f+arm);
        r=Mathf.Max(.03f,r+G()*largura*.55f);return new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),G()*altura);
    }
    Material MaterialParticula(string nome,int n,int tipo,bool alpha){
        var t=new Texture2D(n,n,TextureFormat.RGBA32,false);t.name=nome;t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
        var pixels=new Color32[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float u=(x+.5f)/n*2-1,v=(y+.5f)/n*2-1,r2=u*u+v*v;
            float a=tipo==0?Mathf.Exp(-4.8f*r2)*Mathf.Clamp01((1-r2)*3):tipo==1?Mathf.Exp(-13*r2)*Mathf.Clamp01((1-r2)*4):(.72f*Mathf.Exp(-45*r2)+.28f*Mathf.Exp(-5.2f*r2))*Mathf.Clamp01((1-r2)*3);
            pixels[y*n+x]=new Color32(255,255,255,(byte)Mathf.RoundToInt(Mathf.Clamp01(a)*255));
        }
        t.SetPixels32(pixels);t.Apply();texturas.Add(t);
        var m=new Material(Shader.Find("Galaxia/Particula")){name=nome};m.SetTexture("_MainTex",t);
        m.SetInt("_DstBlend",(int)(alpha?BlendMode.OneMinusSrcAlpha:BlendMode.One));materiais.Add(m);return m;
    }
    void Sistema(Transform pai,string nome,int quantidade,Func<Vector3> ponto,Material mat,Color a,Color b,float min,float max,int ordem){
        quantidade=Mathf.Max(1,Mathf.RoundToInt(quantidade*densidade));
        var go=new GameObject(nome);go.transform.SetParent(pai,false);
        var ps=go.AddComponent<ParticleSystem>();ps.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.duration=Vida;main.loop=false;main.playOnAwake=false;main.startLifetime=Vida;main.startSpeed=0;main.gravityModifier=0;main.simulationSpace=ParticleSystemSimulationSpace.Local;main.maxParticles=quantidade+16;main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
        var em=ps.emission;em.enabled=false;var shape=ps.shape;shape.enabled=false;
        var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.renderMode=ParticleSystemRenderMode.Billboard;renderer.alignment=ParticleSystemRenderSpace.View;renderer.sharedMaterial=mat;renderer.sortingOrder=ordem;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;renderer.minParticleSize=0;renderer.maxParticleSize=1;
        var p=new ParticleSystem.Particle[quantidade];
        for(int i=0;i<quantidade;i++){p[i].position=ponto();p[i].startColor=Color.Lerp(a,b,U());p[i].startSize=Mathf.Lerp(min,max,U());p[i].startLifetime=Vida;p[i].remainingLifetime=Vida;p[i].randomSeed=(uint)(i+1);}
        ps.Play(false);ps.SetParticles(p,p.Length);
    }
    void OnDestroy(){foreach(var m in materiais)if(m!=null)Destroy(m);foreach(var t in texturas)if(t!=null)Destroy(t);}
}
