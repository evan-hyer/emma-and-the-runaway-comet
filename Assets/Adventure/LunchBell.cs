using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Model3;

public partial class EmmaAdventure {
    int chapter,player,caught,repairs;
    float arc,side,beatTime,toastTime;
    Transform dial,needle;
    bool InChapter=>chapter>0&&chapter<7;
    bool ActionBeat=>chapter==2||chapter==3||chapter==5;
    bool Lab=>chapter>=4;
    readonly int[] team={0,2,3};
    readonly string[] names={"Emma","Eleanor","Mosley"};
    readonly string[] powers={"Wide tray","Slow motion","Super sprint"};
    readonly float[] stations={-3.15f,0,3.15f};
    readonly int[] order={0,2,1,1,2,0};
    readonly string[] tasks={"Fit the base","Aim the mirror","Tune the bell","Play the lullaby","Redirect the beam","Fix the switch"};
    readonly int[] throws={0,-3,3,-1,2};
    readonly Vector3[] home=new Vector3[5];
    readonly Quaternion[] facing=new Quaternion[5];
    readonly Vector3 underground=new Vector3(0,-100,0);
    Vector3 returnPoint;
    Transform setRoot,cafe,lab,robot,headBox,tray,snack,target,beacon,display;
    readonly Transform[] builds=new Transform[6],debris=new Transform[6],paws=new Transform[2],ears=new Transform[2];
    Text objective,ability;
    string toast;
    float Aim=>Mathf.Sin(arc*2.7f);
    void EnterMission(){
        if(chapter==7){Choice();return;}
        chapter=1;player=caught=repairs=0;side=arc=0;OpenStage();
    }
    void OpenStage(){
        returnPoint=hero.position;
        for(int i=0;i<5;i++){home[i]=cast[i].root.position;facing[i]=cast[i].root.rotation;}
        if(!setRoot)BuildStage();
        setRoot.gameObject.SetActive(true);ShowBeat();
    }
    void PackStage(){
        setRoot.gameObject.SetActive(false);
        for(int i=0;i<5;i++)cast[i].root.SetPositionAndRotation(home[i],facing[i]);
        rig.transform.SetPositionAndRotation(returnPoint+new Vector3(0,3,-6),Quaternion.Euler(16,0,0));
        camVelocity=Vector3.zero;
    }
    void ShowBeat(){
        beatTime=toastTime=0;
        cafe.gameObject.SetActive(!Lab);lab.gameObject.SetActive(Lab);
        Set(ActionBeat?"stage":"cinema");
        if(ActionBeat){
            ui.Panel(0,-353,1150,96,"#102B46F5");
            objective=ui.Label("",0,-353,1116,77,32);
            ui.Panel(0,353,1270,100,"#102B46F5");
            ability=ui.Label("",0,331,1200,45,26,"#FFD673");
            ui.Label("1   Emma      2   Eleanor      3   Mosley          A / D   Move          Esc   Save & pause",0,375,1220,44,23);
        }else{
            string title=chapter==1?"Kingston   /   The lunch bell":chapter==4?"Eleanor   /   Below the cafeteria":"Kingston   /   Curtain call";
            string line=chapter==1?"My trick was supposed to make ONE apple disappear. I hit the lunch button instead! Catch five apples. Then toss one at the off switch!":
              chapter==4?"The model opened a secret lift! That's the old mechanical school cat. Its lunch bell is stuck on repeat. I know a song that might calm it down.":
              "I found the off switch! The cat's purring, the S is back, and my spotlight is yours. Emma, let's give that comet a sky full of friends.";
            ui.Panel(0,288,1260,220,"#102B46F5");ui.Label(title,-135,220,920,48,34,"#FFCF5A");
            ui.Label(line,-135,305,920,116,28);ui.Button(chapter==1?"Catch!":chapter==4?"To work!":"To the show",462,297,255,NextBeat);
            advance=NextBeat;
        }
        PoseStage(false);Save();
    }
    void NextBeat(){
        Play("find");
        if(chapter==6){PackStage();chapter=7;selected=3;Choice();Save();return;}
        chapter++;repairs=0;side=0;ShowBeat();
    }
    void StagePause(){
        Set("stagePause");Save();ui.Card("Adventure saved",chapter==2&&caught==5?"Press Space as the pointer crosses the green stripe to shut off the launcher.":chapter==2?
            "Stand under the glowing star to catch each apple. Emma has a wide tray. Eleanor slows time. Mosley runs fastest. Switch with 1, 2 or 3.":
            "Move to the gold star. Choose the teammate shown at the top with 1, 2 or 3, then press E to repair the project.");
        ui.Button("Resume",-156,124,263,ShowBeat);ui.Button("Save & Title",156,124,268,SaveTitle,false);
    }
    void StageTick(Keyboard k){
        bool go=k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame;
        if(mode=="stagePause"){if(go||k.escapeKey.wasPressedThisFrame)ShowBeat();return;}
        if(k.escapeKey.wasPressedThisFrame){StagePause();return;}
        beatTime+=Time.deltaTime;
        if(!ActionBeat){if(go){NextBeat();return;}PoseStage(false);return;}
        int pick=k.digit1Key.wasPressedThisFrame?0:k.digit2Key.wasPressedThisFrame?1:k.digit3Key.wasPressedThisFrame?2:player;
        if(pick!=player){player=pick;Play("note"+player);}
        int dir=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
        StageStep(dir,go,Time.deltaTime);
    }
    void StageStep(int dir,bool go,float dt){
        toastTime-=dt;side=Mathf.Clamp(side+dir*(player==2?7.2f:4.3f)*dt,-4.1f,4.1f);
        if(chapter==2&&caught==5){
            if(arc<0){
                arc=Mathf.Min(0,arc+dt);
                if(arc==0){chapter=3;repairs=0;Play("win");ShowBeat();return;}
            }else{
                arc+=dt;
                if(go){
                    if(Mathf.Abs(Aim)<.34f){arc=-.84f;Play("find");Save();}
                    else{Notice("Wait for the green zone!");Play("tap");}
                }
            }
        }else if(chapter==2){
            arc+=dt/(player==1?3.9f:2.45f);
            if(arc>=1){
                arc=0;
                if(Mathf.Abs(side-throws[caught])<=(player==0?1.35f:.82f)){
                    Play("note"+caught%4);caught++;
                    if(caught==5){Notice("One last toss!");side=0;}
                    Notice("Caught it!");
                }else{Play("tap");Notice("Almost! Try the same spot.");}
                Save();
            }
        }else if(go){
            int index=(Lab?3:0)+repairs;
            if(Mathf.Abs(side-stations[repairs])>1.05f)Notice("Move closer to the gold star.");
            else if(player!=order[index])Notice("Switch to "+names[order[index]]+" with "+(order[index]+1)+".");
            else{
                Play("note"+repairs);repairs++;
                if(repairs==3){chapter++;side=0;Play("find");ShowBeat();return;}
                Notice("It works!");Save();
            }
        }
        PoseStage(dir!=0);
    }
    void Notice(string s){toast=s;toastTime=.72f;}
    void PoseStage(bool moving){
        bool food=chapter==2,repair=chapter==3||chapter==5;
        var origin=underground;
        float pan=Mathf.SmoothStep(0,1,beatTime/3.2f);
        Vector3 eye=new Vector3(0,3.05f,Lab?-9.15f:-8.25f),focus=new Vector3(0,Lab?1.75f:1.43f,.4f);
        if(!ActionBeat){
            eye=Vector3.Lerp(chapter==1?new Vector3(2,1.65f,-3.6f):new Vector3(-2,2.45f,-4.4f),eye,pan);
            focus=Vector3.Lerp(chapter==1?new Vector3(3.62f,1.1f,1.6f):new Vector3(0,2.85f,2.6f),focus,pan);
        }
        rig.transform.SetPositionAndRotation(origin+eye,Quaternion.LookRotation(focus-eye));
        for(int j=0;j<3;j++){
            var c=cast[team[j]];bool lead=j==player;
            var pos=lead?new Vector3(side,0,-.72f):new Vector3(-4.65f+j*.87f,0,2.08f);
            c.root.SetPositionAndRotation(origin+pos,Quaternion.Euler(0,lead?0:-18,0));
            c.Animate(clock,lead&&moving,lead&&moving&&j==2,0,chapter==4&&j==1);
            if(lead&&food)c.CarryTray();
        }
        cast[4].root.SetPositionAndRotation(origin+new Vector3(4.16f,0,1.75f),Quaternion.Euler(0,26,0));
        cast[4].Animate(clock,false,false,0,chapter==1||chapter==6);
        snack.gameObject.SetActive(food);target.gameObject.SetActive(food&&caught<5);dial.gameObject.SetActive(food&&caught==5&&arc>=0);tray.gameObject.SetActive(food);
        beacon.gameObject.SetActive(repair);display.gameObject.SetActive(chapter<3);
        if(food){
            float dest=throws[Mathf.Min(caught,4)],u=Mathf.Clamp01((arc-.18f)/.82f);
            tray.localPosition=new Vector3(side,.84f,-1.02f);tray.localScale=new Vector3(player==0?2.5f:1.45f,1,1);
            target.localPosition=new Vector3(dest,.09f,-1.44f);
            snack.localPosition=Vector3.Lerp(new Vector3(3.2f,1.48f,1.5f),new Vector3(dest,1.03f,-1.02f),u)+Vector3.up*(6.9f*u*(1-u));
            snack.localRotation=Quaternion.Euler(0,0,u*360);
            objective.text="CATCH   "+caught+" / 5      Stand on the gold marker     "+(dest<side-.8f?"<  LEFT":dest>side+.8f?"RIGHT  >":"HOLD HERE");
        }
        if(food&&caught==5){
            needle.localPosition=new Vector3(Aim*1.95f,0,-.19f);
            float progress=arc<0?1+arc/.84f:0;
            snack.localPosition=Vector3.Lerp(new Vector3(side+.41f,1.08f,-1.12f),new Vector3(3.16f,1.62f,1.38f),progress)+Vector3.up*(7*progress*(1-progress));
            objective.text=arc<0?"Bullseye! Look out for the model!":"5 / 5    Toss at the OFF button!    SPACE in the center green zone";
        }
        if(repair){
            int TaskIndex=repairs+(Lab?3:0);
            beacon.localPosition=new Vector3(stations[repairs],1.93f+.11f*Mathf.Sin(clock*4),.15f);
            objective.text=(Lab?"WORKSHOP":"REBUILD")+"   "+repairs+" / 3     "+(order[TaskIndex]+1)+"   "+names[order[TaskIndex]]+"    /    "+tasks[TaskIndex]+"    [ E ]";
        }
        if(ActionBeat)ability.text=(toastTime>0?toast+"     ":"")+names[player]+"    /    "+powers[player];
        for(int i=0;i<6;i++){
            bool show=i<3?chapter==3:Lab;
            bool done=chapter==6||chapter==5&&i-3<repairs||chapter==3&&i<repairs;
            builds[i].gameObject.SetActive(show&&done);debris[i].gameObject.SetActive(show&&!done);
            if(show&&!done&&chapter==3){
                float v=Mathf.Clamp01(beatTime/.82f);
                debris[i].localPosition=Vector3.Lerp(new Vector3(0,1.25f,1.3f),new Vector3(stations[i],0,.54f),v)+Vector3.up*(4*v*(1-v));
                debris[i].localRotation=Quaternion.Euler(0,v*360,0);
            }
        }
        if(Lab){
            float pulse=Mathf.Sin(clock*(chapter==6?1.4f:4));
            headBox.localRotation=Quaternion.Euler(0,8*pulse,chapter==6?9:pulse*3);
            for(int d=0;d<2;d++){
                paws[d].localPosition=new Vector3(d==0?-1.45f:1.45f,1.14f+.24f*(d==0?pulse:-pulse),-.6f);
                ears[d].localRotation=Quaternion.Euler(0,0,(d==0?1:-1)*(34+pulse*8));
            }
        }
    }
}
