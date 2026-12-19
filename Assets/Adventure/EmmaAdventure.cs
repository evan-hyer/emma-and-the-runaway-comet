using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static Model3;

public partial class EmmaAdventure : MonoBehaviour {
    readonly CometStory story=new CometStory();
    readonly Cast3[] cast=new Cast3[9];
    bool returned,kingstonTalking;
    static readonly Vector3 KingstonSpot=new Vector3(40,0,0);
    bool Rival(int index)=>index==3&&!returned;
    Vector3 Spot(int index)=>Rival(index)?KingstonSpot:new Vector3(14*index+2,0,0);
    string Speaker(int index)=>index>=4?crewNames[index-4]:Rival(index)?"Kingston":story.friends[index];
    readonly Transform[] secrets=new Transform[4];
    readonly string[] ids={"emma","peters","elanor","mosley"};
    readonly Vector3[] starPos={new Vector3(-3,.8f,.7f),new Vector3(11,.8f,-3),new Vector3(25,.8f,.9f),new Vector3(39,.8f,-3)};
    Unity.Cinemachine.CinemachineCamera rig; Camera cam; Transform hero,comet; CometUI ui; AudioSource music,fx;
    Vector3 velocity,camVelocity; Vector3? destination;
    string mode="title"; int area=-1,selected=-1; float endTime; bool mute,walking,stars;
    Action advance; Text hint,location; Transform pointer;
    float clock; float nextStep;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){if(!FindAnyObjectByType<EmmaAdventure>())new GameObject("Emma").AddComponent<EmmaAdventure>();}
    void Start(){
        Application.targetFrameRate=60;
        QualitySettings.SetQualityLevel(QualitySettings.names.Length-1);
        cam=Camera.main;
        if(!cam){var go=new GameObject("Follow Camera",typeof(Camera),typeof(AudioListener));cam=go.GetComponent<Camera>();go.tag="MainCamera";}
        cam.gameObject.AddComponent<Unity.Cinemachine.CinemachineBrain>();rig=new GameObject("Comet camera").AddComponent<Unity.Cinemachine.CinemachineCamera>();rig.Lens.FieldOfView=42;rig.Lens.NearClipPlane=.08f;cam.fieldOfView=42;cam.nearClipPlane=.08f;cam.farClipPlane=85;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=CometUI.Dye("#9BD8F2");
        cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
        foreach(var light in FindObjectsByType<Light>())light.enabled=false;
        var sun=new GameObject("Afternoon light").AddComponent<Light>();sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(44,-32,0);sun.color=CometUI.Dye("#FFF0D7");sun.intensity=1.28f;sun.shadows=LightShadows.Soft;sun.shadowStrength=.65f;
        RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=CometUI.Dye("#D4E7FF");RenderSettings.ambientEquatorColor=CometUI.Dye("#D4CAC0");RenderSettings.ambientGroundColor=CometUI.Dye("#AE795E");
        var volume=gameObject.AddComponent<Volume>();volume.isGlobal=true;volume.priority=50;
        volume.profile=ScriptableObject.CreateInstance<VolumeProfile>();
        volume.profile.Add<Bloom>().intensity.Override(.36f);volume.profile.Add<Vignette>().intensity.Override(.16f);
        volume.profile.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
        music=gameObject.AddComponent<AudioSource>();fx=gameObject.AddComponent<AudioSource>();
        music.loop=true;music.clip=Resources.Load<AudioClip>("score");music.volume=.35f;
        mute=PlayerPrefs.GetInt("quiet")==1;music.mute=fx.mute=mute;music.Play();
        new Rig("Maple Grove Elementary School").Paint(School3.Draw);
        for(int i=0;i<4;i++){
            cast[i]=new Cast3(ids[i]);cast[i].root.position=new Vector3(i==0?-1:14*(i-1)+2,0,i==0?-2:0);
            cast[i].Animate(0,false,false,0,false);
            secrets[i]=Star("Hidden star",.24f,"#FFBC1A");secrets[i].position=starPos[i];
        }
        cast[4]=new Cast3("kingston");cast[4].root.position=KingstonSpot;
        SetupCrew();returned=PlayerPrefs.GetInt("signReturned")==1;
        hero=cast[0].root;comet=Star("Paper Comet",.62f,"#FFCC32");pointer=Star("Next friend",.17f,"#42E9D2");
        var face=new Rig("Smile");face.root.SetParent(comet,false);
        face.Paint(()=>{foreach(int d in new[]{-1,1})Ball(.112f*d,.02f,.088f,.057f,.085f,.04f,"#281D3B");
            for(int j=-3;j<=3;j++)Ball(j*.022f,-.109f+.004f*j*j,.09f,.028f,.027f,.025f,"#602337");});
        story.done=Mathf.Clamp(PlayerPrefs.GetInt("ribbons"),0,3);story.stars=PlayerPrefs.GetInt("stars");
        ui=new CometUI();ReadBook();Title();
    }
    Transform Star(string label,float radius,string color){
        var obj=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));var m=new Mesh();var verts=new Vector3[12];var tris=new int[60];
        for(int j=0;j<10;j++){
            float a=j*.2f*Mathf.PI;verts[j]=new Vector3(Mathf.Sin(a),Mathf.Cos(a),0)*radius*(j%2==0?1:.48f);
            int k=j*6;tris[k]=10;tris[k+1]=j;tris[k+2]=(j+1)%10;tris[k+3]=11;tris[k+4]=(j+1)%10;tris[k+5]=j;
        }
        verts[10]=Vector3.back*radius*.16f;verts[11]=Vector3.forward*radius*.16f;
        m.vertices=verts;m.triangles=tris;m.RecalculateNormals();obj.GetComponent<MeshFilter>().sharedMesh=m;obj.GetComponent<MeshRenderer>().sharedMaterial=Ink(color);return obj.transform;
    }
    void Play(string clip){var a=Resources.Load<AudioClip>(clip);if(a)fx.PlayOneShot(a,.65f);}
    void Save(){if(mode=="festivalMap")return;if(mode=="festival"||mode=="festivalPause"){SaveFestival();return;}if(mode=="ride"||mode=="ridePause"){SaveRide();return;}WriteBook();PlayerPrefs.SetInt("crew",crew);PlayerPrefs.SetInt("signReturned",returned?1:0);PlayerPrefs.SetInt("stars",story.stars);PlayerPrefs.SetInt("ribbons",story.done);PlayerPrefs.SetInt("quiet",mute?1:0);PlayerPrefs.Save();}
    void Set(string state){fx.pitch=1;mode=state;advance=null;destination=null;ui.Clear();StopAllCoroutines();walking=false;}
    void Title(){
        Set("title");ui.Cover();advance=Begin;
        if(RidePending)ui.Button("Back to Level 1",398,230,355,ReturnToSchool,false);
        else if(BusUnlocked)ui.Button("Level 2   /   Bus ride",398,230,355,StartRide,false);
        else if(book?.chapter==7&&book.scene=="walk"&&returned&&story.done==3)
            ui.Button("Level 1   /   Final flight",398,230,395,()=>{Begin();hero.position=new Vector3(43,0,-1);selected=3;Choice();},false);
        if(RidePending)advance=ResumeRide;
        ui.Button(RidePending?"Continue bus ride":HasSave?"Continue adventure":"Play in 3D",-430,230,350,()=>{if(RidePending)ResumeRide();else Begin();});
        if(FestivalMax>=3){ui.Button("Levels 3 - 5   /   Lantern Festival",FestivalLast>=3?-325:0,130,520,FestivalMap);if(FestivalLast>=3){advance=()=>EnterFestival(FestivalLast);ui.Button("Continue level "+FestivalLast,325,130,373,advance);}}
        ui.Label("Maple Grove Elementary School   /   Starfall Valley",-430,319,710,50,24);
    }
    void Begin()=>ResumeBook();
    void Walk(){
        Set("walk");kingstonTalking=false;selected=-1;area=-1;
        ui.Panel(-480,-374,548,94,"#102C45EF");location=ui.Label("",-480,-374,516,72,28);
        ui.Panel(260,-374,420,74,"#102C45EF");ui.Label("Ribbons  "+story.done+" / 3       Stars  "+story.Found+" / 4",260,-374,396,64,26);
        ui.Button(mute?"Unmute":"Mute",558,-374,133,()=>{mute=!mute;music.mute=fx.mute=mute;Save();Walk();},false);
        ui.Button("Pause",700,-374,130,Pause,false);
        ui.Panel(-550,-294,405,51,"#132D49EA");ui.Label("Pink stars   /   Crew "+CrewCount+" of 4     E to talk",-550,-294,385,46,21);
        ui.Panel(0,375,1010,78,"#102C45EA");hint=ui.Label("",0,375,975,63,26);
    }
    void Pause(){
        Set("pause");Save();ui.Card("Progress saved","Use WASD or arrows to walk. Hold Shift to run. Press E near a friend. Talk to the four extra helpers for flight assists. Find a golden star in each room. Your ribbons and stars save automatically.");
        ui.Button("Resume",-259,124,235,Walk);ui.Button("Save & Title",0,124,255,SaveTitle,false);ui.Button("Restart",259,124,235,Confirm,false);advance=Walk;
    }
    void Confirm(){Set("confirm");ui.Card("Start over?","This clears your adventure, flight crew and checkpoints. Your best flight score stays.");ui.Button("Go back",-150,124,250,Walk);ui.Button("Start over",150,124,250,ResetStory,false);}
    void ResetStory(){book=null;chapter=player=caught=repairs=crew=0;arc=side=0;returned=false;story.done=story.stars=0;story.ResetPuzzle();Begin();}
    void Talk(string title,string detail,Action next,string button="Next"){
        Set("talk");advance=next;
        ui.Panel(0,291,1260,226,"#BD7627");
        ui.Panel(0,285,1260,226,"#FFFAEB");
        ui.Label(title,-380,220,440,53,36,"#106461");
        ui.Label(detail,-139,307,908,116,29,"#163149");
        ui.Button(button,464,306,254,next);
    }
    void Meet(){
        if(selected<0)return;Play("tap");if(selected>=4){MeetCrew(selected-4);return;}
        if(selected<story.done){Talk(story.friends[selected],story.reward[selected],Walk);return;}
        if(Rival(selected)){
            kingstonTalking=true;
            Talk("Kingston","I practiced my magic trick all week. Then everybody cheered for a piece of paper! So I hid the S. One star. Me.",StandUp,"Speak up");
            return;
        }
        story.ResetPuzzle();Talk(story.friends[selected],story.intro[selected],story.done==3?(Action)EnterMission:()=>Puzzle(""),story.done==3?"I have an idea!":"Let's try!");
    }
    void StandUp(){
        Set("standup");
        ui.Card("Emma","Kingston is keeping the comet out of the show. How will you stand up for your friend?");
        ui.Button("Set a boundary",-205,127,370,()=>ReturnSign(false));
        ui.Button("Ask Miss Peters",205,127,370,()=>ReturnSign(true));
    }
    void ReturnSign(bool help){
        Talk(help?"Miss Peters":"Emma",help?
            "Thanks for telling me, Emma. Kingston, teasing hurts. Give the S back, please. Everyone gets a turn.":
            "Stop picking on my friend. We all worked on this show. Give the S back, Kingston.",()=>{
                returned=true;Save();Play("find");
                Talk("Kingston","I was mean. I'm sorry. Here's the S. My magic trick uses a spotlight. Could I shine it so the comet can find its way home?",Walk,"Find the comet");
            });
    }
    void Choice(){Set("choice");ui.Card("Emma","Let's put the S back. Stars of the Show! What should I draw to fly beside you?");
        ui.Button("Little stars",-180,127,315,()=>Brief(true));ui.Button("Paper flowers",180,127,315,()=>Brief(false));}
    void Puzzle(string response){
        Set("puzzle");int n=story.done;string[] titles={"The mixed-up picture","The window song","The starlight mirrors"};
        string[] guides={"What happened first? Choose all three in order.","Watch the four notes, then repeat the pattern.","Match the map:  DOWN    RIGHT    LEFT.  Click to turn."};
        ui.Card(titles[n],response==""?guides[n]:response);ui.Button("Pause",0,267,180,PausePuzzle,false);
        int count=n==1?4:3;
        string[] options=n==0?new[]{"Lift off","Fold paper","Add ribbons"}:n==1?new[]{"Moon","Star","Cloud","Planet"}:Array.ConvertAll(story.mirrors,j=>new[]{"UP","RIGHT","DOWN","LEFT"}[j]);
        var keys=new Button[count];for(int i=0;i<count;i++){
            int j=i;keys[i]=ui.Button((j+1)+"   "+options[i],(i-(count-1)*.5f)*235,121,218,()=>Pick(j),false);}
        Save();if(n==1){ui.Button("Replay",287,267,205,()=>{story.step=0;Puzzle("");});if(response=="")StartCoroutine(Demo(keys));}
    }
    IEnumerator Demo(Button[] keys){
        mode="demo";foreach(var b in keys)b.interactable=false;
        yield return new WaitForSeconds(.56f);
        foreach(int note in story.song){var im=keys[note].image;var old=im.color;im.color=CometUI.Dye("#FF9840");Play("note"+note);yield return new WaitForSeconds(.58f);im.color=old;yield return new WaitForSeconds(.17f);}
        Puzzle("Your turn! Play the four notes.");
    }
    void Pick(int i){
        if(mode!="puzzle"||i>(story.done==1?3:2))return;
        Play(story.done==1?"note"+i:"tap");int result=story.Try(i);
        if(result==1){int n=story.done++;Play("find");Talk(story.ribbons[n],story.reward[n],Walk,"Keep exploring");Save();return;}
        if(result<0)Puzzle(story.done==0?"Try folding the paper first. Then give it a tail!":"Try again. The first tap was Star. Use Replay for a clue.");
        else Puzzle(story.done==2?"Match the map:  DOWN    RIGHT    LEFT.  Click to turn.":"You got "+story.step+" right! What comes next?");
    }
    Transform[] parade=new Transform[10];
    void Finish(bool littleStars){
        PlayerPrefs.SetInt("windowSeatUnlocked",1);
        camVelocity=Vector3.zero;rig.transform.SetPositionAndRotation(new Vector3(41.8f,2.8f,-9.3f),Quaternion.Euler(9,0,0));Set("end");endTime=clock;Play("win");stars=littleStars;
        hero.position=new Vector3(42,0,-1);hero.rotation=Quaternion.identity;
        for(int i=1;i<4;i++){cast[i].root.position=new Vector3(42+(i==1?-2.61f:i==2?-.86f:.86f),0,-.78f);cast[i].root.rotation=Quaternion.identity;}
        cast[4].root.position=new Vector3(44.61f,0,-.78f);cast[4].root.rotation=Quaternion.identity;
        for(int i=0;i<4;i++)cast[5+i].root.SetPositionAndRotation(new Vector3(42+new[]{-3.52f,-1.60f,1.60f,3.52f}[i],0,i==0||i==3?-.72f:-1.35f),Quaternion.identity);
        for(int i=0;i<10;i++){
            if(stars) parade[i]=Star("Friend",.16f,i%2==0?"#FFBB36":"#FF729B");
            else {var flower=new Rig("Paper flower");flower.Paint(()=>{for(int k=0;k<6;k++)Ball(.1f*Mathf.Sin(k*1.047f),.1f*Mathf.Cos(k*1.047f),0,.14f,.14f,.06f,"#F7739A");Ball(0,0,.04f,.15f,.15f,.1f,"#FFCF22");});parade[i]=flower.root;}
        }
        ui.Button("Level 2   /   Ride home",0,271,410,()=>{LeaveEnd();StartRide();});
        ui.Button("Replay chapter",-616,369,267,()=>{LeaveEnd();chapter=0;EnterMission();},false);ui.Button("Save & Title",605,369,245,SaveTitle,false);ui.Panel(0,-358,1190,120,"#122B45EF");ui.Label("Stars of the Show",0,-383,1100,58,43,"#FFCF5A");ui.Label("Flight  "+hits+" / 9     Best  "+PlayerPrefs.GetInt("skyBest")+" / 9     Hidden stars  "+story.Found+" / 4",0,-335,1140,50,26);
        Save();ui.Button("Fly again",-315,369,252,()=>{LeaveEnd();Brief(stars);});ui.Button("Explore again",0,369,290,LeaveEnd);ui.Button("New story",315,369,258,()=>{LeaveEnd();Confirm();},false);
    }
    void LeaveEnd(){for(int i=0;i<4;i++)cast[5+i].root.position=crewSpots[i];cast[4].root.position=KingstonSpot;foreach(var tr in parade)if(tr)Destroy(tr.gameObject);for(int i=1;i<=3;i++)cast[i].root.position=new Vector3((i-1)*14+2,0,0);Walk();}
    void Update(){
        clock+=Time.deltaTime;var k=Keyboard.current;
        if(k==null)return;
        if(mode=="festival"||mode=="festivalPause"||mode=="festivalMap"){FestivalUpdate(k);return;}
        if(mode=="ride"||mode=="ridePause"){RideUpdate(k);return;}
        if(started&&clock-lastWrite>4&&(mode=="walk"||mode=="flight"||mode=="stage"))Save();
        if(InChapter&&mode!="title"){StageTick(k);return;}
        if(mode=="flight"||mode=="airPause"){Fly(k);return;}
        if(k.escapeKey.wasPressedThisFrame){
            if(mode=="puzzle"||mode=="demo")PausePuzzle();else if(mode=="puzzlePause")ResumePuzzle();else if(mode=="walk")Pause();else if(mode=="end")LeaveEnd();else if(mode!="title")Walk();return;}
        bool enter=k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame;
        if(mode=="walk")MoveHero(k,enter);
        else if(enter&&advance!=null)advance();
        else if(mode=="puzzle"){if(k.digit1Key.wasPressedThisFrame)Pick(0);else if(k.digit2Key.wasPressedThisFrame)Pick(1);else if(k.digit3Key.wasPressedThisFrame)Pick(2);else if(k.digit4Key.wasPressedThisFrame)Pick(3);}
        if(mode=="title"||mode.StartsWith("festival")||mode=="flight"||mode=="ride"||InChapter)return;
        for(int i=0;i<cast.Length;i++){
            var tr=cast[i].root;bool visible=Mathf.Abs(tr.position.x-hero.position.x)<12;
            if(visible)cast[i].Animate(clock,i==0&&walking,i==0&&walking&&k.shiftKey.isPressed,i==0||mode=="end"?0:Mathf.Clamp((tr.position.x-hero.position.x)*6,-13,13),mode=="talk"&&selected==i-1&&i>0&&(i!=4||kingstonTalking));
            if(i>0&&mode!="end")tr.localRotation=Quaternion.Euler(0,Mathf.Clamp((tr.position.x-hero.position.x)*15,-36,36),0);
            if(i>=5)markers[i-5].gameObject.SetActive(mode=="walk"&&(crew&(1<<(i-5)))==0);
            if(i>=4)continue;
            secrets[i].gameObject.SetActive((story.stars&(1<<i))==0&&mode!="end");
            secrets[i].position=starPos[i]+Vector3.up*.125f*Mathf.Sin(clock*2+i);
            secrets[i].rotation=Quaternion.Euler(0,clock*80,10);
        }
        pointer.gameObject.SetActive(mode=="walk");pointer.position=Spot(story.done)+Vector3.up*(2.54f+.12f*Mathf.Sin(clock*3));
        comet.position=new Vector3(44,1.4f+.19f*Mathf.Sin(clock*2),0);
        if(mode=="end"){
            float t=clock-endTime;comet.position=new Vector3(42+1.75f*Mathf.Sin(t),2.82f+.17f*Mathf.Sin(t*2),0);
            for(int i=0;i<10;i++)parade[i].position=comet.position+new Vector3(1.25f*Mathf.Cos(t+i*.6283f),.43f*Mathf.Sin(t+i*.6283f),.21f);
        }
        var center=hero.position;center.x=Mathf.Clamp(center.x,-2.6f,44.6f);
        center.z=Mathf.Clamp(center.z,-3.05f,1.25f);
        if(mode=="end")center=new Vector3(41.8f,0,-.7f);
        var goal=center+new Vector3(0,mode=="end"?2.8f:2.82f,mode=="end"?-8.6f:-5.9f);
        Quaternion aim=Quaternion.Euler(mode=="end"?9:16,0,0);
        if(mode=="talk"){
            Vector3 actor=selected<0?hero.position:selected>=4?crewSpots[selected-4]:selected==3&&kingstonTalking?KingstonSpot:Spot(selected);
            var mid=(actor+hero.position)*.5f;
            var diff=hero.position-actor;
            float yaw=Mathf.Abs(diff.x)<.85f&&selected>=0?(diff.z>0?39f:-39f):0;
            var orbit=Quaternion.Euler(0,yaw,0);
            goal=mid+orbit*new Vector3(0,selected==0?1.72f:1.53f,-3.15f);
            aim=Quaternion.Euler(10,yaw,0);
            hero.rotation=Quaternion.Slerp(hero.rotation,Quaternion.Euler(0,yaw+Mathf.Sign((Quaternion.Inverse(orbit)*diff).x)*36,0),Time.deltaTime*9);
        }
        rig.transform.position=Vector3.SmoothDamp(rig.transform.position,goal,ref camVelocity,.2f);
        rig.transform.rotation=Quaternion.Slerp(rig.transform.rotation,aim,1-Mathf.Exp(-10*Time.deltaTime));
    }
    void MoveHero(Keyboard k,bool enter){
        Vector3 dir=new Vector3((k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0),0,
            (k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0));
        var mouse=Mouse.current;
        if(mouse!=null&&mouse.leftButton.wasPressedThisFrame&&!EventSystem.current.IsPointerOverGameObject()){
            var ray=cam.ScreenPointToRay(mouse.position.ReadValue());
            if(new Plane(Vector3.up,0).Raycast(ray,out float distance))destination=ray.GetPoint(distance);
        }
        if(dir.sqrMagnitude>0)destination=null;
        if(destination.HasValue){dir=destination.Value-hero.position;if(dir.magnitude<.12f){destination=null;dir=Vector3.zero;}}
        var prev=hero.position;
        var p=prev+dir.normalized*(k.shiftKey.isPressed?4.35f:2.6f)*Time.deltaTime;
        p.x=Mathf.Clamp(p.x,-5.8f,Mathf.Min(47,story.done*14+6));p.z=Mathf.Clamp(p.z,-3.8f,1.55f);
        selected=-1;
        for(int i=0;i<=story.done;i++){
            var diff=p-Spot(i);
            if(diff.magnitude<.79f)p+=diff.normalized*(.79f-diff.magnitude);
            if(diff.magnitude<2.15f)selected=i;
        }
        CheckCrew(ref p);
        if(returned&&Vector3.Distance(p,KingstonSpot)<.79f)p=KingstonSpot+(p-KingstonSpot).normalized*.79f;
        walking=(p-prev).sqrMagnitude>.000001f;hero.position=p;
        if(walking){
            hero.rotation=Quaternion.Slerp(hero.rotation,Quaternion.LookRotation(-dir),1-Mathf.Exp(-16*Time.deltaTime));
            if(clock>nextStep){nextStep=clock+(k.shiftKey.isPressed?.147f:.192f);fx.PlayOneShot(Resources.Load<AudioClip>("tap"),.07f);}
        }
        area=Mathf.Clamp(Mathf.FloorToInt((p.x+7)/14),0,3);
        location.text=story.places[area]+"   /   "+Speaker(story.done);
        Vector3 delta=Spot(story.done)-p;
        hint.text=selected>=0?"E   /   Talk to "+Speaker(selected):"WASD to walk     /     "+Speaker(story.done)+"    "+(Mathf.Abs(delta.x)>1.6f?(delta.x>0?"right":"left"):delta.z>0?"ahead":"behind")+"    "+Mathf.CeilToInt(delta.magnitude)+" m";
        if((story.stars&(1<<area))==0&&(p-starPos[area]).sqrMagnitude<1.23f){
            story.stars|=1<<area;Save();Play("find");Talk("Emma's journal   /   "+story.Found+" of 4",story.memories[area],Walk);return;}
        if(enter)Meet();
    }
}




