using System;
using static Model3;

// Shared school stage. The open edge at positive Z is the camera-facing side.
public static class School3
{
    const string Maple = "#C89155";
    const string MapleLight = "#E8B981";
    const string MapleDark = "#9A6138";
    const string Navy = "#183B50";
    const string Teal = "#377E81";
    const string DeepTeal = "#285859";
    const string Gold = "#E4AE4C";
    const string Cream = "#FFEDBF";
    const string Brick = "#CEA57D";
    const string Coral = "#CB7864";
    const string Leaf = "#63964A";
    const string LeafLight = "#9CB853";
    const string LeafDark = "#34684E";

    static readonly string[] Wood = { "#CEA06A", "#D4A76E", "#DCAF75", "#DBAD73", "#CB9B62" };
    static readonly string[] Books = { "#798F5C", "#D79A50", "#508D91", "#AD6D59", "#C4A884", "#7F91AB", "#E4CB7E", "#57726E" };
    static readonly string[] Bags = { "#2C8596", "#DD9B43", "#BD7485", "#6E9471", "#6A6EAB", "#D77960" };

    public static void Draw()
    {
        Floor(0, 0); Floor(14, 1); Floor(28, 2);
        RoomShell(0, DeepTeal);
        RoomShell(14, "#CFB38F");
        RoomShell(28, "#254A57");
        Classroom(0);
        Commons(14);
        Library(28);
        Courtyard(42);
    }

    // Floorboards have fine seams and alternating maple tones. Their top is Y=0.
    static void Floor(float cx, int room)
    {
        Box(cx, -.18f, 0, 14, .30f, 10, MapleDark);
        for (int row = 0; row < 10; row++)
        {
            int sections = row % 2 == 0 ? 4 : 5;
            float left = cx - 7;
            for (int col = 0; col < sections; col++)
            {
                float width = row % 2 == 0 ? 3.5f : col == 0 || col == 4 ? 1.75f : 3.5f;
                Box(left + width / 2, -.034f, -4.5f + row, width - .018f, .068f, .987f, Wood[(row * 3 + col + room) % Wood.Length]);
                left += width;
            }
        }
        Box(cx, -.09f, 5, 14, .18f, .1f, MapleDark);
    }

    static void RoomShell(float cx, string wall)
    {
        Box(cx, 2.5f, -5.08f, 14, 5, .32f, wall);
        Box(cx, .12f, -4.86f, 14, .24f, .13f, Navy);
        Box(cx, 4.87f, -4.89f, 14, .23f, .21f, MapleLight);
        Box(cx - 6.84f, 2.5f, -4.43f, .32f, 5, 1.12f, Brick);
        Box(cx + 6.84f, 2.5f, -4.43f, .32f, 5, 1.12f, Brick);
        Box(cx - 6.84f, .13f, -4.34f, .34f, .26f, 1.27f, Navy);
        Box(cx + 6.84f, .13f, -4.34f, .34f, .26f, 1.27f, Navy);
        Box(cx - 6.84f, 4.87f, -4.4f, .36f, .24f, 1.2f, MapleLight);
        Box(cx + 6.84f, 4.87f, -4.4f, .36f, .24f, 1.2f, MapleLight);
    }

    static void Frame(float x, float y, float z, float w, float h, string face)
    {
        Box(x, y, z, w, h, .15f, MapleDark);
        Box(x, y, z + .09f, w - .18f, h - .18f, .05f, face);
        Box(x, y + h / 2 - .045f, z + .11f, w, .09f, .09f, MapleLight);
        Box(x, y - h / 2 + .045f, z + .11f, w, .09f, .09f, Maple);
    }

