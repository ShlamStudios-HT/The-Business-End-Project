using UnityEngine;
using UnityEngine.UI;

public class CutsceneImageShower : MonoBehaviour
{
    public Image cutsceneImage; // The image to display fullscreen
    private bool isCutsceneActive = false;

    void Start()
    {
        if (cutsceneImage != null)
        {
            // Initially hide the cutscene image
            cutsceneImage.gameObject.SetActive(false);

            // Scale the image to fullscreen
            RectTransform rectTransform = cutsceneImage.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }
        }
    }

    void Update()
    {
        // Check for spacebar press to close the cutscene image
        if (isCutsceneActive && Input.GetKeyDown(KeyCode.Space))
        {
            HideCutsceneImage();
        }
    }

    // Method to show the cutscene image fullscreen
    public void ShowCutsceneImage()
    {
        if (cutsceneImage != null)
        {
            cutsceneImage.gameObject.SetActive(true);
            isCutsceneActive = true;
        }
    }

    // Method to hide the cutscene image
    private void HideCutsceneImage()
    {
        if (cutsceneImage != null)
        {
            cutsceneImage.gameObject.SetActive(false);
            isCutsceneActive = false;
        }
    }
}




