using TMPro;
using UnityEngine;

public class MoneyPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private AudioSource sound;
    [SerializeField] private float soundGap = 0.08f;
    [SerializeField] private float life = 0.8f;
    [SerializeField] private float drift = 0.35f;

    private static float lastSound;
    private float age;

    public void Show(double amount)
    {
        text.text = "+" + CurrencyUI.Money(amount);
        if (Mathf.Abs(Time.unscaledTime - lastSound) < soundGap) return;
        lastSound = Time.unscaledTime;
        sound.Play();
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.down * (drift / life * Time.deltaTime);
        text.alpha = Mathf.Clamp01((life - age) / (life * 0.4f));
        if (age >= life) Destroy(gameObject);
    }
}