    // A view through mullions, with layered hills and trees outside.
    static void Window(float x, float y, float w, float h, bool autumn)
    {
        float z = -4.84f;
        Box(x, y, z, w + .17f, h + .17f, .16f, Navy);
        Box(x, y, z + .09f, w, h, .04f, "#ACD9E6");
        Box(x, y - h * .37f, z + .12f, w - .04f, h * .23f, .035f, "#93B987");
        Box(x, y - h * .43f, z + .15f, w - .04f, h * .12f, .025f, "#C6C58C");
        for (int i = 0; i < 3; i++)
        {
            float tx = x + w * (-.35f + i * .31f);
            float ty = y + h * (-.11f + .06f * (i % 2));
            float size = Math.Min(w * .22f, h * .45f);
            Box(tx, y - h * .23f, z + .17f, .065f, h * .35f, .035f, "#8E7755");
            Ball(tx, ty, z + .18f, size, size * .82f, .045f, autumn ? "#D6A953" : "#89B160");
            Ball(tx + size * .2f, ty + size * .11f, z + .21f, size * .64f, size * .66f, .045f, autumn ? "#E8BF5E" : "#ADC27D");
        }
        for (int i = 0; i <= 3; i++) Box(x - w / 2 + w * i / 3, y, z + .26f, .10f, h + .12f, .15f, Navy);
        for (int i = 0; i <= 2; i++) Box(x, y - h / 2 + h * i / 2, z + .26f, w + .12f, .10f, .15f, Navy);
        Box(x, y - h / 2 - .11f, z + .27f, w + .28f, .12f, .37f, MapleLight);
    }

    static void CrossStar(float x, float y, float z, float s, string color)
    {
        Rod(x - s, y, z, x + s, y, z, .022f, color);
        Rod(x, y - s, z, x, y + s, z, .022f, color);
        Rod(x - s * .58f, y - s * .58f, z, x + s * .58f, y + s * .58f, z, .015f, color);
        Rod(x - s * .58f, y + s * .58f, z, x + s * .58f, y - s * .58f, z, .015f, color);
    }

    // A dimensional handmade star with folded spokes and a wire silhouette.
    static void Star(float x, float y, float z, float r, string color)
    {
        float previousX = x;
        float previousY = y + r;
        Ball(x, y, z + .03f, r * .82f, r * .82f, .11f, color);
        for (int i = 1; i <= 10; i++)
        {
            double a = Math.PI / 2 - Math.PI * i / 5;
            float rr = i % 2 == 0 ? r : r * .45f;
            float nx = x + rr * (float)Math.Cos(a);
            float ny = y + rr * (float)Math.Sin(a);
            Rod(previousX, previousY, z, nx, ny, z, r * .09f, color);
            if (i % 2 == 0) Rod(x, y, z + .05f, nx, ny, z, r * .15f, color);
            previousX = nx; previousY = ny;
        }
    }

    static void Ring(float x, float y, float z, float rx, float ry, float tilt, int segments, float tube, string color)
    {
        // An ellipse lying around a planet with depth tilt, viewed from the front.
        for (int i = 0; i < segments; i++)
        {
            double a = 2 * Math.PI * i / segments, b = 2 * Math.PI * (i + 1) / segments;
            Rod(x + rx * (float)Math.Cos(a), y + ry * (float)Math.Sin(a) + tilt * (float)Math.Cos(a), z + .10f * (float)Math.Sin(a),
                x + rx * (float)Math.Cos(b), y + ry * (float)Math.Sin(b) + tilt * (float)Math.Cos(b), z + .10f * (float)Math.Sin(b), tube, color);
        }
    }

    static void Plant(float x, float y, float z, float scale, string pot)
    {
        Ball(x, y + .14f * scale, z, .48f * scale, .30f * scale, .48f * scale, pot);
        Ball(x, y + .29f * scale, z, .52f * scale, .13f * scale, .52f * scale, pot);
        Ball(x, y + .35f * scale, z, .40f * scale, .06f * scale, .40f * scale, "#776148");
        for (int i = 0; i < 5; i++)
        {
            double a = i * Math.PI * 2 / 5;
            float dx = (float)Math.Cos(a) * .29f * scale, dz = (float)Math.Sin(a) * .20f * scale;
            float dy = (i % 2 == 0 ? .73f : .84f) * scale;
            Rod(x, y + .34f * scale, z, x + dx, y + dy, z + dz, .027f * scale, LeafDark);
            Ball(x + dx, y + dy, z + dz, .39f * scale, .24f * scale, .25f * scale, i % 2 == 0 ? Leaf : LeafLight);
        }
        Ball(x, y + .94f * scale, z, .29f * scale, .34f * scale, .25f * scale, LeafLight);
    }

