using System;
public sealed class CometStory {
    public readonly string[] places={"Classroom","Activity Commons","Discovery Center","Courtyard"};
    public readonly string[] friends={"Miss Peters","Eleanor","Mosley","Paper Comet"};
    public readonly string[] ribbons={"Golden spark","Coral echo","Blue trail"};
    public readonly string[] intro={
        "Almost showtime! A letter vanished from our sign. Then our comet sneezed glitter and bolted! Put its flight photos in order. Maybe we can see why.",
        "Emma, it tapped a tune on the window. When I tapped back, it came closer! Watch the notes light up, then play them in the same order.",
        "It left a book on my beanbag. Look! The stars are all mixed up. Turn the three mirrors until their arrows point along the trail.",
        "I saw the sign, Emma. It said ‘Star of the Show.’ Just one star. That’s an awfully big sky for a little piece of paper."};
    public readonly string[] reward={
        "The photo shows a red cap by the sign. The golden ribbon is humming! Ask Eleanor about it in the Activity Commons to the right.",
        "That last note made a ring of light! Take the coral ribbon to Mosley in the Discovery Center. His mirrors can turn one ring into a whole runway!",
        "The blue ribbon marks a picture of one tiny comet alone in the sky. Kingston is in the courtyard with a paper S in his hand."};
    public readonly string[] memories={"Miss Peters turns this star on when somebody has a bright idea. Today it lit up all by itself!","That paper crane has my missing math homework for wings. I KNEW I handed it in!","The telescope points at the snack shelf. A rare sighting of the Milky Way!","A maple leaf folded into a tiny seat. Just big enough for a paper star."};
    public readonly int[] song={1,0,2,1};
    public readonly int[] story={1,2,0};
    public int[] mirrors={1,3,2};
    public int done,stars,step;
    public int Found {get{int n=0;for(int i=0;i<4;i++)if((stars&(1<<i))!=0)n++;return n;}}
    public void ResetPuzzle(){step=0;mirrors=new[]{1,3,2};}
    public int Try(int choice){
        if(done==2) {
            mirrors[choice]=(mirrors[choice]+1)%4;
            return mirrors[0]==2&&mirrors[1]==1&&mirrors[2]==3?1:0;
        }
        var answer=done==0?story:song;
        if(choice!=answer[step]){step=0;return -1;}
        return ++step==answer.Length?1:0;
    }
}
