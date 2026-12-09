using System.Collections;
using UnityEngine;

// ScreenFader.cs
// Put on the inverted black sphere that is a child of the Main Camera.
// Starts fully black, then fades to clear. Call FadeIn()/FadeOut() from other scripts any time.
[RequireComponent(typeof(Renderer))]
public class ScreenFader : MonoBehaviour
{
    public float startDelay = 1f;      // seconds to stay fully black before the first fade (lets placement/loading finish)
    public float fadeDuration = 2f;    // seconds the fade takes
    public bool fadeInOnStart = true;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor"); // URP Unlit color property

    Renderer rend;
    Material mat;
    Color color;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        mat = rend.material;           // an instance, so we don't edit the material asset
        color = mat.GetColor(BaseColor);
        SetAlpha(1f);                  // start fully black
        rend.enabled = true;
    }

    IEnumerator Start()
    {
        if (!fadeInOnStart) yield break;
        yield return new WaitForSecondsRealtime(startDelay);
        yield return FadeRoutine(1f, 0f);
    }

    // Fade from black to clear.
    public void FadeIn()  { StopAllCoroutines(); StartCoroutine(FadeRoutine(GetAlpha(), 0f)); }

    // Fade from clear to black (for teleports, game over, etc.).
    public void FadeOut() { StopAllCoroutines(); rend.enabled = true; StartCoroutine(FadeRoutine(GetAlpha(), 1f)); }

    IEnumerator FadeRoutine(float from, float to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(from, to, t / fadeDuration));
            yield return null;
        }
        SetAlpha(to);

        // Fully clear: stop drawing the sphere so it costs nothing.
        if (to <= 0f) rend.enabled = false;
    }

    float GetAlpha() => color.a;

    void SetAlpha(float a)
    {
        color.a = a;
        mat.SetColor(BaseColor, color);
    }
}
