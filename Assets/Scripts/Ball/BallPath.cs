using UnityEngine;
using System.Collections.Generic;
public class BallPath : MonoBehaviour
{
    public float airtime = 0.18f;  
    public float Arch = 0.35f; 
    public float Speed = 1f;      

    static Vector2 topobstacle;
    static float Spacing;
    static float rowHeight;
    static int Rows;
    static float obstacleradius;

    static Catcher[] slot;

    Ball ball;
    Vector2 ofset;     
    float ballRadius;
    Vector2 from;
    
    Vector2 to;
    float t;
    int row;          
    int index;         
    bool firstDrop = true;
    bool toSlot;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (slot == null || slot.Length == 0 || slot[0] == null) boardsetup();

        ball = GetComponent<Ball>();

        CircleCollider2D c = GetComponentInChildren<CircleCollider2D>();
        if (c != null)
        {
            ballRadius = c.radius * c.transform.lossyScale.x;
            ofset = c.transform.TransformPoint(c.offset) - transform.position;
        }

        from = (Vector2)transform.position + ofset;
        row = 0;
        index = 0;
        to = Obstacletop(row, index);
    }
    // Update is called once per frame
    void Update()
    {
        if (Daymanager.Paus) return; 

        t += Time.deltaTime * Speed / airtime;

        if (t < 1f)
        {
            float arc = firstDrop ? 0f : Arch * 4f * t * (1f - t);
            Vector2 pos = Vector2.Lerp(from, to, t) + Vector2.up * arc;
            transform.position = pos - ofset;
            return;
        }


        transform.position = to - ofset;
        firstDrop = false;

        if (toSlot)
        {
            slot[index].pay(ball);
            Destroy(gameObject);
            return;
        }




        Flashobstacle(row, index);

        int dir = Random.value < 0.5f ? 0 : 1;
        index += dir;
        from = to;
        t = 0f;

        if (row == Rows - 1)
        {
           
            toSlot = true;
            to = slot[index].transform.position;
        }
        else
        {
            row++;
            to = Obstacletop(row, index);
        }
    }
    static Vector2 Obstaclecenter(int r, int j)
    {
        return topobstacle + new Vector2((j - r / 2f) * Spacing, -r * rowHeight);
    }

    Vector2 Obstacletop(int r, int j)
    {
        return Obstaclecenter(r, j) + Vector2.up * (obstacleradius + ballRadius);
    }

    static void Flashobstacle(int r, int j)
    {
        Collider2D c = Physics2D.OverlapPoint(Obstaclecenter(r, j));
        if (c == null)
        {
            return;
        }

        Hitflash flash = c.GetComponent<Hitflash>();
        if (flash != null)
        {
            flash.Flash();
        }

    }

    
    static void boardsetup()
    {
        GameObject board = GameObject.Find("board");
        List<Vector2> bord = new List<Vector2>();
        foreach (Transform child in board.transform)
        {
            if (child.name != "Obstacle")
            {
                continue;
            }

            bord.Add(child.position);

            CircleCollider2D c = child.GetComponent<CircleCollider2D>();
            if (c != null)
            {
                obstacleradius = c.radius * child.lossyScale.x;
            }
        }

       
        List<float> RowY = new List<float>();
        foreach (Vector2 p in bord)
        {
            bool found = false;
            foreach (float y in RowY)
            {
                if (Mathf.Abs(y - p.y) < 0.05f) found = true;
            }
            if (!found)
            {
                RowY.Add(p.y);
            }
        }
        RowY.Sort();
        RowY.Reverse(); 
        Rows = RowY.Count;

        rowHeight = RowY[0] - RowY[1];

        float minX = float.MaxValue;
        float Xmax = float.MinValue;
        foreach (Vector2 p in bord)
        {
            if (Mathf.Abs(p.y - RowY[0]) < 0.05f) topobstacle = p;
            if (Mathf.Abs(p.y - RowY[Rows - 1]) < 0.05f)
            {
                minX = Mathf.Min(minX, p.x);
                Xmax = Mathf.Max(Xmax, p.x);
            }
        }
        Spacing = (Xmax - minX) / (Rows - 1);

        slot = Object.FindObjectsByType<Catcher>(FindObjectsSortMode.None);

        System.Array.Sort(slot, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    }
}
