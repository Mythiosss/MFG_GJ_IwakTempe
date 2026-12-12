using UnityEngine;

public class Hitflash : MonoBehaviour
{
    public Color flashColor;
    public float Popsize;
    public float duration;

    SpriteRenderer visual;
    Transform visualTransform;
    Color Colorr;
    float timer;

    void Awake()
    {
        Transform child = transform.Find("Visual");
        if (child == null)
        {
            return;
        }

        visualTransform = child;
        visual = child.GetComponent<SpriteRenderer>();

        if (visual == null)
        {
            return;
        }

        Colorr = visual.color;
        enabled = false;


    }


    void OnCollisionEnter2D(Collision2D other)
    {
        if (visual == null)
        {
            return;
        }
        if (other.rigidbody == null)
        {
            return;
        }

        timer = 0f;
        enabled = true;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
  

    public void Flash()
    {
        if (visual == null)
        {
            return;
        }
        timer = 0f;
        enabled = true;
    }

  // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        float k = timer / duration;

        if (k >= 1f)
        {
            visual.color = Colorr;
            visualTransform.localScale = Vector3.one;
            enabled = false;
            return;
        }

        visual.color = Color.Lerp(flashColor, Colorr, k);
        float s = Mathf.Lerp(Popsize, 1f, k);
        visualTransform.localScale = new Vector3(s, s, 1f);
    }
}
