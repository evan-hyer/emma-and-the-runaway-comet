using UnityEngine;

public partial class EmmaAdventure {
    const string Slot="comet.checkpoint.v1";
    [System.Serializable] sealed class Bookmark {
        public int version=1,chapter,player,caught,repairs,step,gate,hits,backup,streak;
        public int[] mirrors;
        public float px,pz,side,arc,travel,x;
        public bool stars;
        public string scene;
    }
    Bookmark book;
    float lastWrite;
    bool started;
    bool HasSave=>book!=null||story.done>0||story.stars!=0||crew!=0||returned;
    void ReadBook(){
        if(!AdventurePrefs.HasKey(Slot))return;
        try{
            var b=JsonUtility.FromJson<Bookmark>(AdventurePrefs.GetString(Slot));
            if(b==null||b.version!=1||b.chapter<0||b.chapter>7||b.player<0||b.player>2||
                b.gate<0||b.gate>9||b.repairs<0||b.repairs>3||b.caught<0||b.caught>5)return;
            book=b;
        }catch(System.ArgumentException){book=null;}
    }
    void WriteBook(){
        if(!started||mode=="title")return;
        var pos=InChapter?returnPoint:hero.position;
        book=new Bookmark{px=pos.x,pz=pos.z,chapter=chapter,player=player,caught=caught,repairs=repairs,
            arc=arc,side=side,step=story.step,mirrors=(int[])story.mirrors.Clone(),gate=gate,hits=hits,
            travel=travel,x=x,backup=backup,streak=streak,stars=stars,
            scene=InChapter?"mission":mode=="flight"||mode=="airPause"?"flight":mode=="end"?"end":
                mode=="puzzle"||mode=="demo"||mode=="puzzlePause"?"puzzle":mode=="brief"?"brief":"walk"};
        AdventurePrefs.SetString(Slot,JsonUtility.ToJson(book));lastWrite=clock;
    }
    void OnApplicationQuit(){if(started&&mode!="title")Save();}
    void OnApplicationFocus(bool focused){if(!focused&&started&&mode!="title")Save();}
    void SaveTitle(){
        Save();
        if(InChapter)PackStage();
        if(mode=="airPause")Land();
        if(mode=="end")LeaveEnd();
        Title();
    }
    void ResumeBook(){
        var b=book;started=true;
        hero.position=b==null?new Vector3(14*story.done-1,0,-2):
            new Vector3(Mathf.Clamp(b.px,-5.8f,Mathf.Min(47,story.done*14+6)),0,Mathf.Clamp(b.pz,-3.8f,1.55f));
        hero.rotation=Quaternion.Euler(0,-30,0);camVelocity=Vector3.zero;
        rig.transform.SetPositionAndRotation(hero.position+new Vector3(0,3.1f,-6.1f),Quaternion.Euler(17,0,0));
        Play("find");Walk();
        if(b==null){Save();return;}
        chapter=b.chapter;player=b.player;caught=b.caught;repairs=b.repairs;side=b.side;arc=b.arc;stars=b.stars;hits=b.hits;
        if(InChapter){OpenStage();if(ActionBeat)StagePause();return;}
        if(b.scene=="end"){Finish(stars);return;}
        if(b.scene=="brief"){Brief(stars);return;}
        if(b.scene=="flight"){
            Launch();travel=b.travel;x=b.x;gate=b.gate;hits=b.hits;backup=b.backup;streak=b.streak;
            for(int i=0;i<gate;i++)rings[i].gameObject.SetActive(false);
            DrawFlight();PauseAir();return;
        }
        if(b.scene=="puzzle"&&story.done<3){
            selected=story.done;story.step=Mathf.Clamp(b.step,0,story.done==1?3:2);
            if(b.mirrors!=null&&b.mirrors.Length==3)story.mirrors=b.mirrors;
            ResumePuzzle();
        }
    }
    void ResumePuzzle(){
        Puzzle(story.step>0?"You have "+story.step+" right. What comes next?":"");
    }
    void PausePuzzle(){
        Set("puzzlePause");Save();ui.Card("Puzzle saved","Your place in the puzzle is safe. You can come back from the title screen.");
        ui.Button("Resume",-285,125,246,ResumePuzzle);ui.Button("Save & Title",0,125,265,SaveTitle);
        ui.Button("Go back",285,125,246,Walk,false);advance=ResumePuzzle;
    }
    void PauseAir(){
        Set("airPause");Save();ui.Card("Flight saved","Steer left or right through the rings. Continue from this spot whenever you like.");
        ui.Button("Resume",-290,123,248,AirHUD);ui.Button("Save & Title",0,123,265,SaveTitle);
        ui.Button("Land",290,123,248,()=>{Land();Walk();Save();},false);
    }
}
