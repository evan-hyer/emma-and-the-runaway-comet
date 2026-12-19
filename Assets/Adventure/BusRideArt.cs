using UnityEngine;
using static Model3;

public partial class EmmaAdventure {
    const string yellow="#FFBA16",rubber="#192B3E",glass="#5797AF",grass="#80B453",wood="#A95932";
    readonly Vector3 busOrigin=new Vector3(0,210,0);
    Transform cardArt,blades;
    readonly Transform[] frameStars=new Transform[2];
    void MakeJourney(){
        journey=new GameObject("The Window Seat Club").transform;journey.position=busOrigin;
        string[] ids={"emma","elijah","mosley","evelyn","nora","pierre","peters","gossett"};
        for(int i=0;i<ids.Length;i++){passengers[i]=new Cast3(ids[i]);passengers[i].root.SetParent(journey,false);}
        pin=Star("Speaker",.115f,yellow);pin.SetParent(journey,false);
        signStar=Star("Walk here",.27f,"#49E7D4");signStar.SetParent(journey,false);
        schoolStop=Prop("Dismissal",journey,Vector3.zero,()=>{
            Pavement();
            Box(-4,2,-5,17,4,1,"#DA9368");Box(-4,4,-5,17,.28f,1.5f,steel);
            for(int i=-5;i<2;i++){
                Box(i*1.9f,2,-4.45f,1.74f,2.45f,.13f,pearl);
                Box(i*1.9f,2,-4.36f,1.55f,2.26f,.1f,glass);
                Box(i*1.9f,2.3f,-4.27f,1.6f,.08f,.1f,pearl);
                Box(i*1.9f,2,-4.27f,.07f,2.32f,.1f,pearl);
            }
            Box(-3,3.25f,-3.5f,4,.28f,2.1f,"#306565");
            foreach(int d in new[]{-1,1})Box(-3+1.86f*d,1.6f,-2.56f,.16f,3.2f,.16f,pearl);
        });
        BusExterior(schoolStop,4.65f,false);
        porch=Prop("Home at last",journey,Vector3.zero,()=>{
            Pavement();
            Box(3.7f,1.95f,-4,6.6f,4,3,"#6EAAA8");
            for(int j=0;j<14;j++)Box(3.7f,j*.27f,-2.47f,6.6f,.035f,.06f,"#4E8587");
            Box(3.7f,3.94f,-3.6f,7.15f,.31f,4.4f,rubber);
            Box(3.7f,1.23f,-2.38f,1.54f,2.55f,.18f,pearl);Box(3.7f,1.18f,-2.26f,1.29f,2.38f,.14f,"#BD443A");
            Box(3.7f,1.78f,-2.15f,.85f,.71f,.07f,"#FFE699");Ball(4.13f,1,-2.12f,.14f,.14f,.14f,brass);
            Box(3.7f,.08f,-1.65f,2.9f,.17f,1.35f,wood);
            for(int s=-1;s<=1;s+=2){
                float x=3.7f+s*2.09f;
                Box(x,1.95f,-2.37f,1.48f,1.53f,.15f,pearl);Box(x,1.95f,-2.25f,1.3f,1.37f,.1f,"#FFCF6B");
                Box(x,1.95f,-2.14f,.07f,1.42f,.1f,pearl);Box(x,1.95f,-2.14f,1.42f,.07f,.1f,pearl);
                Box(3.7f+s*1.28f,1.55f,-1.32f,.15f,3.1f,.16f,pearl);
                Ball(x,.38f,-1.42f,1.44f,.86f,1.08f,grass);
                for(int k=-2;k<=2;k++)Ball(x+.22f*k,.74f-.042f*k*k,-1.1f,.19f,.19f,.19f,k%2==0?berry:yellow);
            }
            Box(3.7f,3.12f,-1.91f,3.41f,.21f,1.98f,rubber);
            Ball(3.7f,2.91f,-1.62f,.36f,.37f,.36f,"#FFDC7D");
        });
        BusExterior(porch,-4.65f,true);
        cabin=Prop("School bus interior",journey,Vector3.zero,()=>{
            Box(0,-.11f,0,14,.22f,4,steel);
            Box(0,.68f,-1,14,1.4f,.15f,yellow);Box(0,1.4f,-1,14,.17f,.22f,rubber);
            Box(0,3.32f,-1,14,.39f,.21f,yellow);Box(0,3.13f,-1,14,.11f,.23f,rubber);
            for(int i=-3;i<=3;i++){
                float x=i*2.33f;
                Box(x,1.45f,-.31f,2.18f,.16f,.14f,rubber);
                Box(x,.97f,-.32f,2.11f,.92f,.23f,"#21496A");Box(x,.6f,-.118f,2.09f,.16f,.53f,"#346589");
                Box(x,.31f,0,.23f,.55f,.32f,steel);
                Box(x+1.165f,2.25f,-.99f,.104f,1.86f,.19f,rubber);
                Rod(x-1.08f,.38f,.22f,x-1.08f,1.54f,.22f,.04f,brass);
            }
            Box(0,-.64f,-9,64,3,15,grass);
            Box(0,.08f,-5.15f,44,3.51f,2.79f,"#88B958");
            for(int i=-4;i<=4;i++)Ball(i*4,.8f,-13,7,3.5f+Mathf.Cos(i),5,"#4F967C");
        });
        for(int i=0;i<14;i++){
            roadside[i]=Prop("Passing scenery",cabin,Vector3.zero,()=>{
                if(i%3==0){Box(0,1.14f,0,1.94f,1.68f,1.41f,i%2==0?"#F5B594":"#F2DAA2");Box(0,2.03f,0,2.16f,.22f,1.69f,steel);
                    for(int d=-1;d<=1;d+=2)Box(.48f*d,1.51f,.74f,.54f,.54f,.06f,"#81BAD0");}
                else Tree(0,0,i);
            });
        }
        for(int i=0;i<3;i++){
            int j=i;
            landmarks[i]=Landmark(cabin,j);
        }
        blades=Prop("Windmill sails",landmarks[2],new Vector3(0,.29f,-.5f),()=>{
            for(int d=-1;d<=1;d+=2){Box(.48f*d,0,0,.83f,.15f,.08f,yellow);Box(0,.48f*d,0,.15f,.83f,.08f,yellow);}
            Ball(0,0,.07f,.31f,.31f,.14f,berry);
        });
        for(int i=0;i<2;i++){frameStars[i]=Star("Sketch frame",.143f,yellow);frameStars[i].SetParent(cabin,false);frameStars[i].localPosition=new Vector3((i*2-1)*1.13f,2.45f,.9f);}
        cardArt=Prop("The postcard",porch,new Vector3(-.23f,1.99f,-2.25f),()=>{
            Box(0,0,0,3.99f,1.68f,.07f,pearl);
            for(int i=-1;i<=1;i++){Box(i*1.29f,0,.055f,1.23f,1.5f,.05f,"#9BD9ED");Box(i*1.29f,-.51f,.1f,1.23f,.46f,.04f,grass);}
        });
        for(int i=0;i<3;i++){
            var tile=Landmark(cardArt,i);tile.localScale=Vector3.one*(i==1?.46f:.55f);tile.localPosition=new Vector3((i-1)*1.29f,i==1?.08f:0,-.19f);
            if(i==2){var fan=Instantiate(blades,tile,false);fan.localRotation=Quaternion.Euler(0,0,32);}
        }
    }
    Transform Landmark(Transform group,int type){
        return Prop(pictures[type],group,Vector3.zero,()=>{
            if(type==0){
                Box(0,-.12f,0,1.6f,1.2f,.73f,berry);
                for(int i=0;i<8;i++)Box(0,.48f+i*.065f,0,1.84f-i*.22f,.086f,.91f,rubber);
                Box(0,-.27f,.4f,.79f,.9f,.06f,pearl);Box(0,-.27f,.45f,.65f,.79f,.05f,"#9D302B");
                for(int d=-1;d<=1;d+=2)Rod(.31f*d,-.62f,.49f,-.31f*d,.08f,.49f,.036f,pearl);
            }else if(type==1){
                for(int d=-1;d<=1;d+=2)Rod(.32f*d,0,0,.49f*d,-1.56f,0,.069f,steel);
                Rod(0,-.25f,0,0,.74f,0,.69f,"#1060DC");Rod(0,.17f,0,0,.34f,0,.7f,pearl);Ball(0,.72f,0,1.48f,.39f,1.48f,"#224879");
            }else{
                Box(0,-.34f,0,.71f,1.52f,.7f,pearl);Box(0,.47f,0,.89f,.19f,.8f,berry);Box(0,-.68f,.37f,.31f,.61f,.06f,wood);
            }
        });
    }
    void Pavement(){
        Box(0,-.16f,0,36,.27f,8,"#D3C5A9");Box(0,-.21f,-7.5f,38,.33f,9,grass);
        for(int j=-8;j<=8;j++){Box(j*1.65f,-.025f,0,.02f,.012f,7,"#AB987D");if(j%2==0)Tree(j*1.65f,-7,j);}
    }
    void Tree(float x,float z,int i){
        Rod(x,0,z,x,1.99f,z,.14f,wood);Ball(x,2.33f,z,1.9f,2.18f,1.76f,i%3==1?"#DFA03B":"#649743");
    }
    void BusExterior(Transform parent,float x,bool flip){
        var bus=Prop("Yellow school bus",parent,new Vector3(x,0,1.4f),()=>{
            Box(0,1.68f,0,7.11f,2.32f,1.95f,yellow);Box(0,2.87f,0,7.23f,.18f,2.02f,pearl);
            Box(-3.96f,1,0,.97f,1,1.92f,yellow);Box(-4.39f,.61f,0,.26f,.26f,2.04f,rubber);
            for(int i=0;i<7;i++){float a=-2.99f+i*.994f;Box(a,2.12f,1,.93f,1.13f,.1f,rubber);Box(a,2.12f,1.06f,.81f,.99f,.05f,glass);}
            for(int j=0;j<2;j++)Box(0,.93f+j*.47f,1.02f,7.12f,.088f,.09f,rubber);
            foreach(int d in new[]{-1,1}){
                Rod(d*2.73f,.56f,.83f,d*2.73f,.56f,1.14f,.558f,rubber);
                Rod(d*2.73f,.56f,1.15f,d*2.73f,.56f,1.19f,.301f,steel);
                Rod(d*2.73f,.56f,1.2f,d*2.73f,.56f,1.23f,.16f,pearl);
                Ball(d*3.36f,2.74f,1.02f,.17f,.17f,.06f,berry);
            }
            Box(-1.77f,1.37f,1.13f,1.18f,2.48f,.16f,rubber);
            Box(-1.77f,1.47f,1.24f,.91f,1.79f,.04f,"#3A5263");
            Box(-1.77f,1.59f,1.29f,.86f,.09f,.04f,brass);
            Box(-1.77f,2.48f,1.27f,1.02f,.12f,.06f,"#FFCE56");
            Box(-3.92f,.99f,.989f,.65f,.38f,.029f,steel);
            for(int k=0;k<3;k++)Box(-3.92f,.88f+k*.11f,1.02f,.58f,.038f,.04f,pearl);
            Ball(-4.34f,1.34f,1.04f,.19f,.19f,.1f,pearl);
            for(int j=0;j<3;j++)Box(-1.77f,.16f+j*.17f,1.37f-j*.094f,1.1f,.11f,.27f,brass);
            Rod(-1.31f,.28f,1.31f,-1.31f,1.79f,1.31f,.039f,pearl);
        });
        if(flip)bus.localScale=new Vector3(-1,1,1);
    }
    void PoseRide(bool moving){
        bool ending=Beat==19;float bob=Inside&&Beat!=9&&Beat!=10&&Beat!=17?.016f*Mathf.Sin(clock*5):0;
        Vector3 eye=Inside?new Vector3(0,1.68f+bob,-5.42f):new Vector3(0,2.07f,-7.29f);
        rig.transform.SetPositionAndRotation(busOrigin+eye,Quaternion.Euler(Inside?0:5,0,0));
        cardArt.gameObject.SetActive(ending);
        for(int i=0;i<8;i++){
            var c=passengers[i];bool visible=Inside?i<6:i==0||Beat<3&&i>=6;
            c.root.gameObject.SetActive(visible);if(!visible)continue;
            if(Inside){
                int seat=new[]{2,1,0,3,4,5}[i];
                c.root.localPosition=new Vector3((seat-2.5f)*1.1f,.168f,0);
                c.root.localRotation=Quaternion.Euler(0,(seat-2.5f)*4,0);
                c.Sit(clock,!Snap&&i==voices[Beat]);
            }else{
                float x=i==0?(ending?3:ride.walk-3):i==6?-4.03f:1.74f;
                c.root.localPosition=new Vector3(x,0,i==0?-.94f:-.08f);
                c.root.localRotation=Quaternion.Euler(0,i==0&&moving?-87:i==6?-23:i==7?20:0,0);
                c.Animate(clock,i==0&&moving,false,0,i==voices[Beat]&&Beat!=1&&Beat!=18);
            }
        }
        pin.gameObject.SetActive(!Snap&&Beat!=1&&Beat!=18&&!ending);
        pin.localPosition=passengers[voices[Beat]].root.localPosition+Vector3.up*((Inside?1.86f:2.36f)+.04f*Mathf.Sin(clock*3));
        signStar.gameObject.SetActive(Beat==1||Beat==18);
        signStar.localPosition=new Vector3(3,1.94f+.08f*Mathf.Sin(clock*3),-.6f);
        if(Beat==1||Beat==18)rideHint.text=ride.walk>=5.5f?(Beat==1?"E    /    Talk to Officer Gossett":"E    /    Go inside"):"D or Right Arrow     /     Walk to the "+(Beat==1?"bus":"front door")+"     >";
        if(!Inside)return;
        if(Beat!=9&&Beat!=10&&Beat!=17)roadTime+=Time.deltaTime*2.58f;
        for(int i=0;i<14;i++)roadside[i].localPosition=new Vector3(Mathf.Repeat(i*2.75f+roadTime,38.5f)-19.25f,.49f,7+i%2);
        for(int i=0;i<3;i++){landmarks[i].gameObject.SetActive(Snap&&i==ViewIndex);landmarks[i].localPosition=new Vector3(PassingX,2.48f,4.32f);}
        blades.localRotation=Quaternion.Euler(0,0,clock*74);
        foreach(var tr in frameStars)tr.gameObject.SetActive(Snap);
        if(Snap)rideHint.text=rideAge<0?"Keep watching. It will come around again!":Mathf.Abs(PassingX)<=2.2f?"SPACE now!     /     "+pictures[ViewIndex]:"Watch for the "+pictures[ViewIndex]+" between the gold stars.";
    }
    float roadTime;
}
