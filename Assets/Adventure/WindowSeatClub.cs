using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class EmmaAdventure {
    const string RideSlot="windowSeatSave1";
    bool BusUnlocked=>AdventurePrefs.GetInt("windowSeatUnlocked")==1||AdventurePrefs.HasKey("skyBest")||book?.scene=="end";
    bool RidePending=>BusUnlocked&&AdventurePrefs.HasKey(RideSlot)&&AdventurePrefs.GetInt("windowSeatActive")==1;
    [System.Serializable] sealed class RideData {
        public int beat,step;
        public float walk,miles;
        public bool help;
    }
    RideData ride;
    readonly string[] riders={"Emma","Elijah","Mosley","Evelyn","Nora","Pierre","Miss Peters","Officer Gossett"};
    readonly string[] pictures={"Red barn","Blue tower","Windmill"};
    readonly int[] taps={0,2,1},cards={2,0,1};
    readonly int[] voices={6,7,7,1,1,2,2,5,0,4,5,3,3,4,4,4,1,5,0,0};
    int Beat=>ride.beat;
    bool Inside=>Beat>=3&&Beat<=17;
    bool Snap=>Beat==6||Beat==12||Beat==14;
    int ViewIndex=>Beat<=6?0:Beat<=12?1:2;
    float PassingX=>Mathf.Repeat(ride.miles,22)-11;
    float rideAge;bool autoWalk;
    Text rideHint;
    Transform journey,schoolStop,cabin,porch,pin,signStar;
    readonly Transform[] landmarks=new Transform[3],roadside=new Transform[14];
    readonly Cast3[] passengers=new Cast3[8];
    void SaveRide(){
        AdventurePrefs.SetString(RideSlot,JsonUtility.ToJson(ride));AdventurePrefs.SetInt("windowSeatActive",1);
        if(Beat==19){AdventurePrefs.SetInt("homeSafe",1);AdventurePrefs.SetInt("festivalMax",FestivalMax);}
        AdventurePrefs.Save();lastWrite=clock;
    }
    void StartRide(){
        if(FestivalMax>=3)AdventurePrefs.SetInt("festivalMax",FestivalMax);
        if(AdventurePrefs.HasKey(RideSlot)&&AdventurePrefs.GetInt("homeSafe")==0&&mode!="ride"){ResumeRide();return;}
        AdventurePrefs.SetInt("homeSafe",0);ride=new RideData();OpenRide();
    }
    void ResumeRide(){
        try{ride=JsonUtility.FromJson<RideData>(AdventurePrefs.GetString(RideSlot));}catch(System.ArgumentException){ride=null;}
        if(ride==null||ride.beat<0||ride.beat>19||ride.step<0||ride.step>2)ride=new RideData();
        OpenRide();
    }
    void OpenRide(){
        AdventurePrefs.SetInt("lastChapter",2);
        started=true;if(!journey)MakeJourney();journey.gameObject.SetActive(true);
        ShowRide();
    }
    void RideTitle(){
        SaveRide();journey.gameObject.SetActive(false);Title();
    }
    void RideNext(){
        if(Beat>=19)return;
        ride.beat++;ride.step=0;ride.walk=0;
        if(Snap)ride.miles=0;
        Play(Beat==19?"win":Beat==3||Beat==18?"find":"tap");ShowRide();
    }
    void RideLine(string line,string next="Next"){
        ui.Panel(0,286,1260,219,"#102B46F7");
        ui.Label(riders[voices[Beat]],-148,217,890,48,33,"#FFDA69");
        ui.Label(line,-142,302,915,116,28);ui.Button(next,464,297,255,RideNext);advance=RideNext;
    }
    void RideBar(string line){
        ui.Panel(0,339,1230,105,"#102B46F5");rideHint=ui.Label(line,0,339,1196,90,28);
    }
    void ShowRide(){
        Set("ride");rideAge=0;autoWalk=false;rideHint=null;
        schoolStop.gameObject.SetActive(Beat<=2);cabin.gameObject.SetActive(Inside);porch.gameObject.SetActive(Beat>=18);
        ui.Panel(0,-350,1180,82,"#102B46F5");
        string where=Beat<=2?"Maple Grove Elementary":Beat>=18?"Emma's house":"The Window Seat Club";
        int n=Beat<7?0:Beat<13?1:Beat<15?2:3;
        ui.Label(Beat==19?"LEVEL 2 COMPLETE     /     Home sweet home!":"LEVEL 2     /     "+where+"           Postcard   "+n+" / 3",0,-350,1150,68,31,"#FFDB72");
        if(Beat!=19)ui.Button("Pause",660,-350,129,RidePause,false);
        switch(Beat){
            case 0:RideLine("One last art challenge, Emma. Can you draw the SOUND of going home? Take this blank postcard. Three pictures, one bus ride. See you tomorrow!","Let's go!");break;
            case 1:case 18:RideBar("");
                rideHint.rectTransform.anchoredPosition=new Vector2(-125,-339);rideHint.rectTransform.sizeDelta=new Vector2(933,90);
                ui.Button("Walk  >",466,339,225,()=>{if(ride.walk>=5.5f)TryDoor();else autoWalk=true;});break;
            case 2:RideLine("All clear, Emma. The bus is stopped. Use the handrail and find a seat. Elijah's been saving you a spot!","Board bus");break;
            case 3:RideLine("Hey, best friend! Welcome to the Window Seat Club. Hear those wheels? Thump, ding, tap. Play it back and we'll have our first clue.","Play along");break;
            case 4:case 15:
                ui.Panel(0,293,1230,228,"#102B46F7");
                rideHint=ui.Label("",0,237,1190,92,27);PromptRide();
                for(int i=0;i<3;i++){
                    int j=i;string word=Beat==4?new[]{"Thump","Tap","Ding"}[i]:pictures[cards[i]];
                    ui.Button((i+1)+"   "+word,(i-1)*256-(Beat==4?115:0),335,238,()=>RidePick(j));
                }
                if(Beat==4){ui.Button("Replay",420,335,209,PlayRhythm,false);PlayRhythm();}
                break;
            case 5:RideLine("I hear that thump by the red barn! Watch the middle window. Press Space when the barn passes between the gold stars. I'll draw it.","Look out");break;
            case 6:case 12:case 14:
                RideBar("");rideHint.rectTransform.anchoredPosition=new Vector2(-129,-339);rideHint.rectTransform.sizeDelta=new Vector2(940,88);
                ui.Button("Sketch!",465,339,232,Sketch);break;
            case 7:RideLine("Give me that postcard. I'm taking the middle panel. Boys only in this club. You don't get to draw with us.","Speak up");break;
            case 8:
                ui.Panel(0,280,1260,235,"#102B46F7");ui.Label("Emma   /   Pierre took my drawing. What should I do?",0,224,1210,66,31);
                ui.Button("1   Tell Pierre to stop",-282,321,525,()=>RideChoice(false));
                ui.Button("2   Ask Nora for help",282,321,525,()=>RideChoice(true));break;
            case 9:RideLine(ride.help?"I'm with you, Emma. We're stopped now. Let's tell the driver what happened together. Pierre, give Emma her picture back.":"I heard you tell him to stop, Emma. I'm with you. Pierre, the Window Seat Club is for everybody.");break;
            case 10:RideLine(ride.help?"I heard the driver. Here's your picture back. I shouldn't have grabbed it.":"Okay, Emma. You said stop. Here's the whole postcard back. I was wrong to take it.");break;
            case 11:RideLine("Look at the reflection in the glass. A blue water tower! It looks like a giant drum on legs. Let's draw it in the middle.","Find it");break;
            case 13:RideLine("One panel left! The yellow windmill makes a swish like the bus doors. Catch it when it spins past.","Find it");break;
            case 16:RideLine("The barn, the tower, the windmill! Thump, ding, tap. It's our wheels crossing the bridge. You drew the SOUND of going home!");break;
            case 17:RideLine("I'm sorry I left you out, Emma. May I sign the back with everyone else? Hey, that's your stop. The bus has stopped!","Step off");break;
            case 19:
                ui.Panel(0,280,1270,244,"#102B46F7");
                ui.Label("Emma's postcard     /     Thump, ding, tap. That's the sound of all of us.",0,209,1190,64,29,"#FFE09B");
                ui.Label("Red barn        +        Blue water tower        +        Yellow windmill",0,264,1140,51,24);
                ui.Button("Ride again",-475,346,238,StartRide,false);ui.Button("Level 3   /   Firefly Choir",-120,346,425,()=>{RideTitle();EnterFestival(3);});ui.Button("Level 1",215,346,190,ReturnToSchool,false);
                ui.Button("Save & Title",471,346,264,RideTitle,false);break;
        }
        PoseRide(false);SaveRide();
    }
    void ReturnToSchool(){
        if(journey)journey.gameObject.SetActive(false);AdventurePrefs.SetInt("windowSeatActive",0);AdventurePrefs.Save();Begin();
    }
    void PromptRide(){
        rideHint.text=Beat==4?"Elijah's rhythm     /     Thump, Ding, Tap      "+ride.step+" / 3":
            "Nora   /   The folds came apart! Pick the pictures in travel order.     "+ride.step+" / 3";
    }
    void PlayRhythm(){StopAllCoroutines();StartCoroutine(BusSong());}
    System.Collections.IEnumerator BusSong(){
        foreach(int i in taps){
            Play("note"+i);rideHint.text="Listen      /      "+new[]{"THUMP","TAP","DING"}[i];
            yield return new WaitForSeconds(.58f);
        }
        PromptRide();
    }
    void RidePick(int j){
        StopAllCoroutines();Play("note"+j);
        bool correct=Beat==4?taps[ride.step]==j:cards[j]==ride.step;
        if(!correct){rideHint.text="Try again. Next is "+(Beat==4?new[]{"Thump","Ding","Tap"}[ride.step]:pictures[ride.step])+".";return;}
        if(++ride.step==3){RideNext();return;}PromptRide();SaveRide();
    }
    void RideChoice(bool help){ride.help=help;RideNext();}
    void Sketch(){
        if(!Snap)return;
        if(Mathf.Abs(PassingX)<=2.2f){RideNext();Play("find");}
        else{Play("tap");rideAge=-.8f;}
    }
    void RidePause(){
        SaveRide();Set("ridePause");ui.Card("Bus ride saved","Your spot and your postcard are saved on this PC. Pick Continue bus ride from the title screen to come back.");
        ui.Button("Resume",-157,123,270,ShowRide);ui.Button("Save & Title",157,123,270,RideTitle,false);
    }
    void TryDoor(){if((Beat==1||Beat==18)&&ride.walk>=5.5f)RideNext();}
    void RideUpdate(Keyboard k){
        bool go=k.spaceKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame;
        if(mode=="ridePause"){if(go||k.escapeKey.wasPressedThisFrame)ShowRide();return;}
        if(k.escapeKey.wasPressedThisFrame){RidePause();return;}
        bool moving=false;rideAge+=Time.deltaTime;
        int j=k.digit1Key.wasPressedThisFrame?0:k.digit2Key.wasPressedThisFrame?1:k.digit3Key.wasPressedThisFrame?2:-1;
        if(Beat==1||Beat==18){
            float prev=ride.walk;
            int d=(k.rightArrowKey.isPressed||k.dKey.isPressed?1:0)-(k.leftArrowKey.isPressed||k.aKey.isPressed?1:0);
            if(d!=0)autoWalk=false;else if(autoWalk)d=1;
            ride.walk=Mathf.Clamp(prev+d*Time.deltaTime*2.25f,0,6);
            moving=ride.walk!=prev;
            if(autoWalk&&ride.walk>=6){TryDoor();return;}
            if(moving&&clock>nextStep){Play("tap");nextStep=clock+.28f;}
            if(go){TryDoor();return;}
        }else if(Beat==4||Beat==15){if(j>=0){RidePick(j);return;}}
        else if(Beat==8){if(j==0||j==1){RideChoice(j==1);return;}}
        else if(Snap){ride.miles+=Time.deltaTime*3.25f;if(go){Sketch();return;}}
        else if(go&&advance!=null){advance();return;}
        if(clock-lastWrite>4)SaveRide();
        PoseRide(moving);
    }
}
