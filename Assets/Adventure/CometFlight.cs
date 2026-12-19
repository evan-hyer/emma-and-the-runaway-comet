using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Model3;

public partial class EmmaAdventure {
    readonly string[] crewNames={"Mrs. Hunter","Rosie","Giada","Officer Gossett"};
    readonly Vector3[] crewSpots={new(5,0,-1.4f),new(19,0,-1.4f),new(33,0,-1.4f),new(46,0,-2)};
    readonly string[] lines={
        "I found a paper S stuck to my attendance book. Then a kid in a red cap grabbed it. Take my giant paper clip. It can hook a missed ring!",
        "Emma! I made a windsock from my spare gym sock. The wind is going THAT way. So is the smell. I'll steer you back if you drift!",
        "I folded the school map into a glider. See the tiny X? That's the courtyard. I'll fly ahead and catch a ring for you!",
        "Officer Gossett, school resource officer, reporting for comet duty! The courtyard is clear. I'll flash my light if you miss a turn."};
    readonly string[] rescues={"Mrs. Hunter hooked it!","Rosie caught the wind!","Giada sent her glider!","Officer Gossett lit the way!"};
    bool scored;
    int crew,hits,gate,backup,streak;
    int CrewCount {get{int n=0;for(int i=0;i<4;i++)n+=(crew>>i)&1;return n;}}
    readonly Transform[] markers=new Transform[4];
    void SetupCrew(){
        crew=AdventurePrefs.GetInt("crew")&15;
        string[] names={"hunter","rosie","giada","gossett"};
        for(int i=0;i<4;i++){
            cast[i+5]=new Cast3(names[i]);cast[i+5].root.position=crewSpots[i];
            markers[i]=Star("Flight helper",.135f,"#FF6893");
            markers[i].position=crewSpots[i]+Vector3.up*(i==0||i==3?2.37f:1.94f);
        }
    }
    void CheckCrew(ref Vector3 p){
        for(int i=0;i<4;i++){
            var d=p-crewSpots[i];
            if(d.magnitude<.78f)p=crewSpots[i]+d.normalized*.78f;
            if(d.magnitude<2.15f&&(selected<0||d.magnitude<(p-Spot(selected)).magnitude))selected=i+4;
        }
    }
    void MeetCrew(int i){
        bool joined=(crew&(1<<i))!=0;
        crew|=1<<i;Save();
        if(!joined)Play("find");
        Talk(crewNames[i],joined?"I'm on your flight crew, Emma! Look for the pink stars to recruit the others. Each of us can save one missed ring.":lines[i],Walk,joined?"See you!":"Crew +1");
    }
    readonly int[] lanes={0,-3,3,3,0,-3,3,-3,0};
    readonly string[] colors={"#FFC338","#FA526C","#22CCDF"};
    Transform sky;
    readonly Transform[] sparks=new Transform[14];
    readonly Transform[] rings=new Transform[9],blocks=new Transform[8],tails=new Transform[30];
    float travel,x,bank,feedback;
    Text score,caption;
    void Brief(bool little){
        stars=little;Set("brief");
        ui.Card("Operation Paper Sky","Guide the comet through nine rings to light up the show! Steer with A and D or the arrow keys. Your crew can save "+CrewCount+" misses. Everyone makes it home.");
        ui.Button("Launch!",160,126,265,Launch);ui.Button("Find helpers",-160,126,265,Walk,false);advance=Launch;Save();
    }
    void BuildSky(){
        sky=new GameObject("Flight over Maple Grove").transform;sky.position=Vector3.up*100;
        var ground=new Rig("Playing fields");ground.root.SetParent(sky,false);
        ground.Paint(()=>{
            Box(0,-8,-31,126,.5f,98,"#87BE79");
            Box(0,-7.7f,-31,6,.12f,98,"#648293");
            for(int j=0;j<14;j++)for(int side=-1;side<=1;side+=2){
                float xx=side*(10+j%4*6),yy=3+j%3*1.7f,z=-8-j*4;
                Ball(xx,yy,z,8,2,4,"#FFF8EC");Ball(xx+2,yy+.7f,z,4,3,4,"#FFF8EC");
                Ball(xx+side*11,-7,z,15,8+j%5,11,"#579D88");
            }
            Ball(5,6,-54,6,6,6,"#FFDE79");
        });
        for(int i=0;i<8;i++){
            var row=new Rig("School block");blocks[i]=row.root;row.root.SetParent(sky,false);
            row.Paint(()=>{
                Box(0,-7.56f,0,.19f,.04f,4,"#FFECAA");
                foreach(int side in new[]{-1,1}){
                    float b=side*(9+i%2*2),h=2.5f+(i+(side+1))%3;
                    Box(b,-7.6f+h/2,0,7,h,6,"#CB8059");Box(b,-7.6f+h,0,7.5f,.39f,6.5f,"#35556C");
                    for(int j=-2;j<=2;j++)Box(b+j*1.2f,-8.6f+h,3.02f,.87f,1,.1f,"#B3E3F2");
                    Rod(side*5,-7.6f,3,side*5,-5,3,.23f,"#74412F");
                    Ball(side*5,-4.85f,3,2.45f,3,2.35f,i%2==0?"#6DA749":"#EDA432");
                }
            });
        }
        for(int i=0;i<9;i++){
            var loop=new Rig("Sky ring");rings[i]=loop.root;loop.root.SetParent(sky,false);
            loop.Paint(()=>{
                for(int j=0;j<32;j++){
                    float a=j*Mathf.PI/16,b=(j+1)*Mathf.PI/16;
                    Rod(1.56f*Mathf.Sin(a),1.56f*Mathf.Cos(a),0,1.56f*Mathf.Sin(b),1.56f*Mathf.Cos(b),0,.106f,j%4==0?"#FFF4CF":colors[i/3]);
                }
            });
            var gem=Star("Spark",.38f,colors[i/3]);gem.SetParent(loop.root,false);
        }
        for(int i=0;i<sparks.Length;i++){
            sparks[i]=Star("Firework",.12f,colors[i%3]);sparks[i].SetParent(sky,false);
        }
        for(int i=0;i<30;i++){
            var ribbon=new Rig("Ribbon");tails[i]=ribbon.root;ribbon.root.SetParent(sky,false);
            ribbon.Paint(()=>Box(0,0,0,.13f,.075f,.38f,colors[i%3]));
        }
    }
    void Launch(){
        if(!sky)BuildSky();
        sky.gameObject.SetActive(true);
        foreach(var ring in rings)ring.gameObject.SetActive(true);
        travel=x=bank=feedback=0;gate=hits=streak=0;backup=crew;
        Play("find");AirHUD();DrawFlight();
    }
    void AirHUD(){
        Set("flight");ui.Panel(0,-365,940,78,"#102C45F5");
        score=ui.Label("",0,-365,910,66,30);
        ui.Panel(0,360,1110,82,"#102C45F5");caption=ui.Label("",0,360,1070,72,29,"#FFDB76");
        feedback=0;
    }
    void Fly(Keyboard k){
        if(mode=="airPause"){
            if(k.escapeKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame)AirHUD();
            return;
        }
        if(k.escapeKey.wasPressedThisFrame){
            PauseAir();
            return;
        }
        int dir=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
        StepFlight(dir,Time.deltaTime);
    }
    void StepFlight(int dir,float dt){
        x=Mathf.Clamp(x+dir*5.7f*dt,-4.4f,4.4f);bank=Mathf.Lerp(bank,-dir*22,dt*7);
        travel+=dt*(7+Mathf.Min(2,gate/3)*2);feedback-=dt;
        if(gate<9&&travel>=21+18*gate){
            bool hit=Mathf.Abs(x-lanes[gate])<=1.48f;
            streak=hit?streak+1:0;
            if(hit)caption.text=streak>1?streak+" in a row!":"Right through the middle!";
            else if(backup!=0){
                int i=0;while((backup&(1<<i))==0)i++;
                backup&=~(1<<i);hit=true;caption.text=rescues[i];
            }else caption.text="Keep flying! Aim for the next star.";
            scored=hit;if(hit){hits++;Play("note"+story.song[gate%4]);}
            rings[gate++].gameObject.SetActive(false);feedback=.97f;Save();
        }
        DrawFlight();
        if(travel>=179){
            Land();AdventurePrefs.SetInt("skyBest",Mathf.Max(hits,AdventurePrefs.GetInt("skyBest")));AdventurePrefs.Save();
            Finish(stars);
        }
    }
    void DrawFlight(){
        rig.transform.SetPositionAndRotation(new Vector3(x*.35f,102.15f,-7),Quaternion.Euler(10,0,bank*.095f));
        comet.position=sky.position+new Vector3(x,.09f*Mathf.Sin(travel),0);comet.rotation=Quaternion.Euler(0,0,bank);
        for(int i=0;i<8;i++)blocks[i].localPosition=Vector3.forward*(Mathf.Repeat(i*9-travel,72)-10);
        for(int i=gate;i<9;i++)rings[i].localPosition=new Vector3(lanes[i],0,21+18*i-travel);
        for(int i=0;i<30;i++){
            float d=i/3*.28f;
            tails[i].localPosition=new Vector3(x+(i%3-1)*(.14f+d*.063f)+bank*d*.021f,-.31f+.046f*Mathf.Sin(travel-d*3+i%3)-.14f*d,.06f-d);
        }
        for(int j=0;j<sparks.Length;j++){
            float a=j*2.4f,d=1-feedback;
            sparks[j].gameObject.SetActive(feedback>0&&gate>0&&scored);
            if(feedback>0&&gate>0){
                sparks[j].localPosition=new Vector3(lanes[gate-1]+Mathf.Cos(a)*d*3,Mathf.Sin(a)*d*2+d-d*d,1+d);
                sparks[j].localRotation=Quaternion.Euler(0,0,j*30+360*d);
                sparks[j].localScale=Vector3.one*feedback*1.6f;
            }
        }
        int left=0;for(int i=0;i<4;i++)left+=(backup>>i)&1;
        score.text="RINGS   "+hits+" / 9    /    SAVES   "+left+"    /    A D   steer     ESC   pause";
        if(feedback<=0)caption.text=gate>=9?"Kingston: Spotlight on! Bring it home, Emma!":gate<3?"Eleanor: Hear that? Each ring plays our song!":gate<6?"Mosley: My mirrors are lighting the red rings!":"Kingston: Follow my blue lights to the courtyard!";
    }
    void Land(){
        sky.gameObject.SetActive(false);comet.rotation=Quaternion.identity;camVelocity=Vector3.zero;
        rig.transform.SetPositionAndRotation(hero.position+new Vector3(0,2.82f,-5.9f),Quaternion.Euler(16,0,0));
    }
}
