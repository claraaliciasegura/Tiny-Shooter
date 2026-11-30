using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    private Slider _slider;

    void Awake()
    {
        _slider = GetComponent<Slider>();
    }

    public void SetMaxHealth(int maxHealth)
    {
        if (_slider == null) _slider = GetComponent<Slider>();
        _slider.maxValue = maxHealth;
        _slider.value = maxHealth;
    }

    public void SetHealth(int health)
    {
        if (_slider == null) _slider = GetComponent<Slider>();
        _slider.value = health;
    }
}