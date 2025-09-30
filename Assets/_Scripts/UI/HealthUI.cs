using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Image heartImage;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    public void SetFull(bool isFull)
    {
        heartImage.sprite = isFull ? fullHeartSprite : emptyHeartSprite;
    }
}
