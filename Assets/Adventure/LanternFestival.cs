using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class EmmaAdventure {
    [System.Serializable] sealed class FestivalData {
        public int phase,round,answer,cell,moves,rescued;
        public float wind;
        public bool calm;
    }
    FestivalData fest;
    int level;
    int FestivalMax=>Mathf.Clamp(Mathf.Max(AdventurePrefs.GetInt("festivalMax"),AdventurePrefs.GetInt("homeSafe")==1?3:0),0,5);
    int FestivalLast=>Mathf.Clamp(AdventurePrefs.GetInt("festivalLast"),0,FestivalMax);
    string FestivalSlot=>"lanternSave"+level;
    readonly string[] episodes={"Firefly Choir","Moonlit Millpond","Windmill Night"};
    readonly string[] prologues={
        "Elijah   /   Your postcard just unfolded into a whole garden! The wind blew the festival song away. Listen to the fireflies and play the five mushroom bells.",
        "Evelyn   /   Our postcard folded itself into a boat! Bring the barn lantern to the gold star. Mosley says the boat glides until a rock or a bank stops it.",
        "Nora   /   The lanterns are almost ready. Pierre is tying them down. Cross three bridges between gusts, then play the song that lights up the windmill!"};
    readonly string[] endings={
        "The barn lantern blinks in time with Elijah's song. A blue tower rises from the next fold of the postcard.",
        "The tower lights up! Mosley turns the wheel and a path of lanterns appears across the water.",
        "Pierre saved a light for everyone. Emma unfolds her postcard one last time. All five adventures fit inside, and every friend has signed the back."};
    readonly int[][] tunes={new[]{0,2,1},new[]{3,1,4,2},new[]{2,0,4,1,3},new[]{0,2,1,4,3,0}};
    readonly int[][] stones={new[]{3,20,12,6,1},new[]{17,9,16,12,14,2,5},new[]{1,3,9,22,8,19}};
    readonly int[] delta={-1,5,-5,1};
    readonly string[] directions={"Left","Up","Down","Right"};
    readonly string[] bellColors={"#FF7965","#FFCF47","#42E0B5","#51AEFF","#D99AFF"};
    int[] Phrase=>tunes[level==5?3:fest.round];
    bool Musical=>level==3||fest.phase==2;
    Text info,progress;
    float flashUntil,noticeUntil,glide;
    int ringing=-1;
    Vector3 fromCell;
    bool demoing;
    void FestivalMap(){
        if(festivalRoot)festivalRoot.gameObject.SetActive(false);
        Set("festivalMap");ui.Cover();ui.Panel(0,0,3400,2200,"#0D163DDC");
        ui.Label("The Lantern Festival",0,-258,1150,90,61,"#FFD566");
        ui.Label("Choose an adventure. Each level keeps its own save.",0,-174,1100,60,28);
        for(int i=3;i<=5;i++){
            int n=i;float y=-62+(i-3)*101;
            if(i<=FestivalMax)ui.Button(i+"     "+episodes[i-3]+(AdventurePrefs.GetInt("lit"+i)==1?"     /     Complete":AdventurePrefs.HasKey("lanternSave"+i)?"     /     Resume":""),0,y,720,()=>EnterFestival(n),i==FestivalLast||FestivalLast==0&&i==3);
            else{ui.Panel(0,y,720,64,"#243952");ui.Label(i+"     "+episodes[i-3]+"     /     Finish level "+(i-1),0,y,696,60,26,"#B9C7DA");}
        }
        ui.Button("Title",0,284,231,Title,false);
    }
    void EnterFestival(int n,bool fresh=false){
        if(n<3||n>FestivalMax)return;
        AdventurePrefs.SetInt("lastChapter",n);level=n;started=true;fest=null;
        if(!fresh&&AdventurePrefs.HasKey(FestivalSlot)){
            try{fest=JsonUtility.FromJson<FestivalData>(AdventurePrefs.GetString(FestivalSlot));}catch(System.ArgumentException){}
        }
        if(fest==null||fest.round<0||fest.round>2||fest.cell<0||fest.cell>24||fest.phase<0||fest.phase>3||
            fest.phase==2&&level!=5||fest.answer<0||fest.answer>=Phrase.Length)fest=new FestivalData();
        if(!festivalRoot)BuildFestival();
        festivalRoot.gameObject.SetActive(true);FestivalScreen();
    }
    void SaveFestival(){
        AdventurePrefs.SetInt("festivalMax",Mathf.Max(level,FestivalMax));AdventurePrefs.SetInt("festivalLast",level);
        AdventurePrefs.SetString(FestivalSlot,JsonUtility.ToJson(fest));AdventurePrefs.Save();lastWrite=clock;
    }
    void FestivalTitle(){SaveFestival();festivalRoot.gameObject.SetActive(false);Title();}
    void FestivalPause(){
        Set("festivalPause");SaveFestival();ui.Card("Progress saved",episodes[level-3]+" is saved on this PC. Pick Levels 3 - 5 on the title screen to return.");
        ui.Button("Resume",-294,122,265,FestivalScreen);ui.Button("Levels",0,122,252,FestivalMap,false);
        ui.Button("Save & Title",294,122,267,FestivalTitle,false);
    }
    void FestivalScreen(){
        Set("festival");noticeUntil=flashUntil=glide=0;ringing=-1;demoing=false;info=progress=null;
        fx.pitch=1;
        bool won=fest.phase==3;
        ui.Panel(-47,-351,1118,80,"#101F43F7");
        progress=ui.Label("",-47,-351,1096,70,32,"#FFDC76");
        ui.Button("Pause",604,-351,155,FestivalPause,false);
        if(fest.phase==0||won){
            ui.Panel(0,283,1250,233,"#102247F7");
            ui.Label(won?(level==5?"All five adventures complete!":"Level "+level+" complete"):episodes[level-3],0,202,1190,53,35,"#FFDC76");
            ui.Label(won?endings[level-3]:prologues[level-3],0,271,1160,92,27);
            if(won){
                advance=level==5?(System.Action)FestivalMap:()=>EnterFestival(level+1);
                ui.Button("Replay",-351,356,245,()=>EnterFestival(level,true),false);
                ui.Button(level==5?"Festival menu":"Level "+(level+1),0,356,360,advance);
                ui.Button("Save & Title",351,356,278,FestivalTitle,false);
            }else{
                advance=()=>{fest.phase=1;FestivalScreen();};
                ui.Button("Let's go!",0,355,300,advance);
            }
        }else{
            ui.Panel(0,315,1340,149,"#102247F7");info=ui.Label("",0,278,1305,65,26);
            if(Musical){
                for(int i=0;i<5;i++){int j=i;ui.Button((i+1).ToString(),(i-2)*120,351,103,()=>Strike(j)).image.color=CometUI.Dye(bellColors[i]);}
                ui.Button("Listen",-455,351,228,CallSong,false);ui.Button("Hint",455,351,228,SongHint,false);
                CallSong();
            }else{
                for(int i=0;i<4;i++){int j=i;ui.Button(directions[i],(i-1.5f)*165,351,150,()=>FestivalMove(j));}
                if(level==4){ui.Button("Reset",-480,351,210,ResetPond,false);ui.Button("Hint",480,351,210,PondHint,false);}
                else ui.Button(fest.calm?"Normal speed":"Slow gusts",486,351,276,()=>{fest.calm=!fest.calm;FestivalScreen();},false);
            }
        }
        if(fest.phase==1&&level==4)Message(new[]{"Mosley   /   Sail to the gold star. Rocks are your brakes!","Evelyn   /   The reeds have shifted. Try a turn near the bank.","Mosley   /   Last lock! Sometimes you have to sail away from the star."}[fest.round],3.1f);
        if(fest.phase==1&&level==5&&NeedsLight)Message(fest.round==1?"Pierre   /   My lantern blew away! Can you bring it to the star?":"Nora   /   Two lanterns left! Look for the pink light at each corner.",3.4f);
        DrawFestival();SaveFestival();
    }
    void WinFestival(){
        fest.phase=3;fest.answer=0;AdventurePrefs.SetInt("lit"+level,1);AdventurePrefs.SetInt("festivalMax",Mathf.Max(FestivalMax,Mathf.Min(5,level+1)));
        Play("win");FestivalScreen();
    }
    void RoundWon(){
        fest.answer=0;fest.moves=0;fest.cell=0;fest.wind=0;fest.rescued=0;Play("find");
        if(fest.round<2)fest.round++;
        else if(level==5)fest.phase=2;
        else{WinFestival();return;}
        FestivalScreen();
    }
    void Message(string s,float duration=1.5f){info.text=s;noticeUntil=clock+duration;}
    void Ring(int i){ringing=i;flashUntil=clock+.42f;fx.pitch=i==4?1.3f:1;Play("note"+Mathf.Min(i,3));}
    void CallSong(){
        StopAllCoroutines();demoing=true;StartCoroutine(Choir());
    }
    System.Collections.IEnumerator Choir(){
        Message(level==5?"One last song to light every lantern. Watch the bells!":"Watch the fireflies. Then play the same bells.",1);
        yield return new WaitForSeconds(.8f);
        foreach(int i in Phrase){Ring(i);Message("Listen     /     Bell "+(i+1),.63f);yield return new WaitForSeconds(.67f);}
        demoing=false;fx.pitch=1;noticeUntil=0;
    }
    void SongHint(){
        StopAllCoroutines();demoing=false;int i=Phrase[fest.answer];Ring(i);
        Message("Next is bell "+(i+1)+". Your earlier notes still count.",2);
    }
    void Strike(int i){
        if(demoing)return;
        Ring(i);
        if(Phrase[fest.answer]!=i){Message("Try that note again. Listen or ask for a hint.");return;}
        noticeUntil=0;
        if(++fest.answer==Phrase.Length){if(level==5)WinFestival();else RoundWon();return;}SaveFestival();
    }
    int Slide(int start,int dir){
        int pos=start;
        while(pos!=24){
            int next=pos+delta[dir];
            if(next<0||next>24||dir==0&&pos%5==0||dir==3&&pos%5==4||System.Array.IndexOf(stones[fest.round],next)>=0)break;
            pos=next;
        }
        return pos;
    }
    int BestMove(){
        var queue=new Queue<int>();var first=new int[25];queue.Enqueue(fest.cell);first[fest.cell]=5;
        while(queue.Count>0){
            int p=queue.Dequeue();
            for(int i=0;i<4;i++){
                int q=Slide(p,i);if(first[q]!=0)continue;
                first[q]=p==fest.cell?i+1:first[p];if(q==24)return first[q]-1;queue.Enqueue(q);
            }
        }
        return -1;
    }
    void PondHint(){
        int d=BestMove();Message(d<0?"This pocket is blocked. Reset this pond to try again.":"Evelyn suggests going "+directions[d].ToLower()+" next.",2.5f);
    }
    void ResetPond(){fest.cell=fest.moves=0;FestivalScreen();}
    void FestivalMove(int d){
        if(glide>0)return;
        int pos=fest.cell;
        int dest=level==4?Slide(pos,d):pos+delta[d];
        if(dest<0||dest>24||dest==pos||d==0&&pos%5==0||d==3&&pos%5==4){Message("That way is blocked. Try another direction.");return;}
        fromCell=BoardPoint(pos);fest.cell=dest;glide=level==4?.28f:.13f;fest.moves++;noticeUntil=0;Play("tap");
        SaveFestival();
    }
    bool NeedsLight=>level==5&&fest.phase==1&&fest.rescued<fest.round;
    int LightCell=>fest.round==1?15:fest.rescued==0?4:20;
    float GustX(int lane)=>3.55f*Mathf.Sin(fest.wind*(1.02f+lane*.12f+fest.round*.18f)+lane*2.15f);
    void BoardTick(float dt){
        if(level==5)fest.wind+=dt*(fest.calm?.42f:1);
        if(glide>0)glide=Mathf.Max(0,glide-dt);
        if(glide>0)return;
        if(fest.cell==24&&(!NeedsLight||level==4)){RoundWon();return;}
        if(level==5&&NeedsLight&&fest.cell==LightCell){
            fest.rescued++;Play("find");SaveFestival();
            Message(NeedsLight?"One safe! Grab the other lantern.":"Pierre   /   You got it! Now head for the star.",1.6f);
        }
        int row=fest.cell/5;
        if(level==5&&row>=1&&row<=fest.round+1&&Mathf.Abs(GustX(row)-BoardPoint(fest.cell).x)<.65f){
            fest.cell=0;Play("tap");Message("A gust blew you back. Watch the timing or try Slow gusts.",2);SaveFestival();
        }
    }
    void FestivalUpdate(Keyboard k){
        bool go=k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame;
        if(mode=="festivalMap"){if(k.escapeKey.wasPressedThisFrame)Title();return;}
        if(mode=="festivalPause"){if(go||k.escapeKey.wasPressedThisFrame)FestivalScreen();return;}
        if(k.escapeKey.wasPressedThisFrame){FestivalPause();return;}
        if(go&&advance!=null){advance();return;}
        if(fest.phase==1||fest.phase==2){
            if(Musical){
                int i=k.digit1Key.wasPressedThisFrame?0:k.digit2Key.wasPressedThisFrame?1:k.digit3Key.wasPressedThisFrame?2:k.digit4Key.wasPressedThisFrame?3:k.digit5Key.wasPressedThisFrame?4:-1;
                if(i>=0)Strike(i);else if(k.hKey.wasPressedThisFrame)SongHint();else if(k.rKey.wasPressedThisFrame)CallSong();
            }else{
                int d=k.leftArrowKey.wasPressedThisFrame||k.aKey.wasPressedThisFrame?0:k.upArrowKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame?1:k.downArrowKey.wasPressedThisFrame||k.sKey.wasPressedThisFrame?2:k.rightArrowKey.wasPressedThisFrame||k.dKey.wasPressedThisFrame?3:-1;
                if(d>=0)FestivalMove(d);
                if(level==4&&k.hKey.wasPressedThisFrame)PondHint();
                if(level==4&&k.rKey.wasPressedThisFrame)ResetPond();
                BoardTick(Time.deltaTime);
            }
        }
        if(clock-lastWrite>3)SaveFestival();DrawFestival();
    }
}