    static void Bookcase(float x, float z, float w, float h, int shelves)
    {
        Box(x, h / 2, z - .34f, w, h, .15f, MapleDark);
        Box(x - w / 2 + .065f, h / 2, z, .13f, h, .8f, Maple);
        Box(x + w / 2 - .065f, h / 2, z, .13f, h, .8f, Maple);
        float size = h / shelves;
        for (int row = 0; row <= shelves; row++)
            Box(x, row * size + .055f, z, w, .11f, .82f, MapleLight);
        for (int row = 0; row < shelves; row++)
        {
            int count = (int)(w / .23f);
            float width = (w - .25f) / count;
            for (int col = 0; col < count; col++)
            {
                float ht = size * (.56f + .10f * ((row * 3 + col) % 3));
                float bx = x - w / 2 + .15f + (col + .5f) * width;
                Box(bx, row * size + .12f + ht / 2, z + .11f, width * .89f, ht, .44f, Books[(col * 3 + row * 5) % Books.Length]);
                if (col % 3 == 1) Box(bx, row * size + .2f, z + .345f, width * .74f, .055f, .025f, Cream);
            }
        }
    }

    static void Backpack(float x, float y, float z, string color)
    {
        Ball(x, y + .25f, z, .48f, .52f, .31f, color);
        Box(x, y + .11f, z + .13f, .33f, .18f, .13f, color);
        Box(x, y + .20f, z + .205f, .31f, .035f, .025f, Cream);
        Rod(x - .10f, y + .51f, z, x + .10f, y + .51f, z, .035f, Navy);
    }

    static void Cubby(float x, float z, int count)
    {
        float width = count * .72f + .12f;
        Box(x, .52f, z - .31f, width, 1.04f, .13f, MapleDark);
        Box(x, .1f, z, width, .20f, .72f, Maple);
        Box(x, 1.08f, z, width + .10f, .13f, .82f, MapleLight);
        for (int i = 0; i <= count; i++) Box(x - width / 2 + .066f + i * .72f, .61f, z, .12f, 1.02f, .75f, Maple);
        for (int i = 0; i < count; i++)
        {
            float bx = x - width / 2 + .43f + i * .72f;
            Backpack(bx, .20f, z + .18f, Bags[i % Bags.Length]);
            Box(bx, .93f, z + .12f, .41f, .08f, .34f, Cream);
        }
    }

    static void Desk(float x, float z)
    {
        Box(x, .72f, z, 1.43f, .12f, .79f, MapleLight);
        for (int i = -1; i <= 1; i += 2)
            for (int j = -1; j <= 1; j += 2)
                Rod(x + i * .56f, .08f, z + j * .28f, x + i * .56f, .68f, z + j * .28f, .055f, Navy);
        Box(x, .57f, z - .12f, 1.16f, .22f, .55f, Maple);
        Box(x - .24f, .81f, z, .45f, .055f, .31f, "#FBEABA");
        Rod(x + .10f, .82f, z - .1f, x + .37f, .82f, z + .10f, .023f, Coral);
        Chair(x, z + .80f, Teal);
    }

    static void Chair(float x, float z, string color)
    {
        Box(x, .39f, z, .64f, .12f, .53f, color);
        Ball(x, .73f, z + .20f, .68f, .55f, .18f, color);
        for (int i = -1; i <= 1; i += 2)
            for (int j = -1; j <= 1; j += 2)
                Rod(x + i * .25f, .04f, z + j * .19f, x + i * .25f, .37f, z + j * .19f, .042f, Navy);
    }

