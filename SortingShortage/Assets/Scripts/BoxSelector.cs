using UnityEngine;

public class BoxSelector : MonoBehaviour
{
    public static BoxSelector selectedBox;

    private Renderer boxRenderer;
    private Color originalColor;

    void Start()
    {
        boxRenderer = GetComponent<Renderer>();
        originalColor = boxRenderer.material.color;
    }

    public void Select()
    {
        if (selectedBox != null)
        {
            selectedBox.Deselect();
        }

        selectedBox = this;
        boxRenderer.material.color = Color.white;
    }

    public void Deselect()
    {
        boxRenderer.material.color = originalColor;
    }
}