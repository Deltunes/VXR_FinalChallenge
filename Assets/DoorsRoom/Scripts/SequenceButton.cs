using UnityEngine;

public class SequenceButton : MonoBehaviour
{
    public string buttonID;

    public PuzzleProg progression;

    [Header("Button Movement")]
    public float pressDistance = 0.02f;

    [Header("Button Lighting")]
    public Renderer buttonRenderer;

    public Color pressedEmissionColor = Color.green;

    public float emissionIntensity = 2f;

    private bool isPressed = false;

    private Vector3 originalPosition;

    private Material buttonMaterial;

    private Color originalEmissionColor;

    private bool hadEmissionKeyword;

    private bool hasEmissionProperty;

    [SerializeField] AudioSource buttonSound;

    private void Start()
    {
        originalPosition = transform.localPosition;

        // Get the button's renderer
        if (buttonRenderer == null)
        {
            buttonRenderer = GetComponent<Renderer>();
        }

        if (buttonRenderer != null)
        {
            // Create an individual material instance
            buttonMaterial = buttonRenderer.material;

            hasEmissionProperty =
                buttonMaterial.HasProperty("_EmissionColor");

            if (hasEmissionProperty)
            {
                // Save original lighting settings
                originalEmissionColor =
                    buttonMaterial.GetColor("_EmissionColor");

                hadEmissionKeyword =
                    buttonMaterial.IsKeywordEnabled("_EMISSION");
            }
        }
    }

    public void PressButton()
    {
        if (isPressed || progression == null)
        {
            return;
        }

        // Check with the active puzzle
        if (progression.ButtonPressed(buttonID))
        {
            isPressed = true;

            // Move button inward
            transform.localPosition =
                originalPosition +
                Vector3.down * pressDistance;

            // Turn on emission
            SetEmission(true);
            buttonSound.Play();

            Debug.Log("Button " + buttonID + " activated!");
        }
    }

    public void ResetButton()
    {
        isPressed = false;

        // Return to original position
        transform.localPosition = originalPosition;

        // Restore original lighting
        SetEmission(false);
    }

    private void SetEmission(bool enabled)
    {
        if (buttonMaterial == null || !hasEmissionProperty)
        {
            return;
        }

        if (enabled)
        {
            buttonMaterial.EnableKeyword("_EMISSION");

            buttonMaterial.SetColor(
                "_EmissionColor",
                pressedEmissionColor * emissionIntensity
            );
        }
        else
        {
            buttonMaterial.SetColor(
                "_EmissionColor",
                originalEmissionColor
            );

            if (!hadEmissionKeyword)
            {
                buttonMaterial.DisableKeyword("_EMISSION");
            }
            else
            {
                buttonMaterial.EnableKeyword("_EMISSION");
            }
        }
    }
    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Hand"))
    {
        PressButton();
    }
}
}