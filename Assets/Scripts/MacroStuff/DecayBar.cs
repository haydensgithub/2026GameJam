using UnityEngine;
using UnityEngine.UI;

public class DecayBar : MonoBehaviour
{
    public float BarWidth;
    public float BarHeight;

    public RectTransform HealthImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void UpdateBar(float CurrentValue, float MaxValue)
    {
        //HealthImage.sizeDelta = new Vector2(CurrentValue / MaxValue, BarHeight);
        HealthImage.localScale = new Vector2(CurrentValue / MaxValue, 1);
    }
}
