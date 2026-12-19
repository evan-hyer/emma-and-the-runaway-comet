using UnityEngine;
using static Model3;

public partial class EmmaAdventure {
    Transform festivalRoot,garden,pond,bridge,raft,goalGem,millSails,lostLight;
    readonly Transform[] mushrooms=new Transform[5],flies=new Transform[5],boulders=new Transform[25],gusts=new Transform[3],lightsUp=new Transform[24];
    readonly Cast3[] festivalKids=new Cast3[6];
    readonly Vector3 magic=new Vector3(0,355,0);
    const string twilight="#1C2356",pondBlue="#1B89AA",foliage="#216665",candle="#FFE37B";
    Vector3 BoardPoint(int cell)=>new Vector3((cell%5-2)*1.31f,0,(cell/5-2)*1.13f);
    void BuildFestival(){
        festivalRoot=new GameObject("The pop-up postcard").transform;festivalRoot.position=magic;
        Prop("Night sky",festivalRoot,Vector3.zero,()=>{
            Box(0,4,-11,65,30,.2f,twilight);
            Ball(-5.1f,5.65f,-9,2.03f,2.03f,.13f,"#FFF0AC");
            for(int i=0;i<75;i++){
                float x=Mathf.Sin(i*37.32f)*12,y=3.1f+Mathf.Repeat(i*4.71f,6);
                Ball(x,y,-9.8f,.07f,.07f,.067f,candle);
            }
            Box(0,-.39f,0,38,.52f,24,"#24625D");
            for(int i=-7;i<=7;i++){
                float x=i*1.37f,h=2.2f+.77f*Mathf.Cos(i*3.6f);
                Ball(x,.27f,-7,4,2.93f,3.75f,"#204664");
                Rod(x,0,-5.72f,x,h,-5.72f,.12f,wood);
                for(int j=0;j<3;j++)Ball(x,h+j*.53f,-5.72f,1.65f-.38f*j,1.4f,1.55f-.28f*j,j==0?"#165053":foliage);
            }
            for(int d=-1;d<=1;d+=2)for(int j=-5;j<=5;j++){
                float x=d*(5.4f+.32f*Mathf.Sin(j));
                Ball(x,.04f,j,2,.73f,1.6f,foliage);
                for(int k=-1;k<=1;k++)Ball(x+.27f*k,.386f,j+.26f*k,.21f,.21f,.21f,bellColors[(j+6+k)%5]);
            }
        });
        for(int i=0;i<24;i++){
            int j=i;
            lightsUp[i]=Prop("Paper lantern",festivalRoot,Vector3.zero,()=>{
                Rod(0,-.21f,0,0,.2f,0,.153f,berry);
                Ball(0,0,0,.43f,.47f,.43f,j%3==0?"#FF8852":candle);
                Rod(0,.215f,0,0,.27f,0,.094f,steel);Rod(0,-.29f,0,0,-.235f,0,.077f,brass);
            });
        }
        garden=Prop("Firefly garden",festivalRoot,Vector3.zero,()=>{
            Box(0,-.13f,0,14,.23f,8,"#397759");
            for(int i=-5;i<=5;i++){
                Box(i,.59f,-2.25f,.14f,1.3f,.16f,"#CD9867");
                for(int j=0;j<2;j++)Box(i,.38f+.56f*j,-2.28f,1.02f,.12f,.11f,"#B67355");
                for(int j=0;j<4;j++)Ball(i+j*.21f,.08f,-1.67f+.3f*Mathf.Sin(i+j),.17f,.27f,.15f,bellColors[(i+j+5)%5]);
            }
        });
        var barn=Landmark(garden,0);barn.localScale=Vector3.one*2.37f;barn.localPosition=new Vector3(-2.85f,1.68f,4.3f);
        for(int i=0;i<5;i++){
            string color=bellColors[i];
            mushrooms[i]=Prop("Bell "+(i+1),garden,new Vector3((i-2)*1.42f,0,-.79f),()=>{
                Rod(0,.03f,0,0,.71f,0,.188f,pearl);Ball(0,.61f,0,1.12f,.57f,1.07f,color);
                for(int k=-1;k<=1;k++)Ball(.3f*k,.7f,.47f-.099f*Mathf.Abs(k),.116f,.108f,.064f,pearl);
                Ball(0,.81f,.22f,.22f,.093f,.19f,pearl);
            });
            flies[i]=Star("Firefly",.226f,candle);flies[i].SetParent(garden,false);
        }
        pond=Prop("Millpond",festivalRoot,Vector3.zero,()=>{
            Box(0,-.13f,0,7.16f,.19f,6.25f,pondBlue);
            for(int i=0;i<25;i++){
                var p=BoardPoint(i);
                Box(p.x,-.038f,-p.z,1.28f,.08f,1.1f,i%2==0?"#2194AB":"#2385A4");
                Box(p.x-.24f,.015f,-p.z+.21f,.38f,.013f,.027f,"#97E0DA");
            }
            for(int d=-1;d<=1;d+=2){Box(3.36f*d,.046f,0,.17f,.22f,6,wood);Box(0,.046f,2.91f*d,6.85f,.22f,.18f,wood);}
        });
        var tower=Landmark(pond,1);tower.localPosition=new Vector3(-4.96f,1.44f,1.55f);tower.localScale=Vector3.one*1.26f;
        for(int i=0;i<25;i++)boulders[i]=Prop("Rock",pond,BoardPoint(i),()=>{
            Ball(0,.18f,0,1.12f,.72f,.86f,"#374B67");Ball(-.17f,.44f,0,.67f,.36f,.61f,"#617492");
            Ball(.26f,.33f,.14f,.52f,.37f,.49f,"#42615E");
        });
        raft=Prop("Folded paper sailboat",pond,Vector3.zero,()=>{
            Box(0,.17f,0,.96f,.26f,.65f,pearl);Box(0,.24f,0,1.09f,.08f,.71f,berry);
            Rod(0,.25f,0,0,1.28f,0,.031f,wood);
            for(int i=0;i<10;i++){float w=.52f-.046f*i;Box(-w/2,.39f+.084f*i,0,w,.09f,.065f,pearl);Box(w*.42f,.39f+.07f*i,.02f,w*.8f,.075f,.058f,yellow);}
            Ball(0,1.3f,0,.16f,.16f,.16f,berry);
        });
        bridge=Prop("Windmill bridges",festivalRoot,Vector3.zero,()=>{
            Box(0,-.23f,0,8,.27f,7.9f,"#194F75");
            for(int i=0;i<25;i++){
                var p=BoardPoint(i);
                for(int j=-1;j<=1;j++)Box(p.x,.01f,-p.z+j*.36f,1.266f,.156f,.336f,i%2==0?"#C98D50":"#F1B567");
                foreach(int d in new[]{-1,1})Ball(p.x+.5f*d,.098f,-p.z,.076f,.024f,.076f,steel);
            }
            for(int d=-1;d<=1;d+=2)for(int j=-2;j<=2;j++)Rod(3.49f*d,0,j*1.13f,3.49f*d,.53f,j*1.13f,.093f,wood);
        });
        var mill=Landmark(bridge,2);mill.localPosition=new Vector3(-5.13f,1.65f,1.14f);mill.localScale=Vector3.one*1.45f;
        millSails=Prop("Festival windmill",mill,new Vector3(0,.28f,-.48f),()=>{
            for(int s=-1;s<=1;s+=2){Box(.46f*s,0,0,.86f,.14f,.09f,yellow);Box(0,.46f*s,0,.14f,.86f,.09f,yellow);}
            Ball(0,0,.08f,.29f,.29f,.15f,berry);
        });
        for(int i=0;i<3;i++)gusts[i]=Prop("Whirling gust",bridge,Vector3.zero,()=>{
            for(int j=0;j<4;j++){
                float w=.44f+j*.19f;
                Ball(0,.24f+j*.2f,0,w,.19f,w*.75f,j%2==0?"#E7F9FF":"#8DBCEB");
                Ball(w*.48f,.26f+j*.2f,0,.17f,.12f,.17f,berry);
            }
        });
        lostLight=Prop("Pierre's missing light",bridge,Vector3.zero,()=>{
            Ball(0,.53f,0,.61f,.71f,.61f,"#FF3378");
            Rod(0,.77f,0,0,.9f,0,.22f,candle);Rod(0,.14f,0,0,.24f,0,.22f,candle);
            for(int j=0;j<16;j++){
                float a=j*Mathf.PI/8;Ball(.48f*Mathf.Sin(a),.11f,.48f*Mathf.Cos(a),.14f,.05f,.14f,candle);
            }
        });
        goalGem=Star("Golden dock",.39f,yellow);goalGem.SetParent(festivalRoot,false);
        string[] names={"emma","elijah","evelyn","mosley","nora","pierre"};
        for(int i=0;i<6;i++){festivalKids[i]=new Cast3(names[i]);festivalKids[i].root.SetParent(festivalRoot,false);}
    }
    void DrawFestival(){
        bool win=fest.phase==3,concert=level==3||fest.phase==2||win;
        garden.gameObject.SetActive(concert);pond.gameObject.SetActive(level==4&&!win);bridge.gameObject.SetActive(level==5&&!concert);
        goalGem.gameObject.SetActive(!concert&&!NeedsLight);
        lostLight.gameObject.SetActive(NeedsLight);
        lostLight.localPosition=BoardPoint(LightCell)+Vector3.up*(.11f+.1f*Mathf.Sin(clock*4));
        var eye=concert?new Vector3(0,2.31f,-7.56f):new Vector3(0,8.83f,-8.18f);
        var focus=concert?new Vector3(0,1.08f,0):new Vector3(0,.02f,0);
        rig.transform.SetPositionAndRotation(magic+eye,Quaternion.LookRotation(focus-eye));
        progress.text="LEVEL "+level+"     /     "+episodes[level-3]+(win?"     /     Complete":fest.phase==2?"     /     Finale":"     /     "+(fest.round+1)+" of 3");
        if(info&&clock>=noticeUntil){
            info.text=Musical?"Your turn    /    "+fest.answer+" of "+Phrase.Length+" notes     /     1 - 5 to play     R listen     H hint":
              level==4?"Glide to the star     /     Arrows or WASD     /     "+fest.moves+" moves      H hint      R reset":
              NeedsLight?"Rescue the pink lantern     /     "+fest.rescued+" of "+fest.round+" safe     /     Dodge the gusts":"Reach the gold star. Dodge the white gusts.     /     Arrows or WASD";
        }
        for(int i=0;i<24;i++){
            float y=win?Mathf.Repeat(clock*.81f+i*1.63f,6):2.61f+.016f*(i-12)*(i-12);
            lightsUp[i].localPosition=concert?new Vector3((i-11.5f)*.655f,y+.1f*Mathf.Sin(clock+i),3.1f):
                new Vector3((i%2==0?1:-1)*(4.02f+.12f*(i%3)),.63f+.13f*Mathf.Sin(i+clock),i*.49f-5.74f);
        }
        millSails.localRotation=Quaternion.Euler(0,0,clock*42);
        for(int i=0;i<5;i++){
            bool lit=ringing==i&&clock<flashUntil;
            mushrooms[i].gameObject.SetActive(!win);flies[i].gameObject.SetActive(!win);
            mushrooms[i].localScale=Vector3.one*(lit?1.21f:1);
            flies[i].localPosition=mushrooms[i].localPosition+Vector3.up*((lit?1.63f:1.14f)+.055f*Mathf.Sin(clock*4+i));
            flies[i].localScale=Vector3.one*(lit?1.6f:.51f);
        }
        var here=BoardPoint(fest.cell);
        if(glide>0)here=Vector3.Lerp(fromCell,here,1-glide/(level==4?.28f:.13f));
        raft.localPosition=here+Vector3.up*(.056f+.037f*Mathf.Sin(clock*3));
        goalGem.localPosition=BoardPoint(24)+Vector3.up*(.58f+.095f*Mathf.Sin(clock*4));
        goalGem.localRotation=Quaternion.Euler(47,0,clock*32);
        for(int i=0;i<25;i++)boulders[i].gameObject.SetActive(System.Array.IndexOf(stones[fest.round],i)>=0);
        for(int i=0;i<3;i++){
            gusts[i].gameObject.SetActive(i<=fest.round);
            gusts[i].localPosition=new Vector3(GustX(i+1),.06f,(i-1)*1.13f);
            gusts[i].localRotation=Quaternion.Euler(0,clock*254,0);
        }
        for(int i=0;i<6;i++){
            var kid=festivalKids[i];
            bool visible=win||i==0||(level==3&&i==1)||(level==4&&(i==2||i==3))||(level==5&&i>=4);
            kid.root.gameObject.SetActive(visible);if(!visible)continue;
            Vector3 pos=win?new Vector3((i-2.5f)*1.09f,0,-.1f):concert?new Vector3(i==0?.71f:i==1?-.71f:i==4?-2.14f:2.14f,0,.63f):
                i==0&&level==5?here+Vector3.up*.094f:new Vector3(i==0?-4.47f:4.64f,0,i==0?-1.42f:i%2==0?.95f:-.96f);
            kid.root.localPosition=pos;kid.root.localRotation=Quaternion.Euler(0,pos.x*4,0);
            kid.Animate(clock,i==0&&glide>0&&level==5,false,0,fest.phase==0&&i!=0);
        }
    }
}