    static void Couch(float x, float z, float w)
    {
        Box(x, .13f, z, w, .24f, 1.02f, Maple);
        Ball(x, .42f, z + .04f, w * .94f, .29f, .87f, Teal);
        Box(x, .68f, z - .37f, w * .97f, .55f, .25f, DeepTeal);
        Ball(x - w / 2 + .13f, .56f, z, .26f, .64f, 1.02f, Teal);
        Ball(x + w / 2 - .13f, .56f, z, .26f, .64f, 1.02f, Teal);
        for (int i = 0; i < 3; i++)
            Ball(x + w * (-.28f + i * .28f), .71f, z - .19f, .52f, .49f, .27f, i == 1 ? Cream : Gold);
    }

    static void Classroom(float cx)
    {
        Frame(cx - 1.5f, 2.78f, -4.78f, 6.1f, 2.35f, "#244A40");
        float chalkZ = -4.62f;
        Ball(cx - 3.55f, 3.03f, chalkZ, .29f, .29f, .055f, Cream);
        for (int i = 0; i < 3; i++)
            Rod(cx - 3.47f, 3.08f + i * .05f, chalkZ, cx - 1.4f + i * .30f, 3.60f + i * .11f, chalkZ, .024f, Gold);
        Ball(cx + .42f, 2.56f, chalkZ, .61f, .61f, .07f, "#D6BA83");
        Ring(cx + .42f, 2.56f, chalkZ + .05f, .62f, .13f, .18f, 14, .016f, Cream);
        CrossStar(cx - 3.8f, 3.65f, chalkZ, .15f, Cream);
        CrossStar(cx - 2.6f, 2.55f, chalkZ, .14f, Cream);
        CrossStar(cx -.8f, 3.23f, chalkZ, .17f, Cream);
        CrossStar(cx + .85f, 3.62f, chalkZ, .11f, Cream);
        CrossStar(cx - .28f, 2.15f, chalkZ, .12f, Cream);
        Box(cx - 1.5f, 1.53f, -4.53f, 6.1f, .09f, .31f, MapleLight);
        Box(cx - .85f, 1.62f, -4.5f, .26f, .07f, .11f, Cream);

        // The wall-hung art-show display.
        Rod(cx - 4.8f, 4.53f, -4.52f, cx + 1.6f, 4.39f, -4.52f, .025f, Gold);
        for (int i = 0; i < 3; i++) Star(cx - 4.55f + i * 2.36f, 4.22f, -4.47f, .25f, Gold);
        for (int i = 0; i < 2; i++)
        {
            float px = cx - 3.46f + i * 2.36f;
            Box(px, 4.17f, -4.53f, .70f, .61f, .06f, "#EBDDB5");
            Ball(px, 4.17f, -4.47f, .36f, .36f, .035f, i == 0 ? "#7AB6C0" : Coral);
        }

        Window(cx + 4.65f, 3.32f, 3.44f, 2.55f, false);
        Bookcase(cx - 5.65f, -4.22f, 1.84f, 2.92f, 3);
        Plant(cx - 5.58f, 3.02f, -4.24f, .72f, "#B77840");
        Bookcase(cx + 5.61f, -4.19f, 1.75f, 1.56f, 2);
        Plant(cx + 5.6f, 1.67f, -4.12f, .69f, Coral);
        Box(cx - 3.43f, .018f, -3.31f, 4.25f, .036f, 2.2f, "#678B88");
        Desk(cx - 4.52f, -3.39f); Desk(cx - 2.74f, -3.39f);

        // Miss Peters' desk, lamp and supplies.
        Box(cx + 2.9f, .87f, -3.49f, 2.55f, .16f, 1.05f, MapleLight);
        Box(cx + 2.9f, .45f, -3.49f, 2.28f, .82f, .79f, Maple);
        Box(cx + 2.37f, .43f, -3.08f, .90f, .63f, .045f, MapleDark);
        Box(cx + 3.45f, .43f, -3.08f, .90f, .63f, .045f, MapleDark);
        Box(cx + 2.37f, .43f, -3.04f, .78f, .53f, .045f, Maple);
        Box(cx + 3.45f, .43f, -3.04f, .78f, .53f, .045f, Maple);
        Ball(cx + 2.04f, 1.01f, -3.63f, .42f, .10f, .42f, Navy);
        Rod(cx + 2.04f, 1.01f, -3.63f, cx + 2.04f, 1.55f, -3.68f, .055f, Navy);
        Ball(cx + 2.04f, 1.57f, -3.68f, .56f, .30f, .46f, Gold);
        Box(cx + 3.42f, .99f, -3.43f, .64f, .09f, .42f, Coral);
        Box(cx + 3.45f, 1.08f, -3.43f, .57f, .09f, .38f, Teal);
        Plant(cx + 3.87f, .96f, -3.81f, .51f, Gold);
    }

