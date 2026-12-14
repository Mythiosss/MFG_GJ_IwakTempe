using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BallPath : MonoBehaviour
{
    const float SameRowTolerance = 0.05f;

    public float airtime = 0.18f;
    public float Arch = 0.35f;
    public float Speed = 1f;
    public float dropTime = 0.35f;
    [HideInInspector] public float fallTime;
    [HideInInspector] public float delay;

    static GameObject board;
    static Catcher[] pockets;
    static Vector2 topPin;
    static float pinSpacing;
    static float rowHeight;
    static float pinRadius;
    static int rows;

    Ball ball;
    Vector2 colliderOffset;
    float ballRadius;
    Vector2 from;
    Vector2 to;
    float progress;
    int row;
    int column;
    bool firstDrop = true;
    bool headingToPocket;

    void Start()
    {
        if (board == null || !board.activeInHierarchy) FindBoard();
        if (fallTime > 0f) airtime = (fallTime - dropTime) / rows;

        ball = GetComponent<Ball>();

        CircleCollider2D body = GetComponentInChildren<CircleCollider2D>();
        if (body != null)
        {
            ballRadius = body.radius * body.transform.lossyScale.x;
            colliderOffset = body.transform.TransformPoint(body.offset) - transform.position;
        }

        to = RestingOnPin(0, 0);
        from = new Vector2(to.x, transform.position.y + colliderOffset.y);
        MoveTo(from);
    }

    void Update()
    {
        if (Daymanager.Paus) return;
        if (delay > 0f)
        {
            delay -= Time.deltaTime;
            return;
        }

        progress += Time.deltaTime * Speed / (firstDrop ? dropTime : airtime);
        if (progress < 1f)
        {
            MoveTo(firstDrop ? FallPoint() : BouncePoint());
            return;
        }

        MoveTo(to);
        firstDrop = false;

        if (headingToPocket)
        {
            pockets[column].pay(ball);
            Destroy(gameObject);
            return;
        }

        BounceOffPin();
    }

    void MoveTo(Vector2 colliderPosition) => transform.position = colliderPosition - colliderOffset;

    Vector2 FallPoint() => Vector2.Lerp(from, to, progress * progress);

    Vector2 BouncePoint() =>
        Vector2.Lerp(from, to, progress) + Vector2.up * (Arch * 4f * progress * (1f - progress));

    void BounceOffPin()
    {
        FlashPin(row, column);

        if (Random.value >= 0.5f) column++;
        from = to;
        progress = 0f;

        if (row == rows - 1)
        {
            headingToPocket = true;
            to = pockets[column].transform.position;
        }
        else
        {
            row++;
            to = RestingOnPin(row, column);
        }
    }

    static Vector2 PinPosition(int pinRow, int pinColumn) =>
        topPin + new Vector2((pinColumn - pinRow / 2f) * pinSpacing, -pinRow * rowHeight);

    Vector2 RestingOnPin(int pinRow, int pinColumn) =>
        PinPosition(pinRow, pinColumn) + Vector2.up * (pinRadius + ballRadius);

    static void FlashPin(int pinRow, int pinColumn)
    {
        Collider2D pin = Physics2D.OverlapPoint(PinPosition(pinRow, pinColumn));
        if (pin != null && pin.TryGetComponent(out Hitflash flash)) flash.Flash();
    }

    static void FindBoard()
    {
        board = GameObject.Find("board");
        List<Vector2> pins = new List<Vector2>();
        foreach (Transform child in board.transform)
        {
            if (child.name != "Obstacle") continue;

            pins.Add(child.position);
            if (child.TryGetComponent(out CircleCollider2D pin)) pinRadius = pin.radius * child.lossyScale.x;
        }

        List<float> rowYs = new List<float>();
        foreach (Vector2 pin in pins.OrderByDescending(p => p.y))
        {
            if (rowYs.Count == 0 || rowYs[rowYs.Count - 1] - pin.y >= SameRowTolerance) rowYs.Add(pin.y);
        }
        rows = rowYs.Count;
        rowHeight = rowYs[0] - rowYs[1];
        topPin = pins.First(p => Mathf.Abs(p.y - rowYs[0]) < SameRowTolerance);

        List<float> bottomXs = pins.Where(p => Mathf.Abs(p.y - rowYs[rows - 1]) < SameRowTolerance).Select(p => p.x).ToList();
        pinSpacing = (bottomXs.Max() - bottomXs.Min()) / (rows - 1);

        pockets = FindObjectsByType<Catcher>(FindObjectsSortMode.None).OrderBy(c => c.transform.position.x).ToArray();
    }
}
