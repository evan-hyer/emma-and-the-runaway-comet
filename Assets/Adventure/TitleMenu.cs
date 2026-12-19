using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public partial class EmmaAdventure {
    readonly List<Button> options=new();
    readonly List<Text> captions=new();
    readonly string[] titles={"The Runaway Comet","The Window Seat Club","Firefly Choir","Moonlit Millpond","Windmill Night"};
    int focus;
    Action back;
    Sprite pill;
    Text displayCaption;
    bool lastFullscreen;
    string DisplayLabel=>Screen.fullScreen?"Windowed":"Fullscreen";
    void InitDisplay(){
        lastFullscreen=Screen.fullScreen;
        if(!Application.isEditor){
            bool desired=PlayerPrefs.GetInt("comet.fullscreen",1)==1;
            if(desired!=lastFullscreen)SetDisplay(desired);
        }
    }
    void ToggleDisplay()=>SetDisplay(!Screen.fullScreen);
    void SetDisplay(bool full){
        if(Application.isEditor)return;
        int w=Display.main.systemWidth,h=Display.main.systemHeight;
        if(full)Screen.SetResolution(w,h,FullScreenMode.FullScreenWindow);
        else{
            float scale=Mathf.Min(1f,w*.85f/1280f,h*.85f/720f);
            Screen.SetResolution(Mathf.RoundToInt(1280*scale),Mathf.RoundToInt(720*scale),FullScreenMode.Windowed);
        }
    }
    void LateUpdate(){
        if(Application.isEditor||lastFullscreen==Screen.fullScreen)return;
        lastFullscreen=Screen.fullScreen;
        PlayerPrefs.SetInt("comet.fullscreen",lastFullscreen?1:0);PlayerPrefs.Save();
        if(displayCaption)displayCaption.text=DisplayLabel;
    }
    Image Round(float x,float y,float w,float h,string color){
        if(!pill){
            var tex=new Texture2D(64,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<64;i++)for(int j=0;j<64;j++){
                float a=Mathf.Clamp01(32-Vector2.Distance(new Vector2(i,j),new Vector2(31.5f,31.5f)));
                tex.SetPixel(i,j,new Color(1,1,1,a));
            }
            tex.Apply();pill=Sprite.Create(tex,new Rect(0,0,64,64),Vector2.one*.5f,100,0,SpriteMeshType.FullRect,new Vector4(31,31,31,31));
        }
        var im=ui.Panel(x,y,w,h,color);im.sprite=pill;im.type=Image.Type.Sliced;return im;
    }
    void MenuPage(string heading=null){
        Set("title");started=false;focus=0;options.Clear();captions.Clear();ui.Cover();
        back=heading==null?QuitMenu:Title;
        if(heading==null)return;
        ui.Panel(0,0,6000,4000,"#051731BD");
        Round(0,6,900,754,"#04152ACC");Round(0,0,900,754,"#0A2944");
        ui.Label(heading,0,-286,820,85,54,"#FFDB78");
        ui.Panel(0,-221,700,3,"#34718A");
    }
    void Option(string label,float x,float y,float w,Action action,int size=30,float h=74){
        Round(x,y+5,w,h,"#03182EDB");
        var face=Round(x,y,w,h,"#134661");face.raycastTarget=true;
        var b=face.gameObject.AddComponent<Button>();b.targetGraphic=face;b.transition=Selectable.Transition.None;
        b.navigation=new Navigation{mode=Navigation.Mode.None};
        b.onClick.AddListener(()=>{Play("tap");action();});
        var caption=ui.Label(label,x,y,w-32,h-8,size);
        options.Add(b);captions.Add(caption);
        PaintOption(options.Count-1);
    }
    void PaintOption(int i){
        bool hot=i==focus;
        options[i].image.color=CometUI.Dye(hot?"#FFD15A":"#103951F7");
        captions[i].color=CometUI.Dye(hot?"#102A42":"#F5FBFF");
    }
    void FocusOption(int i){
        int old=focus;focus=(i+options.Count)%options.Count;
        if(old==focus)return;
        PaintOption(old);PaintOption(focus);Play("tap");
    }
    void TitleInput(Keyboard k){
        if(options.Count==0)return;
        if(k.escapeKey.wasPressedThisFrame){back();return;}
        var mouse=Mouse.current;
        if(mouse!=null&&mouse.delta.ReadValue().sqrMagnitude>0)
            for(int i=0;i<options.Count;i++)
                if(RectTransformUtility.RectangleContainsScreenPoint(options[i].image.rectTransform,mouse.position.ReadValue())){FocusOption(i);break;}
        if(k.downArrowKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame||k.sKey.wasPressedThisFrame||k.tabKey.wasPressedThisFrame)FocusOption(focus+1);
        if(k.upArrowKey.wasPressedThisFrame||k.leftArrowKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame)FocusOption(focus-1);
        if(k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame)options[focus].onClick.Invoke();
    }
    int CurrentLevel{
        get{
            int n=AdventurePrefs.GetInt("lastChapter");
            if(n>=3&&n<=FestivalMax)return n;
            if(n==1)return 1;
            if(n==2&&BusUnlocked)return 2;
            if(FestivalLast>=3)return FestivalLast;
            return RidePending?2:1;
        }
    }
    void OpenLevel(int n){
        if(n>=3)EnterFestival(n);
        else if(n==2){if(AdventurePrefs.HasKey(RideSlot))ResumeRide();else StartRide();}
        else ReturnToSchool();
    }
    void Title(){
        MenuPage();
        int n=CurrentLevel;
        bool saved=HasSave||BusUnlocked||FestivalMax>=3;
        Round(-400,151,676,53,"#06253AE8");
        ui.Label("SAVE "+AdventurePrefs.Active+"     /     LEVEL "+n+"     /     "+titles[n-1].ToUpperInvariant(),-400,151,649,45,23,"#9CF6E6");
        Option(saved?"Continue":"Play",-400,226,676,()=>OpenLevel(n),42,82);
        Option("New Game",-632,315,212,()=>{if(saved)NewAdventure();else Begin();},28);
        Option("Chapters",-400,315,212,Chapters,28);
        Option("Saves",-168,315,212,()=>ChooseSave(AdventurePrefs.Active),28);
        Option(mute?"Sound off":"Sound on",-632,394,212,()=>{
            mute=!mute;music.mute=fx.mute=mute;AdventurePrefs.SetInt("quiet",mute?1:0);AdventurePrefs.Save();
            captions[4].text=mute?"Sound off":"Sound on";
        },24,60);
        Option("Quit",-400,394,212,QuitMenu,24,60);
        Option(DisplayLabel,-168,394,212,ToggleDisplay,24,60);
        displayCaption=captions[6];
    }
    void Chapters(){
        MenuPage("Select a chapter");
        for(int n=1;n<=5;n++){
            int id=n;float y=-155+(n-1)*94;
            if(n==1||n==2&&BusUnlocked||n>=3&&n<=FestivalMax)
                Option(n+"    "+titles[n-1],0,y,720,()=>OpenLevel(id));
            else {Round(0,y,720,72,"#10233B");ui.Label(n+"    "+titles[n-1]+"     /     Finish level "+(n-1),0,y,678,60,25,"#AABFD1");}
        }
        Option("Back",0,304,260,Title,26,65);
    }
    void NewAdventure(){
        MenuPage("Start from the beginning?");
        ui.Label("Your progress in Save "+AdventurePrefs.Active+" will stay safe.\nStart in Emma's classroom with a new save.\nYou can switch back anytime under Saves.",0,-67,795,255,33);
        Option("Start new game",0,123,550,()=>LoadAdventure(AdventurePrefs.Count+1,true));
        Option("Back",0,231,320,Title);
    }
    void ChooseSave(int id){
        MenuPage("Your adventures");
        int count=AdventurePrefs.Count;
        int Read(string key)=>AdventurePrefs.Read(id,key);
        string progress=Read("lit5")==1?"All five adventures complete":Read("festivalMax")>=3?"Level "+Read("festivalMax")+" unlocked":
            Read("windowSeatUnlocked")==1||Read("windowSeatActive")==1?"Bus ride unlocked":"Level 1   /   "+Read("ribbons")+" of 3 ribbons";
        ui.Label("Save "+id+" of "+count+(id==AdventurePrefs.Active?"   /   Current":""),0,-135,760,86,40,"#97EEE4");
        ui.Label(progress,0,-45,765,77,32);
        if(count>1){
            Option("Use save "+id,0,83,350,()=>LoadAdventure(id,false));
            Option("Previous",-302,83,212,()=>ChooseSave(id==1?count:id-1),26);
            Option("Next",302,83,212,()=>ChooseSave(id==count?1:id+1),26);
        }else ui.Label("Choose New Game to start another adventure.",0,75,774,85,29);
        Option("Back",0,241,270,Title);
    }
    void QuitMenu(){
        MenuPage("Leave the game?");
        ui.Label("Your adventure will be here when you return.",0,-58,780,165,32);
        Option("Keep playing",0,104,474,Title);
        Option("Quit to desktop",0,213,474,()=>Application.Quit());
    }
}
