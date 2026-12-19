using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public sealed class CometUI {
    public readonly RectTransform root;
    readonly Font font;
    public static Color Dye(string hex){ColorUtility.TryParseHtmlString(hex,out var c);return c;}
    public CometUI() {
        var holder=new GameObject("Emma's journal",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        root=holder.GetComponent<RectTransform>();holder.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scale=holder.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1600,900);scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if(!EventSystem.current)new GameObject("Input",typeof(EventSystem),typeof(InputSystemUIInputModule));
    }
    public void Clear(){for(int i=root.childCount-1;i>=0;i--){var g=root.GetChild(i).gameObject;g.SetActive(false);UnityEngine.Object.Destroy(g);}}
    public RectTransform Rect(string name,float x,float y,float w,float h){
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(root,false);
        r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,-y);return r;
    }
    public Image Panel(float x,float y,float w,float h,string color){
        var im=Rect("Paper",x,y,w,h).gameObject.AddComponent<Image>();im.color=Dye(color);im.raycastTarget=false;return im;
    }
    public Text Label(string text,float x,float y,float w,float h,int size,string color="#FFF8DC"){
        var l=Rect("Label",x,y,w,h).gameObject.AddComponent<Text>();l.font=font;l.text=text;l.color=Dye(color);
        l.fontSize=size;l.fontStyle=FontStyle.Bold;l.alignment=TextAnchor.MiddleCenter;l.raycastTarget=false;
        l.resizeTextForBestFit=true;l.resizeTextMinSize=13;l.resizeTextMaxSize=size;return l;
    }
    public Button Button(string title,float x,float y,float w,Action click,bool gold=true){
        Panel(x,y+6,w,65,gold?"#B56C29":"#081F30");var face=Panel(x,y,w,65,gold?"#FFCF5A":"#16566A");
        face.raycastTarget=true;var b=face.gameObject.AddComponent<Button>();b.targetGraphic=face;
        var colors=b.colors;colors.highlightedColor=new Color(1.14f,1.14f,1.12f);colors.pressedColor=new Color(.87f,.81f,.75f);b.colors=colors;
        b.navigation=new Navigation{mode=Navigation.Mode.None};b.onClick.AddListener(()=>{EventSystem.current.SetSelectedGameObject(null);click();});
        Label(title,x,y,w-18,54,27,gold?"#132F49":"#FFF8DD");return b;
    }
    public void Cover(){
        Panel(0,0,4000,3000,"#0B1B36");
        Panel(0,-160,4000,468,"#102D4A");
        for(int i=0;i<64;i++){
            int x=i*347%1560-780,y=i*149%826-413;
            if(Mathf.Abs(x)<630 && y>-370 && y<365)continue;
            int r=3+i%6;
            Panel(x,y,r,r,i%3==0?"#FFD764":"#79DDDE").rectTransform.localRotation=Quaternion.Euler(0,0,45);
        }
        Label("EMMA AND THE",-194,-259,818,78,49,"#76E7DF");
        Label("Runaway Comet",-194,-153,847,150,102,"#FFDA64");
        Label("Five adventures   /   One unforgettable school day",-194,-38,814,62,29);
        var splash=Rect("Title",433,-158,392,392).gameObject.AddComponent<RawImage>();splash.texture=Resources.Load<Texture2D>("cover");splash.raycastTarget=false;
    }
    public void Card(string title,string detail){
        Panel(0,0,4000,3000,"#102A4166");Panel(0,5,1034,438,"#C78B3D");Panel(0,0,1024,428,"#FFF8E4");
        Label(title,0,-146,958,66,46,"#123451");Label(detail,0,-27,914,151,31,"#274967");
    }
}
