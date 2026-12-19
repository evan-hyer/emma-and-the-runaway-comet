using System;
using System.Collections.Generic;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public static partial class Model3 {
    public sealed class Rig {
        public readonly Transform root;
        internal readonly List<Transform> pieces = new List<Transform>();
        internal int cursor;
        public Rig(string label){root=new GameObject(label).transform;}
        public void Paint(Action draw) {
            current=this; cursor=0; draw();
            for(int i=cursor;i<pieces.Count;i++) pieces[i].gameObject.SetActive(false);
            current=null;
        }
    }
    static Rig current;
    static Dictionary<string,Material> inks=new Dictionary<string,Material>();
    public static Material Ink(string color){
        if(!inks.TryGetValue(color,out var m)||m==null){
            m=new Material(Resources.Load<Material>("CometLit"));
            m.name=color; ColorUtility.TryParseHtmlString(color,out var tint);
            m.SetColor("_BaseColor",tint); m.SetFloat("_Smoothness",.19f);m.enableInstancing=true;
            inks[color]=m;
        }
        return m;
    }
    static void Part(PrimitiveType type,Vector3 pos,Vector3 scale,Quaternion rotation,string ink) {
        int i=current.cursor++;
        if(i>=current.pieces.Count){
            var g=GameObject.CreatePrimitive(type);
            UnityEngine.Object.Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(current.root,false);current.pieces.Add(g.transform);
            g.GetComponent<MeshRenderer>().sharedMaterial=Ink(ink);
        }
        Transform tr=current.pieces[i];
        if(!tr.gameObject.activeSelf) tr.gameObject.SetActive(true);
        tr.SetLocalPositionAndRotation(pos,rotation);tr.localScale=scale;
    }
    public static void Box(float x,float y,float z,float w,float h,float d,string hex) =>
        Part(PrimitiveType.Cube,new Vector3(x,y,-z),new Vector3(w,h,d),Quaternion.identity,hex);
    public static void Ball(float x,float y,float z,float w,float h,float d,string hex) =>
        Part(PrimitiveType.Sphere,new Vector3(x,y,-z),new Vector3(w,h,d),Quaternion.identity,hex);
    public static void Rod(float x,float y,float z,float a,float b,float c,float r,string hex) {
        var start=new Vector3(x,y,-z);var end=new Vector3(a,b,-c);var delta=end-start;
        Part(PrimitiveType.Cylinder,(start+end)/2,new Vector3(2*r,delta.magnitude*.5f,2*r),
            Quaternion.FromToRotation(Vector3.up,delta.normalized),hex);
    }
}


