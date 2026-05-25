using UnityEngine;
using UnityEngine.UI;

public class FullScreenRenderTexture : MonoBehaviour
{
    public Camera renderCamera;
    public RawImage displayImage;

    private RenderTexture renderTexture;

    void Start()
    {
        AdjustRenderTexture();
    }

    void Update()
    {
        // Adjust the render texture if the screen size changes
        if (renderTexture.width != Screen.width || renderTexture.height != Screen.height)
        {
            //AdjustRenderTexture();
        }
    }

    void AdjustRenderTexture()
    {
        // Release the old render texture if it exists
        if (renderTexture != null)
        {
            renderTexture.Release();
        }

        // Create a new render texture with the screen size
        renderTexture = new RenderTexture(Screen.width, Screen.height, 24);
        renderCamera.targetTexture = renderTexture;

        // Apply the render texture to the Raw Image UI element
        displayImage.texture = renderTexture;
    }
    void OnRectTransformDimensionsChange()
    {
        AdjustRenderTexture();
    }
}
