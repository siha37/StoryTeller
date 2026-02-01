using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FadeInFadeOut : MonoBehaviour
{
    // Start is called before the first frame update
    public float FadeSpeed = 0.005f;
    public float PlusValue = 0.1f;
    public TextMeshProUGUI TextLabel;

    void Start()
    {
        TextLabel = this.GetComponent<TextMeshProUGUI>();
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        for (float i = 1; i >= 0; i -= PlusValue)
        {
            TextLabel.color = new Color(TextLabel.color.r, TextLabel.color.g, TextLabel.color.b, i);
            yield return new WaitForSeconds(FadeSpeed);
        }
        StartCoroutine(FadeOut());
    }
    IEnumerator FadeOut()
    {
        for (float i = 0; i <= 1; i += PlusValue)
        {
            TextLabel.color = new Color(TextLabel.color.r, TextLabel.color.g, TextLabel.color.b, i);
            yield return new WaitForSeconds(FadeSpeed);
        }
        StartCoroutine(FadeIn());
    }
}
