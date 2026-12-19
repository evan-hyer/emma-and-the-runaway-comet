using UnityEngine;
using static Model3;

public partial class EmmaAdventure {
    Transform Prop(string label,Transform parent,Vector3 local,System.Action paint){
        var r=new Rig(label);r.root.SetParent(parent,false);r.root.localPosition=local;r.Paint(paint);return r.root;
    }
    const string steel="#26415B",aqua="#46E4D6",brass="#F9AC26",pearl="#FFF1CC",berry="#DC4845";
    void BuildStage(){
        setRoot=new GameObject("The lunch bell mystery").transform;setRoot.position=underground;
        cafe=Prop("Cafeteria",setRoot,Vector3.zero,()=>{
            Room(false);
            for(int i=-1;i<=1;i++){
                float a=i*3.62f;
                Box(a,2.65f,-5.3f,3.2f,2.62f,.2f,steel);
                for(int j=-1;j<=1;j++)for(int y=0;y<2;y++)
                    Box(a+j*1.02f,2.05f+y*1.22f,-5.15f,.96f,1.15f,.12f,y==0?"#85CFBA":"#B6EAFF");
                Box(a,.84f,-3.86f,3.2f,.13f,1.23f,"#D78B49");
                Box(a,.46f,-3.04f,3,.11f,.43f,"#2E9288");
                foreach(int d in new[]{-1,1}){
                    Box(a+d*1.24f,.4f,-3.87f,.095f,.8f,.72f,steel);
                    Box(a+d*1.24f,.22f,-3.08f,.09f,.44f,.29f,steel);
                    Box(a+d*.86f,1.06f,-3.93f,.29f,.34f,.31f,pearl);
                    Box(a+d*.86f,1.21f,-3.93f,.29f,.09f,.32f,berry);
                    Ball(a+d*.45f,1.07f,-3.68f,.29f,.3f,.29f,berry);
                }
            }
            Box(3.16f,.57f,-1.59f,1.06f,1.11f,1,berry);
            Box(3.16f,.79f,-1.59f,1.14f,.14f,1.08f,brass);
            Rod(3.16f,1,-1.65f,3.16f,1.45f,-1.4f,.41f,steel);
            Rod(3.16f,1.39f,-1.43f,3.16f,1.52f,-1.36f,.46f,brass);
            for(int i=-5;i<=5;i++){
                Rod(i,4.5f,-3.9f,i+1,4.5f,-3.9f,.027f,steel);
                Ball(i+.45f,4.27f,-3.9f,.44f,.57f,.43f,colors[(i+6)%3]);
            }
        });
        display=Prop("Science fair orbit model",cafe,new Vector3(0,0,1.3f),()=>{
            Box(0,.44f,0,1.98f,.86f,.86f,steel);Box(0,.89f,0,2.1f,.14f,1,brass);
            Rod(0,.9f,0,0,1.74f,0,.05f,steel);Ball(0,1.62f,0,.84f,.84f,.84f,brass);
            Rod(-.84f,1.39f,0,.84f,1.89f,0,.026f,aqua);
            Ball(-.84f,1.39f,0,.34f,.34f,.34f,berry);Ball(.84f,1.89f,0,.48f,.48f,.48f,aqua);
        });
        dial=Prop("Aim meter",cafe,new Vector3(0,2.81f,-.5f),()=>{
            Box(0,0,0,4.32f,.34f,.12f,steel);Box(0,0,.074f,3.92f,.19f,.05f,berry);
            Box(0,0,.11f,1.326f,.25f,.04f,"#4DE887");
        });
        needle=Prop("Pointer",dial,Vector3.zero,()=>{Box(0,0,0,.085f,.51f,.07f,pearl);Ball(0,.26f,0,.2f,.2f,.16f,brass);});
        tray=Prop("Tray",cafe,Vector3.zero,()=>{Box(0,0,0,1,.095f,.53f,steel);Box(0,.04f,.26f,1,.08f,.042f,brass);});
        snack=Prop("Apple",cafe,Vector3.zero,()=>{
            foreach(int d in new[]{-1,1})Ball(.084f*d,0,0,.36f,.45f,.43f,berry);
            Rod(0,.18f,0,.04f,.34f,0,.024f,"#6C3827");Ball(.12f,.29f,0,.2f,.085f,.098f,"#7DB744");
            Ball(-.11f,.09f,.19f,.073f,.09f,.04f,pearl);
        });
        target=Prop("Landing zone",cafe,Vector3.zero,()=>{
            for(int i=0;i<24;i++){
                float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                Rod(.76f*Mathf.Sin(a),0,.49f*Mathf.Cos(a),.76f*Mathf.Sin(b),0,.49f*Mathf.Cos(b),.055f,brass);
            }
        });
        var mark=Star("Catch here",.29f,"#FFD631");mark.SetParent(target,false);mark.localRotation=Quaternion.Euler(71,0,0);
        lab=Prop("Workshop",setRoot,Vector3.zero,()=>{
            Room(true);
            foreach(int d in new[]{-1,1}){
                for(int i=0;i<3;i++){
                    float x=d*(3.2f+.65f*i);
                    Rod(x,.1f,-4.1f,x,4.9f,-4.1f,.2f,steel);
                    for(int j=0;j<4;j++)Rod(x,j*1.19f+.37f,-4.1f,x,j*1.19f+.52f,-4.1f,.235f,j==1?aqua:brass);
                }
                for(int i=0;i<8;i++)Box(d*(2.95f+i*.48f),.08f,-2.66f,.29f,.07f,.7f,i%2==0?steel:brass);
            }
            Rod(0,0,-2.95f,0,.25f,-2.95f,2.33f,steel);Rod(0,.26f,-2.95f,0,.34f,-2.95f,2.19f,aqua);
        });
        robot=Prop("Clockwork cat",lab,new Vector3(0,0,2.75f),()=>{
            Ball(0,1.36f,0,2.55f,2.37f,1.59f,brass);
            Ball(0,1.31f,.56f,1.69f,1.71f,.65f,pearl);
            Rod(0,1.56f,.85f,0,1.56f,1,.39f,steel);
            Rod(0,1.56f,1,0,1.56f,1.05f,.28f,aqua);
            foreach(int d in new[]{-1,1})Ball(d*.75f,.53f,.38f,1.16f,.58f,1.16f,steel);
        });
        headBox=Prop("Cat head",robot,new Vector3(0,2.91f,0),()=>{
            Ball(0,0,0,3.68f,2.56f,2.05f,brass);
            Ball(0,.01f,.56f,3.21f,1.77f,1.19f,steel);
            foreach(int d in new[]{-1,1}){
                Ball(d*.66f,.14f,1.09f,.51f,.71f,.19f,aqua);
                Ball(d*.64f,.14f,1.185f,.151f,.44f,.051f,steel);
                Ball(d*.72f,.29f,1.21f,.114f,.114f,.039f,pearl);
                Ball(d*.23f,-.35f,1.13f,.58f,.39f,.24f,pearl);
                for(int j=-1;j<=1;j++)Rod(d*.94f,-.27f+j*.12f,1.04f,d*1.92f,-.27f+j*.32f,.99f,.026f,pearl);
            }
            Ball(0,-.21f,1.29f,.34f,.22f,.14f,"#F47767");
        });
        for(int j=0;j<2;j++){
            int d=j*2-1;
            ears[j]=Prop("Ear",headBox,new Vector3(d*1.13f,.79f,0),()=>{
                Box(0,0,0,1.08f,1.08f,.63f,brass);Box(0,0,.327f,.71f,.71f,.08f,"#D66147");
            });
            paws[j]=Prop("Paw",robot,Vector3.zero,()=>{
                Ball(0,0,0,.92f,1.09f,.93f,brass);
                for(int k=-1;k<=1;k++)Ball(.23f*k,-.21f,.34f,.28f,.41f,.31f,pearl);
            });
        }
        beacon=Star("Next repair",.26f,brass);beacon.SetParent(setRoot,false);
        for(int i=0;i<6;i++){
            Transform parent=i<3?cafe:lab;var pos=new Vector3(stations[i%3],0,.57f);
            debris[i]=Prop("Loose pieces",parent,pos,()=>{
                Box(-.32f,.11f,0,.61f,.2f,.38f,steel);Box(.23f,.13f,0,.39f,.24f,.41f,brass);
                Box(.44f,.26f,.23f,.47f,.15f,.24f,berry);Ball(-.19f,.37f,.08f,.34f,.34f,.34f,colors[i%3]);
            });
            builds[i]=Prop("Repaired module",parent,pos,()=>{
                Box(0,.52f,0,1.04f,1,.64f,steel);Box(0,.96f,0,1.17f,.14f,.71f,brass);
                for(int j=-1;j<=1;j++)Ball(j*.26f,.68f,.33f,.126f,.126f,.075f,aqua);
                if(i%3==1)Ball(0,1.32f,0,.78f,.69f,.18f,aqua);
                else if(i==2||i==3){Ball(0,1.15f,0,.79f,.56f,.62f,brass);Ball(0,1.47f,0,.17f,.18f,.17f,steel);}
                else Rod(0,1,0,0,1.22f,0,.3f,berry);
            });
        }
    }
    void Room(bool basement){
        Box(0,2.7f,-5.6f,30,7,.31f,basement?"#16304C":"#F3DAAF");
        for(int i=-7;i<=7;i++)for(int j=-4;j<=4;j++)
            Box(i*1.3f,-.08f,j*1.3f,1.296f,.16f,1.296f,basement?((i+j)%2==0?"#375873":"#41647E"):((i+j)%2==0?"#E4CBAD":"#FAECCD"));
        for(int i=-6;i<=6;i++)Box(i*1.6f,4.91f,-5.33f,1.41f,.159f,.14f,basement?aqua:brass);
        Box(0,.61f,-5.36f,28,1.22f,.25f,basement?steel:"#237D80");
    }
}
