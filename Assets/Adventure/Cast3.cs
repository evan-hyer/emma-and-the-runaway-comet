using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Facial coordinates use positive depth toward the viewer. The game looks along +Z.
public sealed class Cast3 {
    public readonly Transform root;
    readonly Transform body,head;
    readonly Transform[] arms=new Transform[2], legs=new Transform[2], knees=new Transform[2], feet=new Transform[2], eyes=new Transform[2], forearms=new Transform[2];
    readonly Dictionary<string,Material> dyes=new Dictionary<string,Material>();
    readonly bool elijah,pierre,evelyn,nora,hunter,officer,rosie,giada,teacher,emma,eleanor,mosley,kingston;
    readonly string skin,hair,shirt,pants,sleeve,shoe,iris;
    readonly float offset,wide;
    float gait,weight,speech;
    Mesh mouth;
    Vector3[] smile,lips;
    void Speak(float t,bool speaking){
        if(!speaking && speech<=0)return;
        speech=MoveTowards(speech,speaking?1:0,Time.deltaTime*6);
        float opening=speech*(.55f+.45f*Sin(t*14))*SmoothStep(0,1,Clamp01(1.1f+Sin(t*4.3f)));
        for(int i=0;i<smile.Length;i++){
            float x=i%49/24f-1,v=(i/49)/12f;
            float down=.015f*opening*(1-v)*(1-x*x);
            lips[i]=smile[i]+P(0,-down,down*.72f);
        }
        mouth.vertices=lips;
    }
    static Vector3 P(float x,float y,float d)=>new Vector3(x,y,-d);
    static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
    static Transform Node(Transform parent,string name,Vector3 pos){
        var tr=new GameObject(name).transform;tr.SetParent(parent,false);tr.localPosition=pos;return tr;
    }
    Material Paint(string hex,float gloss=.18f){
        if(!dyes.TryGetValue(hex,out var mat)){
            mat=new Material(Resources.Load<Material>("CometLit"));mat.name=hex;
            mat.SetColor("_BaseColor",C(hex));mat.SetFloat("_Smoothness",gloss);
            mat.SetFloat("_Cull",0);mat.doubleSidedGI=true;dyes[hex]=mat;
        }return mat;
    }
    Material Pattern(int w,int h,Func<float,float,Color> color,float gloss=.18f){
        var tex=new Texture2D(w,h,TextureFormat.RGBA32,true);
        var pixels=new Color32[w*h];
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)pixels[i+j*w]=color((i+.5f)/w,(j+.5f)/h);
        tex.SetPixels32(pixels);tex.wrapMode=TextureWrapMode.Clamp;tex.Apply(true,true);
        var m=new Material(Paint("FFFFFF"));m.SetTexture("_BaseMap",tex);m.SetFloat("_Smoothness",gloss);return m;
    }
    Transform Surface(Transform parent,string name,Material m,int n,int rows,Func<float,float,Vector3> point,bool reverse=false,bool loop=false){
        var tr=Node(parent,name,Vector3.zero);var mesh=new Mesh{name=name};
        int cols=n+1;var verts=new Vector3[cols*(rows+1)];var uv=new Vector2[verts.Length];var tri=new int[n*rows*6];int at=0;
        for(int j=0;j<=rows;j++)for(int i=0;i<=n;i++){
            int a=j*cols+i;float u=i/(float)n,v=j/(float)rows;
            verts[a]=point(u,v);uv[a]=new Vector2(u,v);
            if(i==n||j==rows)continue;
            int b=a+cols,c=a+1;if(reverse){b=a+1;c=a+cols;}
            tri[at++]=a;tri[at++]=b;tri[at++]=c;tri[at++]=c;tri[at++]=b;tri[at++]=a+cols+1;
        }
        mesh.vertices=verts;mesh.uv=uv;mesh.triangles=tri;mesh.RecalculateNormals();
        if(loop){var normals=mesh.normals;for(int j=0;j<=rows;j++){int a=j*cols;normals[a]=normals[a+n]=(normals[a]+normals[a+n]).normalized;}mesh.normals=normals;}
        mesh.RecalculateTangents();tr.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=tr.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=m;return tr;
    }
    // Cubic profiles preserve the silhouette through jaw, shoulders, waist and cuffs.
    static Vector3 Sample(Vector3[] a,float t){
        float k=Clamp01(t)*(a.Length-1);int i=Min((int)k,a.Length-2);float f=k-i;
        var p=a[Max(0,i-1)];var q=a[i];var r=a[i+1];var s=a[Min(i+2,a.Length-1)];
        return q+.5f*f*(r-p+f*(2*p-5*q+4*r-s+f*(-p+3*q-3*r+s)));
    }
    static Vector3 R(float y,float w,float d)=>new Vector3(w,y,d);
    Transform Loft(Transform parent,string name,Material m,params Vector3[] rings){
        return Surface(parent,name,m,32,4*(rings.Length-1),(u,v)=>{
            var r=Sample(rings,v);float a=(u-.5f)*2*PI;
            return P(r.x*Sin(a),r.y,r.z*Cos(a));},false,true);
    }
    Transform Oval(Transform parent,string color,Vector3 pos,float w,float h,float depth,float roll=0){
        var tr=Surface(parent,"Detail",Paint(color),18,12,(u,v)=>{
            float a=u*2*PI,b=(v-.5f)*3.14f;return P(w*Cos(b)*Sin(a),h*Sin(b),depth*Cos(b)*Cos(a));},false,true);
        tr.localPosition=pos;tr.localRotation=Quaternion.Euler(0,0,roll);return tr;
    }
    Transform Line(Transform parent,string color,float radius,params Vector3[] path){
        return Surface(parent,"Piping",Paint(color),8,Max(6,path.Length*3),(u,v)=>{
            var tangent=(Sample(path,v+.002f)-Sample(path,v-.002f)).normalized;
            var side=Vector3.Cross(tangent,Abs(tangent.z)>.96f?Vector3.up:Vector3.forward).normalized;
            var other=Vector3.Cross(tangent,side);float a=u*2*PI;
            return Sample(path,v)+radius*(Cos(a)*side+Sin(a)*other);},true,true);
    }
    public Cast3(string id){
        root=Node(null,id,Vector3.zero);elijah=id=="elijah";pierre=id=="pierre";evelyn=id=="evelyn";nora=id=="nora";hunter=id=="hunter";officer=id=="gossett";rosie=id=="rosie";giada=id=="giada";teacher=id=="peters"||hunter||officer;emma=id=="emma";eleanor=id=="eleanor";kingston=id=="kingston";mosley=id=="mosley"||kingston||pierre||elijah;
        offset=elijah?2.45f:pierre?5.9f:evelyn?1.2f:nora?3.9f:hunter?5.3f:officer?2.7f:rosie?.7f:giada?4:emma?0:eleanor?1.55f:mosley?3.1f:4.6f;
        wide=elijah?1.04f:evelyn?.98f:officer?1.12f:giada?.95f:kingston?1.047f:mosley?.96f:eleanor?1.025f:teacher?.93f:1;
        skin=kingston?"E9B68D":emma?"EAB18A":eleanor?"F6C9B0":mosley?"F1BEA0":"E8AD8C";
        hair=kingston?"A34D26":emma?"5C3223":eleanor?"321F2C":mosley?"40281F":"743E2C";
        iris=kingston?"547394":emma?"724027":eleanor?"552F25":mosley?"427265":"427B78";
        shirt=kingston?"B43735":emma?"FFF7EA":eleanor?"8A70B0":mosley?"328E83":"3E6493";
        sleeve=kingston?"FCE3BD":emma?shirt:eleanor?"F3AA90":shirt;
        pants=kingston?"293451":emma?"365F88":eleanor?"655686":mosley?"344567":"313548";
        shoe=kingston?"B82F31":emma?"B94F45":eleanor?"A8375A":mosley?"3A7493":"693C30";
        root.localScale=Vector3.one*(rosie?.951f:giada?1.038f:officer?1.31f:hunter?1.19f:kingston?1.066f:teacher?1.24f:mosley?1.015f:eleanor?.977f:1);
        body=Node(root,"Spine",P(0,.56f,0));head=Node(body,"Head",P(0,teacher?.748f:.704f,0));
        head.localScale=Vector3.one*(teacher?.90f:1);
        if(rosie){skin="F8CEB7";hair="C48840";iris="48789B";shirt=sleeve="D8446A";pants="333F69";shoe="DC4963";}
        if(giada){skin="F1BFA4";hair="40221F";iris="70512C";shirt=sleeve="F0A625";pants="285A68";shoe="367F82";}
        if(hunter){hair="483238";shirt=sleeve="397A68";pants="463554";iris="604235";}
        if(officer){hair="382923";shirt=sleeve="223753";pants="17273F";shoe="242735";}
        if(elijah){skin="B57B55";hair="30201F";shirt=sleeve="2867C1";pants="233859";iris="502C1D";shoe="DE662B";}
        if(pierre){skin="EDBB93";hair="763B23";shirt=sleeve="AC4324";pants="3E3538";iris="47756D";shoe="65433F";}
        if(evelyn){skin="F1BE98";hair="211D2B";shirt=sleeve="8B50AB";pants="40375C";iris="382226";shoe="BD62AD";}
        if(nora){skin="FBD3BB";hair="BC6330";shirt=sleeve="DD4963";pants="3D6087";iris="4B829A";shoe="AD3050";}
        Face();Hair();Outfit();
        if(elijah)for(int j=-4;j<=4;j++)Oval(head,hair,P(j*.045f,.232f-.005f*j*j,.12f-.003f*j*j),.077f,.087f,.095f);
        if(pierre){Oval(head,"C25528",P(0,.225f,-.02f),.265f,.141f,.257f);Oval(head,"87331C",P(0,.17f,-.016f),.267f,.051f,.26f);}
        if(evelyn)for(int j=0;j<2;j++)Line(head,"FFBF39",.008f,P(.125f,.097f+j*.027f,.177f),P(.199f,.12f+j*.027f,.127f));
        if(nora)foreach(int d in new[]{-1,1}){
            Oval(head,hair,P(d*.24f,-.108f,-.062f),.083f,.186f,.097f,12*d);
            Oval(head,"FFCA52",P(d*.226f,.018f,-.037f),.082f,.028f,.097f);
        }
        if(rosie){
            Oval(head,hair,P(0,.21f,-.23f),.137f,.135f,.124f);
            Lock(head,hair,.112f,P(0,.24f,-.21f),P(.15f,.16f,-.31f),P(.22f,-.14f,-.29f),P(.17f,-.27f,-.26f));
            foreach(int d in new[]{-1,1})Oval(head,"E83F69",P(d*.068f,.296f,-.105f),.088f,.053f,.055f,d*24);
        }
        if(giada)for(int j=0;j<6;j++)Oval(head,"FFD869",P(.16f+.027f*Cos(j*PI/3),.13f+.027f*Sin(j*PI/3),.177f),.017f,.018f,.015f);
        if(hunter){
            Oval(head,hair,P(0,.225f,-.165f),.157f,.155f,.156f);
            for(int j=-4;j<=4;j++)Oval(body,"FFEAB9",P(.029f*j,.322f+.006f*j*j,.145f-.003f*j*j),.016f,.016f,.016f);
        }
        if(officer){
            foreach(int d in new[]{-1,1})Oval(head,"49322A",P(d*.037f,-.093f,.178f),.052f,.017f,.012f,-d*11);
            Oval(head,"192B47",P(0,.238f,-.025f),.274f,.117f,.271f);
            Oval(head,"14253B",P(0,.175f,.18f),.25f,.022f,.193f);
            Oval(head,"F5BA41",P(0,.24f,.245f),.038f,.046f,.009f);
            Oval(body,"FDC652",P(.105f,.336f,.124f),.037f,.045f,.012f);
            Oval(body,"FFE698",P(.105f,.342f,.136f),.02f,.021f,.005f);
            Line(body,"FFDD82",.009f,P(-.144f,.315f,.111f),P(-.078f,.315f,.14f));
        }
        if(kingston){
            Oval(head,"20375A",P(0,.225f,-.025f),.256f,.131f,.254f);
            Oval(head,"C13F36",P(0,.176f,.195f),.245f,.022f,.184f,-3);
            Oval(head,"F7BB44",P(0,.354f,-.02f),.025f,.014f,.025f);
            Oval(head,"FFCF68",P(0,.257f,.217f),.044f,.044f,.009f);
            Line(head,"9B2732",.006f,P(-.014f,.234f,.229f),P(-.014f,.277f,.229f));
            Line(head,"9B2732",.006f,P(.017f,.277f,.229f),P(-.012f,.255f,.229f),P(.017f,.232f,.229f));
        }for(int i=0;i<2;i++)Limbs(i);
    }
    static float Bell(float x,float y,float w,float h)=>Exp(-x*x/(w*w)-y*y/(h*h));
    float Width(float y){
        float t=(y-.018f)/.247f;
        return .213f*wide*Pow(Max(.00001f,1-t*t),.456f)*(.84f+.16f*SmoothStep(0,1,InverseLerp(-.22f,-.068f,y)));
    }
    float Relief(float x,float y){
        float ax=Abs(x);
        return .016f*Bell(ax-.105f,y+.064f,.07f,.054f)
            -.011f*Bell(ax-.082f,y-.008f,.055f,.033f)
            +.012f*Bell(ax-.074f,y-.058f,.086f,.033f)
            +.022f*Bell(x,y+.008f,.024f,.078f)
            +.031f*Bell(x,y+.052f,.033f,.025f)
            +.01f*Bell(ax-.025f,y+.061f,.013f,.013f)
            +.013f*Bell(x,y+.116f,.074f,.032f)
            +.017f*Bell(x,y+.181f,.061f,.033f);
    }
    float Depth(float y,float ca)=>-.019f+.213f*Sqrt(Max(.0001f,1-Pow((y-.018f)/.247f,2)))*ca;
    float Z(float x,float y)=>Depth(y,Sqrt(Max(0,1-Pow(x/Width(y),2))))+Relief(x,y);
    Vector3 F(float x,float y,float dz=.001f)=>P(x,y,Z(x,y)+dz);
    void Face(){
        Color baseTone=C(skin),rose=C(eleanor?"EF867F":"EB7869"),shadow=C(eleanor?"AE615C":"965044");
        var mat=Pattern(384,256,(u,v)=>{
            float y=-.22899f+.49398f*v,a=(u-.5f)*2*PI,x=Abs(Width(y)*Sin(a));
            if(Cos(a)<0)return baseTone;
            float blush=.45f*Bell(x-.12f,y+.066f,.052f,.033f)+.31f*Bell(x,y+.057f,.032f,.018f);
            float tone=.36f*Bell(x-.088f,y-.017f,.062f,.035f)+.52f*Bell(x-.019f,y+.066f,.009f,.004f)+.27f*Bell(x,y+.147f,.048f,.01f);
            return Color.Lerp(Color.Lerp(baseTone,rose,blush),shadow,tone);
        },.23f);
        Surface(head,"Cheeks, nose and jaw",mat,128,90,(u,v)=>{
            float a=(u-.5f)*2*PI,y=-.22899f+.49398f*v,x=Width(y)*Sin(a);
            return P(x,y,Depth(y,Cos(a))+(Cos(a)>0?Relief(x,y):0));},false,true);
        var eyeMat=Pattern(192,112,(u,v)=>{
            float a=u*2-1,b=(v-.5f)*2;
            float dx=a*.056f,dy=b*.031f*Pow(Max(.001f,1-a*a),.75f)-.001f;
            float r=Sqrt(dx*dx+dy*dy)/.029f;
            Color c=Color.Lerp(C("FFF7E9"),C("C99985"),.45f*Pow(Abs(a),4)+.38f*Pow(Max(b,0),3));
            if(r<1)c=Color.Lerp(C(iris),C("231626"),Clamp01(.2f+dy*13+SmoothStep(0,1,InverseLerp(.8f,1,r))));
            if(r<.57f)c=C("150F1E");
            if(Bell(dx+.009f,dy-.01f,.0068f,.0068f)>.42f||Bell(dx-.008f,dy-.004f,.003f,.003f)>.46f)c=Color.white;
            return c;
        },.4f);
        for(int i=0;i<2;i++){
            int side=i*2-1;float cx=side*(teacher?.082f:.084f)*wide;
            Oval(head,skin,P(.205f*side,-.038f,-.012f),.036f,.057f,.028f);
            Oval(head,eleanor?"DC907D":"CE8069",P(.22f*side,-.035f,.011f),.015f,.03f,.006f);
            if(!mosley&&!officer)Oval(head,"FFC668",P(.221f*side,-.078f,.017f),.009f,.01f,.008f);
            var eye=eyes[i]=Node(head,"Eyelids",P(0,.004f,0));
            Vector3 EyePoint(float u,float v){
                float k=u*2-1,x=cx+k*.056f,curve=Pow(Max(.001f,1-k*k),.75f);
                float y=(v*2-1)*.031f*curve+.004f*side*k;
                return F(x,y+.004f,.0035f+.009f*curve*Sin(PI*v))-P(0,.004f,0);
            }
            Surface(eye,"Iris and sclera",eyeMat,36,14,EyePoint);
            var lid=new Vector3[13];for(int j=0;j<13;j++)lid[j]=EyePoint(j/12f,1)+P(0,0,.001f);
            Line(eye,"351D23",.0037f,lid);
            if(!mosley&&!officer)Line(eye,"351D23",.0021f,lid[side>0?11:1],F(cx+side*.065f,.016f,.002f)-P(0,.004f,0));
            Surface(head,"Brow",Paint(hair),24,3,(u,v)=>{
                float h=side>0?u:1-u,x=cx+(.111f*h-.054f)*side;
                float y=.058f+.017f*Sin(h*2.86f)-.008f*h+(kingston?.027f*(h-.5f):0);
                return F(x,y+(v-.5f)*.016f*(.22f+.78f*Pow(Sin(PI*Pow(h,.69f))+.0001f,.55f)),.0024f);});
            if(teacher&&!officer&&!hunter){
                var rim=new Vector3[33];for(int j=0;j<33;j++){float a=j*PI/16;rim[j]=P(cx+Cos(a)*.072f,.002f+Sin(a)*.052f,.214f-side*Cos(a)*.019f);}
                Line(head,"553244",.005f,rim);
                Line(head,"553244",.0045f,P(side*.155f,.013f,.195f),P(side*.2f,.019f,.1f),P(side*.222f,.012f,0));
            }
        }
        if(teacher&&!officer&&!hunter)Line(head,"553244",.005f,P(-.017f,.012f,.233f),P(0,.019f,.235f),P(.017f,.012f,.233f));
        var smileTr=Surface(head,"Smile",Pattern(128,64,(u,v)=>{
            float k=Abs(2*u-1);
            if(v>.84f||v<.18f)return C(eleanor?"BA5659":"BB5654");
            if(v>.44f&&k<.91f)return C("FFF4DE");
            return C(v<.28f?"BD5F63":"672C37");
        }),48,12,(u,v)=>{
            float k=u*2-1,x=k*(emma?.082f:.073f);
            float y=-.114f+.024f*k*k+(.014f+(emma?.024f:.017f))*(v-.55f)*(1-k*k);
            return F(x,y,.0015f+.005f*(1-k*k)*Sin(PI*v));});
        mouth=smileTr.GetComponent<MeshFilter>().sharedMesh;mouth.MarkDynamic();smile=mouth.vertices;lips=new Vector3[smile.Length];
    }
    void Lock(Transform parent,string color,float radius,params Vector3[] spline){
        Surface(parent,"Tapered lock",Paint(color),10,28,(u,v)=>{
            var tangent=(Sample(spline,v+.002f)-Sample(spline,v-.002f)).normalized;
            var side=Vector3.Cross(tangent,Vector3.forward).normalized;
            var axis=Vector3.Cross(tangent,side);float a=u*2*PI;
            return Sample(spline,v)+radius*Pow(Max(.0001f,Sin(v*PI)),.58f)*(Cos(a)*side+Sin(a)*axis*.82f);
        },true,true);
    }
    void Hair(){
        Color tint=C(hair);float part=teacher?-.38f:mosley?.5f:-.055f;
        var silk=Pattern(512,192,(u,v)=>{
            float a=2*PI*(u-.5f),strand=a+.055f*Sin(6*v+3*a);
            float value=.92f+.11f*Sin(28*strand)+.057f*Sin(83*strand)+.038f*Sin(177*strand)+.24f*Exp(-Pow((v-.69f+.044f*Cos(5*a))*7,2));
            var col=tint*value;col.a=1;return col;
        },.285f);
        Surface(head,"Swept hair",silk,152,46,(u,v)=>{
            float a=(u-.5f)*2*PI,ax=Abs(a),t=1-v;
            float border=SmoothStep(0,1,InverseLerp(.77f,1.32f,ax));
            float length=officer?.055f:rosie?.095f:hunter?.17f:mosley?.061f:eleanor?.09f:teacher?.305f:.335f;
            float fringe=mosley?.015f*Sin(5*a+.9f)+.014f*Cos(9*a):.016f*Cos(4*a);
            float end=Lerp((mosley?.177f:.15f)+fringe-.063f*Pow(Min(1,Abs(a-part)),.68f),-length+.019f*Sin(6*a)+.011f*Cos(11*a),border);
            float y=Lerp(.31f,end,t*t);
            float swing=.08f*Sin(PI*t)*Sin(a*2)+.075f*Sin(6*t+3*a)*t;
            if(mosley)swing+=.4f*t*(1-border);
            float angle=a+swing;
            float r=Sqrt(Max(.00001f,1-Pow(Max(0,(y-.019f)/.291f),2)));
            float taper=SmoothStep(0,1,InverseLerp(-.10f,-.35f,y));
            float w=.247f*wide+.009f*Sin(13*a+t*2)+.004f*Sin(31*a+3*t)+.026f*taper;
            float d=.25f+.006f*Cos(a*11+t*2);
            if(eleanor||mosley){w-=.035f*taper;d-=.028f*taper;}
            float front=d*r*Cos(angle)-.028f; if(emma||teacher)front+=.038f*taper*Sin(4*a);
            if(border<1)front+=.023f*(1-border)*r;
            return P(r*w*Sin(angle),y,front);
        },true,true);
        for(int side=-1;side<=1;side+=2){
            if(emma||giada||rosie||evelyn||nora||(teacher&&!officer)){
                for(int j=0;j<5;j++){
                    float q=j*.013f;
                    Lock(head,j%2==0?hair:evelyn?"362E44":nora?"DE874D":giada?"61382B":rosie?"E3AB59":hunter?"664445":teacher?"905438":"72442D",.013f+j*.001f,
                        P(part*.14f+side*q,.278f-q*.8f,.102f+q),
                        P(side*(.118f+q),.223f-q,.166f),
                        P(side*(.195f+q*.45f),.119f-q,.144f-q*.7f),
                        P(side*(.203f+q*.59f),-.025f,.134f-q*.9f),
                        P(side*(.211f+q*.44f),-.184f,.106f-q*1.3f),
                        P(side*(.26f+q*.28f),(rosie||hunter?-.16f:-.29f)+.019f*j,.067f-q));
                }
            }else if(officer){continue;}else if(eleanor){
                var puff=P(side*.225f,.203f,-.075f);
                Oval(head,hair,puff,.128f,.128f,.131f);
                for(int j=0;j<26;j++){
                    float a=2.4f*j,b=1-2*(j+.5f)/26,r=Sqrt(1-b*b);
                    Oval(head,j%4==0?"452839":hair,puff+P(.107f*r*Cos(a),.102f*b,.102f*r*Sin(a)),.055f,.056f,.057f);
                }
                Oval(head,"EA866E",P(side*.2f,.19f,.062f),.047f,.023f,.026f,side*30);
            }else{
                for(int j=0;j<(kingston?3:4);j++)Oval(head,j%2==0?(kingston?"C87334":"523326"):hair,P(side*(.04f+.049f*j),.204f-.016f*j,.146f-.014f*j),.065f,.084f,.061f,-32);
            }
        }
    }
    void Outfit(){
        float rise=teacher?.065f:0;
        Loft(body,"Neck",Paint(skin),R(.353f,.101f,.078f),R(.433f+rise,.078f,.073f),R(.579f+rise,.069f,.067f));
        var denim=Paint(pants);
        Loft(body,"Seat",denim,R(-.038f,.075f,.056f),R(-.022f,.165f,.104f),R(.052f,.18f,.121f),R(.11f,.139f,.102f));
        Material cloth=Paint(shirt);
        if(emma)cloth=Pattern(384,192,(u,v)=>{
            float tx=u*14+Floor(v*5)*.5f+.14f*Sin(42*v),ty=v*5+.13f*Sin(32*u);
            float x=tx-Floor(tx)-.5f,y=ty-Floor(ty)-.5f;
            float a=Atan2(y,x),r=Sqrt(x*x+y*y);var c=C("FFF8E9");
            if(r<.152f+.043f*Cos(5*a))return r<.06f?C("E0A856"):C("E98789");
            if(Bell(Abs(x)-.148f,y+.196f,.121f,.067f)>.38f)return C("7EAC91");
            return c;
        });
        Loft(body,"Clothing",cloth,R(-.027f,.134f,.106f),R(-.018f,.195f,.139f),R(.016f,.198f,.143f),R(.12f,.174f,.127f),
            R(.234f,.168f,.125f),R(.335f+rise,.19f,.135f),R(.401f+rise,.175f,.111f),R(.444f+rise,.094f,.079f),R(.443f+rise,.059f,.056f));
        if(emma){
            var bag=Loft(body,"Backpack",Paint("20898B"),R(.023f,.12f,.048f),R(.042f,.189f,.083f),R(.296f,.192f,.092f),R(.394f,.153f,.07f),R(.414f,.05f,.016f));
            bag.localPosition=P(0,0,-.178f);
            Oval(body,"4CB2A2",P(0,.154f,-.25f),.148f,.104f,.041f);
            Line(body,"FFD072",.006f,P(-.128f,.18f,-.269f),P(0,.193f,-.292f),P(.128f,.18f,-.269f));
            Line(body,"CB8D32",.004f,P(-.078f,.43f,.05f),P(-.046f,.383f,.124f),P(0,.363f,.137f),P(.046f,.383f,.124f),P(.078f,.43f,.05f));
            Oval(body,"D05276",P(0,.354f,.141f),.014f,.018f,.008f);
        }
        for(int side=-1;side<=1;side+=2){
            if(emma||eleanor){
                Line(body,emma?"1C7377":"EDAE98",.019f,P(.13f*side,.143f,-.17f),P(.146f*side,.396f,-.092f),P(.128f*side,.425f,.026f),P(.125f*side,.316f,.11f),P(.143f*side,.143f,.083f),P(.175f*side,.122f,0),P(.17f*side,.14f,-.102f));
                if(eleanor)Oval(body,"FFCA72",P(side*.125f,.315f,.127f),.015f,.015f,.008f);
            }else{
                Line(body,kingston?"FFCB6C":teacher?"678CB5":"99D2B4",.018f,P(side*.088f,.422f+rise,.068f),P(side*.089f,.372f+rise,.119f),P(side*.041f,.294f,.14f),P(side*.008f,.204f,.131f));
                Line(body,kingston?"782031":teacher?"304E79":"1D625F",.009f,P(side*.14f,.157f,.082f),P(side*.071f,.112f,.123f));
            }
        }
        if(!emma){
            for(int j=0;j<3;j++)Oval(body,"EFAE55",P(0,.077f+.059f*j,.132f),.009f,.009f,.007f);
            if(teacher||mosley)Surface(body,"Collar",Paint(teacher?"FFF0D3":"F5A353"),16,12,(u,v)=>{
                float x=(2*u-1)*(.006f+.074f*v);return P(x,.21f+v*(.218f+rise),.149f-.034f*Pow(v,8)-x*x*1.25f);});
            else Oval(body,"AA8BC2",P(0,.23f,.125f),.085f,.056f,.013f);
        }
    }
    void Limbs(int i){
        int side=i*2-1;
        var arm=arms[i]=Node(body,"Shoulder",P(side*.183f,teacher?.438f:.371f,0));
        var wrist=forearms[i]=Node(arm,"Elbow",P(0,-.20f,0));
        Loft(arm,"Upper arm",Paint(emma?skin:sleeve),R(-.234f,.014f,.019f),R(-.205f,.05f,.051f),R(-.111f,.058f,.061f),R(-.045f,.061f,.065f),R(.013f,.029f,.03f));
        Loft(arm,"Sleeve",Paint(sleeve),R(-.125f,.052f,.055f),R(-.112f,.066f,.069f),R(-.068f,emma?.092f:.078f,.086f),R(.014f,.073f,.071f),R(.045f,.038f,.043f),R(.053f,.006f,.006f));
        Loft(wrist,"Forearm",Paint(emma?skin:sleeve),R(-.167f,.039f,.041f),R(-.144f,.044f,.045f),R(-.056f,.053f,.054f),R(.004f,.049f,.052f),R(.032f,.019f,.018f));
        if(!emma)Loft(wrist,"Cuff",Paint(shirt),R(-.168f,.044f,.048f),R(-.153f,.048f,.051f),R(-.129f,.047f,.051f));
        Oval(wrist,skin,P(0,-.19f,.002f),.043f,.064f,.048f);
        Oval(wrist,skin,P(-side*.022f,-.19f,.044f),.021f,.033f,.02f,side*-20);
        for(int j=0;j<4;j++)Oval(wrist,skin,P(0,-.227f,.028f-.018f*j),.029f,.039f-.005f*Abs(j-1),.0125f);
        var hip=legs[i]=Node(root,"Thigh",P(side*.091f,.555f,0));
        var knee=knees[i]=Node(hip,"Knee",P(0,-.227f,0));
        var foot=feet[i]=Node(knee,"Ankle",P(0,-.224f,0));
        Loft(hip,"Trouser leg",Paint(pants),R(-.28f,.035f,.045f),R(-.239f,.068f,.071f),R(-.18f,.073f,.078f),R(-.063f,.087f,.101f),R(.023f,.09f,.108f),R(.063f,.066f,.08f));
        Loft(knee,"Calf",Paint(pants),R(-.214f,.061f,.065f),R(-.175f,.059f,.064f),R(-.081f,.07f,.075f),R(0,.068f,.071f),R(.034f,.053f,.052f));
        Loft(knee,"Trouser hem",Paint(emma?"51789B":pants),R(-.207f,.062f,.068f),R(-.19f,.064f,.069f),R(-.17f,.061f,.066f));
        var sole=Loft(foot,"Sole",Paint(teacher?"4A2D2A":"FBE5C1"),R(-.104f,.071f,.116f),R(-.091f,.083f,.135f),R(-.066f,.084f,.136f),R(-.058f,.076f,.124f));sole.localPosition=P(0,0,.044f);
        Oval(foot,shoe,P(0,-.034f,.043f),.081f,.059f,.13f);
        Oval(foot,shoe,P(0,-.005f,0),.079f,.065f,.084f);
        if(!teacher){
            for(int j=0;j<3;j++){float y=.037f-j*.012f,z=.056f+j*.02f;Line(foot,"FFF3DF",.005f,P(-.039f,y-.007f,z),P(0,y,z),P(.039f,y-.007f,z));}
            Oval(foot,"FFF0D4",P(0,-.043f,.139f),.066f,.035f,.035f);
        }
    }
    public void Sit(float time,bool talking){
        Animate(time,false,false,0,talking);
        for(int i=0;i<2;i++){
            legs[i].localRotation=Quaternion.Euler(86,0,0);
            knees[i].localRotation=Quaternion.Euler(-82+4*Sin(time*2+offset+i),0,0);
            feet[i].localRotation=Quaternion.identity;
            if(!talking||i==0)forearms[i].localRotation=Quaternion.Euler(61,0,0);
        }
    }
    public void CarryTray(){
        for(int i=0;i<2;i++){
            arms[i].localRotation=Quaternion.Euler(24,0,(i*2-1)*17);
            forearms[i].localRotation=Quaternion.Euler(78,0,0);
        }
    }
    public void Animate(float time,bool moving,bool running,float look,bool speaking){
        float t=time+offset;Speak(t,speaking);
        weight=MoveTowards(weight,moving?1:0,Time.deltaTime*8);
        gait+=Time.deltaTime*(running?21.4f:16.4f)*weight;
        float wave=Asin(Sin(gait))*2/PI,power=running?1.22f:1;
        float breath=.004f*Sin(t*2.35f),sway=weight*wave;
        body.localPosition=P(.012f*sway,.56f+breath-.038f*Abs(sway),0);
        body.localRotation=Quaternion.Euler(-4*weight,7*sway,1.2f*Sin(t*1.45f)-2*sway);
        head.localRotation=Quaternion.Euler(1.8f*Sin(t*1.63f)+4*weight+(speaking?3.3f*Sin(5*t):0),look+4*Sin(t*1.09f)-6*sway,2.25f*Sin(t*1.18f));
        float blink=Clamp01(Abs(Repeat(t,3.9f)-.12f)*11);
        for(int i=0;i<2;i++){
            float side=i*2-1,forward=sway*side*power;
            eyes[i].localScale=new Vector3(1,.038f+.962f*blink,1);
            arms[i].localRotation=Quaternion.Euler(-10-32*forward+2*Sin(t*2),0,side*(8+3*weight+(speaking&&i==1?10+6*Sin(4*t):0)));
            forearms[i].localRotation=Quaternion.Euler(13+weight*(12+8*forward)+(speaking&&i==1?55+15*Sin(4*t):0),0,-side*3);
            float bend=weight*Max(0,side*Cos(gait))*65*power;
            float strideAngle=Asin(.55f*forward);float thigh=strideAngle*Rad2Deg+bend*.46f;
            legs[i].localRotation=Quaternion.Euler(thigh,0,side*1.4f);
            legs[i].localPosition=P(side*.091f,.104f+.451f*Cos(strideAngle),0);
            knees[i].localRotation=Quaternion.Euler(-bend,0,0);
            feet[i].localRotation=Quaternion.Euler(-thigh+bend*.7f,side*-4,0);
        }
    }
}

