using UnityEngine;

// Save 1 keeps the original key names. Only sound preferences are shared.
internal static class AdventurePrefs {
    const string ActiveKey="comet.activeSave", CountKey="comet.saveCount";
    public static int Count=>Mathf.Max(1,PlayerPrefs.GetInt(CountKey,1));
    public static int Active=>Mathf.Clamp(PlayerPrefs.GetInt(ActiveKey,1),1,Count);
    static string Key(string name,int id)=>id==1||name=="quiet"?name:"comet.save."+id+"."+name;
    public static void Select(int id){
        if(id<1||id>Count+1)return;
        if(id>Count)PlayerPrefs.SetInt(CountKey,id);
        PlayerPrefs.SetInt(ActiveKey,id);
        Save();
    }
    public static int Read(int id,string name)=>PlayerPrefs.GetInt(Key(name,id));
    public static int GetInt(string name)=>Read(Active,name);
    public static void SetInt(string name,int value)=>PlayerPrefs.SetInt(Key(name,Active),value);
    public static bool HasKey(string name)=>PlayerPrefs.HasKey(Key(name,Active));
    public static string GetString(string name)=>PlayerPrefs.GetString(Key(name,Active));
    public static void SetString(string name,string value)=>PlayerPrefs.SetString(Key(name,Active),value);
    public static void Save()=>PlayerPrefs.Save();
}

public partial class EmmaAdventure {
    void LoadAdventure(int id,bool fresh){
        started=false;
        AdventurePrefs.Select(id);
        book=null;ride=null;fest=null;
        chapter=player=caught=repairs=gate=hits=streak=backup=0;
        side=arc=travel=x=bank=0;stars=false;
        crew=AdventurePrefs.GetInt("crew")&15;
        returned=AdventurePrefs.GetInt("signReturned")==1;
        story.done=Mathf.Clamp(AdventurePrefs.GetInt("ribbons"),0,3);
        story.stars=AdventurePrefs.GetInt("stars");story.ResetPuzzle();
        ReadBook();
        if(fresh)Begin();else Title();
    }
}