    static void Commons(float cx)
    {
        // Warm brick pillars and glazing break up the long activity commons wall.
        Window(cx - 3.8f, 2.70f, 4.6f, 3.43f, false);
        Window(cx + 3.8f, 2.70f, 4.6f, 3.43f, true);
        for (int i = 0; i < 5; i++)
        {
            float y=.45f+i*.78f;
            Box(cx, y, -4.82f, 1.55f, .055f, .07f, "#BA946F");
            Box(cx - 6.42f, y, -4.82f, .55f, .055f, .07f, "#BA946F");
            Box(cx + 6.42f, y, -4.82f, .55f, .055f, .07f, "#BA946F");
        }
        Box(cx, 4.70f, -4.44f, 13.6f, .24f, .27f, MapleDark);
        for (int i = -1; i <= 1; i += 2)
        {
            Rod(cx + i * .28f, 4.64f, -4.42f, cx + i * 2.6f, 3.42f, -4.42f, .09f, Maple);
            Box(cx + i * 4.70f, 4.60f, -4.27f, .62f, .32f, .32f, Maple);
            Rod(cx + i * 4.70f, 4.59f, -4.23f, cx + i * 4.70f, 4.25f, -4.08f, .046f, Navy);
            Ball(cx + i * 4.70f, 4.19f, -4.07f, .75f, .28f, .72f, Cream);
        }

        // Comets pennant: fan of gold trails and a folded-star motif.
        Box(cx, 3.45f, -4.42f, 1.86f, 2.23f, .09f, Navy);
        Box(cx, 4.58f, -4.35f, 2.04f, .11f, .17f, Gold);
        Box(cx - .87f, 3.45f, -4.35f, .11f, 2.23f, .11f, Gold);
        Box(cx + .87f, 3.45f, -4.35f, .11f, 2.23f, .11f, Gold);
        Star(cx + .30f, 3.76f, -4.26f, .43f, Gold);
        for (int i=0;i<3;i++)
            Rod(cx - .62f, 2.74f + i * .21f, -4.28f, cx + .15f, 3.58f + i * .10f, -4.28f, .055f, Gold);

        Cubby(cx - 5.0f, -3.59f, 4);
        Cubby(cx, -3.62f, 4);
        Cubby(cx + 5.0f, -3.59f, 4);
        Couch(cx - 2.57f, -3.49f, 1.55f);
        Couch(cx + 2.57f, -3.49f, 1.55f);
        Plant(cx - 5.88f, 1.15f, -3.58f, .80f, Teal);
        Plant(cx + .90f, 1.15f, -3.68f, .78f, "#BE9753");
        Plant(cx + 5.80f, 1.15f, -3.58f, .85f, Gold);
        Ball(cx - 4.62f, 1.58f, -3.57f, .64f, .64f, .64f, "#599DAD");
        Ball(cx - 4.80f, 1.69f, -3.29f, .22f, .25f, .06f, LeafLight);
        Ball(cx - 4.44f, 1.45f, -3.29f, .18f, .25f, .06f, LeafLight);
        Rod(cx - 4.62f, 1.16f, -3.57f, cx - 4.62f, 1.31f, -3.57f, .06f, Navy);
        Box(cx - .88f, 1.21f, -3.56f, .65f, .12f, .43f, Coral);
        Box(cx - .82f, 1.34f, -3.56f, .57f, .12f, .38f, Teal);
        Box(cx + 4.55f, 1.34f, -3.59f, .45f, .40f, .45f, MapleLight);
        Ball(cx + 4.55f, 1.39f, -3.34f, .16f, .16f, .06f, Navy);
        Rod(cx + 4.24f, 1.52f, -3.59f, cx + 4.55f, 1.83f, -3.59f, .075f, MapleDark);
        Rod(cx + 4.55f, 1.83f, -3.59f, cx + 4.86f, 1.52f, -3.59f, .075f, MapleDark);
        Box(cx, .018f, -3.05f, 8.8f, .036f, 1.80f, "#648A86");
    }

    static void Library(float cx)
    {
        Bookcase(cx - 5.62f, -4.19f, 2.13f, 3.29f, 4);
        Bookcase(cx - 3.31f, -4.19f, 2.13f, 2.78f, 3);
        Bookcase(cx + 3.52f, -4.19f, 1.94f, 2.42f, 3);
        Window(cx + 5.46f, 3.35f, 2.18f, 2.52f, true);
        Plant(cx - 5.66f, 3.40f, -4.16f, .75f, Gold);
        Plant(cx + 3.52f, 2.52f, -4.17f, .75f, "#B17D4A");

        // A reading alcove with a timber arch, little lights and starry backing.
        float nx=cx+.08f, nz=-4.48f;
        Box(nx, 1.34f, nz, 3.82f, 2.58f, .24f, Navy);
        Ball(nx, 2.40f, nz, 3.82f, 2.34f, .24f, Navy);
        Rod(nx-1.95f, .16f, nz+.27f, nx-1.95f, 2.48f, nz+.27f, .14f, MapleLight);
        Rod(nx+1.95f, .16f, nz+.27f, nx+1.95f, 2.48f, nz+.27f, .14f, MapleLight);
        for (int i=0;i<12;i++)
        {
            double a=i*Math.PI/12, b=(i+1)*Math.PI/12;
            float ax=nx+1.95f*(float)Math.Cos(a), ay=2.48f+1.16f*(float)Math.Sin(a);
            float bx=nx+1.95f*(float)Math.Cos(b), by=2.48f+1.16f*(float)Math.Sin(b);
            Rod(ax,ay,nz+.27f,bx,by,nz+.27f,.14f,MapleLight);
            if(i%2==0) Ball(ax,ay,nz+.40f,.13f,.13f,.11f,Gold);
        }
        CrossStar(nx-1.14f,2.66f,nz+.14f,.15f,Gold);
        CrossStar(nx-.46f,3.02f,nz+.14f,.13f,Gold);
        CrossStar(nx+.28f,2.45f,nz+.14f,.19f,Gold);
        CrossStar(nx+1.10f,2.69f,nz+.14f,.11f,Gold);
        Box(nx,.13f,-3.71f,3.91f,.26f,1.59f,Maple);
        Box(nx,.28f,-3.71f,3.68f,.08f,1.43f,Teal);
        Couch(nx,-3.73f,3.32f);
        Chair(cx+5.33f,-3.47f,Teal);
        Plant(cx+6.07f,0,-3.63f,1.06f,"#BC974D");
        Box(cx+4.53f,.44f,-3.66f,.50f,.88f,.52f,Maple);
        Box(cx+4.53f,.91f,-3.66f,.72f,.12f,.68f,MapleLight);
        Box(cx+4.53f,1.00f,-3.66f,.47f,.07f,.38f,Coral);

        // An orrery is suspended above the back wall, safely behind the walking strip.
        Rod(cx-5.87f,4.74f,-3.96f,cx+5.87f,4.74f,-3.96f,.056f,Gold);
        Planet(cx-4.65f,4.20f,-3.96f,.40f,"#D29756",false);
        Planet(cx-2.60f,4.05f,-3.96f,.67f,"#528FAF",false);
        Planet(cx-.70f,4.20f,-3.96f,.44f,Coral,false);
        Planet(cx+1.25f,4.02f,-3.96f,.82f,"#D0A479",true);
        Planet(cx+3.27f,4.08f,-3.96f,.65f,"#9FBFC6",false);
        Planet(cx+5.12f,4.14f,-3.96f,.48f,"#728CB9",false);
        Ball(cx-2.72f,4.13f,-3.64f,.22f,.27f,.06f,LeafLight);
        Ball(cx-2.45f,3.94f,-3.65f,.19f,.14f,.06f,Leaf);
        CrossStar(cx-4.88f,3.92f,-4.53f,.14f,Gold);
        CrossStar(cx+4.61f,3.81f,-4.53f,.14f,Gold);
    }

    static void Planet(float x,float y,float z,float d,string color,bool ring)
    {
        Rod(x,y+d/2,z,x,4.75f,z,.018f,Gold);
        Ball(x,y,z,d,d,d,color);
        if(ring) Ring(x,y,z,d*.85f,d*.18f,d*.18f,18,.025f,Gold);
    }

    static void Courtyard(float cx)
    {
        Box(cx,-.16f,0,14,.26f,10,"#A39677");
        Box(cx+11,-.21f,-3,9,.28f,20,"#96B467");
        for(int j=0;j<7;j++){
            float x=cx+7.45f+j*1.22f;
            Box(x,.72f,-4.6f,.12f,1.55f,.12f,Cream);
            Box(x+.6f,1.06f,-4.6f,1.22f,.14f,.09f,Cream);
            Box(x+.6f,.54f,-4.6f,1.22f,.14f,.09f,Cream);
            Ball(x,.41f,-3.8f,1.8f,1.14f,1.35f,j%2==0?Leaf:LeafLight);
            if(j%3==0){Rod(x,0,-6,x,2.6f,-6,.15f,MapleDark);Ball(x,2.9f,-6,3.45f,3.8f,3,LeafDark);}
        }
        // The garden ends before the freely walkable pavement.
        Box(cx,-.035f,-3.45f,14,.07f,3.1f,"#96B467");
        for(int row=0;row<4;row++)
            for(int col=0;col<7;col++)
                Box(cx-6+col*2,-.034f,-.95f+row*1.7f,1.98f,.068f,1.68f,(row+col)%2==0?"#D0B4A0":"#DABCA5");
        Box(cx,-.09f,5,14,.18f,.10f,"#B29987");
        Box(cx,.035f,-1.86f,14,.07f,.15f,"#BEAC8E");
        // School facade and sunny blue window grid at the garden's far end.
        Box(cx,1.75f,-5.08f,14,3.5f,.34f,Brick);
        Box(cx,3.55f,-4.89f,14,.30f,.45f,DeepTeal);
        Box(cx,3.74f,-4.92f,14,.10f,.38f,"#A6B6A6");
        Window(cx-4.0f,1.88f,4.58f,2.60f,false);
        Window(cx+2.63f,1.88f,5.77f,2.60f,true);
        for(int i=0;i<5;i++) Box(cx-.98f,.35f+i*.68f,-4.83f,1.1f,.035f,.06f,"#B39574");

        Tree(cx+4.45f,-3.56f,1.0f,true);
        Tree(cx-4.78f,-4.16f,.64f,false);
        FlowerBed(cx-5.62f,-2.91f,2.13f);
        FlowerBed(cx+5.18f,-2.91f,2.84f);
        FlowerBed(cx-.36f,-4.22f,3.12f);
        Bench(cx-2.65f,-3.02f);
        Ball(cx-5.95f,.20f,-2.70f,.72f,.42f,.60f,"#B1A591");
        Ball(cx+3.87f,.19f,-2.74f,.88f,.38f,.55f,"#BBAE96");
        for(int i=0;i<3;i++) Box(cx-3.70f+i*.90f,.031f,-2.21f,.66f,.062f,.40f,"#D8C7A9");
    }

    static void Tree(float x,float z,float scale,bool autumn)
    {
        string bark="#77563B";
        Rod(x,0,z,x-.10f*scale,3.20f*scale,z,.25f*scale,bark);
        for(int i=0;i<4;i++)
        {
            double a=i*Math.PI/2+.45;
            float dx=(float)Math.Cos(a)*.63f*scale, dz=(float)Math.Sin(a)*.47f*scale;
            Rod(x,.29f*scale,z,x+dx,.05f,z+dz,.14f*scale,bark);
        }
        for(int i=0;i<5;i++)
        {
            double a=i*Math.PI*2/5;
            float dx=(float)Math.Cos(a)*1.0f*scale,dz=(float)Math.Sin(a)*.68f*scale;
            float y=(3.45f+.38f*(i%3))*scale;
            Rod(x,2.04f*scale,z,x+dx,y,z+dz,.135f*scale,bark);
            Ball(x+dx,y+.40f*scale,z+dz,1.70f*scale,1.25f*scale,1.39f*scale,autumn?(i%2==0?"#D5983D":"#E5AE43"):(i%2==0?Leaf:LeafLight));
            Ball(x+dx*1.2f,y+.72f*scale,z+dz,1.22f*scale,1.0f*scale,1.06f*scale,autumn?"#F0C35C":"#A9BF65");
        }
        Ball(x,4.68f*scale,z,1.65f*scale,1.45f*scale,1.45f*scale,autumn?"#EAB348":"#8EAD55");
    }

    static void FlowerBed(float x,float z,float w)
    {
        Ball(x,.04f,z,w,.09f,1.08f,"#795A3E");
        for(int i=0;i<5;i++)
        {
            float fx=x-w*.42f+w*i*.21f, fz=z+((i%2==0)?-.19f:.14f);
            Ball(fx,.22f,fz,.49f,.44f,.52f,i%2==0?LeafDark:Leaf);
            Ball(fx+.10f,.28f,fz+.17f,.32f,.38f,.30f,LeafLight);
            float y=.45f+(i%3)*.09f;
            Rod(fx,.18f,fz,fx,y,fz,.026f,LeafDark);
            Ball(fx,y,fz,.31f,.16f,.29f,i%3==0?Cream:i%3==1?Gold:Coral);
            Ball(fx,y+.065f,fz+.03f,.105f,.065f,.105f,"#8B612D");
        }
    }

    static void Bench(float x,float z)
    {
        for(int i=-1;i<=1;i+=2)
        {
            Rod(x+i*.73f,.04f,z-.27f,x+i*.73f,.45f,z-.27f,.065f,Navy);
            Rod(x+i*.73f,.04f,z+.28f,x+i*.73f,.45f,z+.28f,.065f,Navy);
            Rod(x+i*.73f,.43f,z-.25f,x+i*.73f,.98f,z-.34f,.055f,Navy);
            Rod(x+i*.81f,.66f,z-.32f,x+i*.81f,.66f,z+.30f,.055f,Navy);
        }
        for(int i=0;i<3;i++) Box(x,.47f,z-.25f+i*.24f,1.76f,.09f,.21f,MapleLight);
        for(int i=0;i<3;i++) Box(x,.62f+i*.16f,z-.30f,1.76f,.13f,.09f,MapleLight);
    }
}
