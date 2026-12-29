using UnityEngine;
using UnityEngine.UI;

public class PowerMeter : MonoBehaviour
{
    [SerializeField] private Image meterImage;
    [SerializeField] private PlayerThrow playerThrow;

    private void Awake()
    {
        meterImage = GetComponentInChildren<Image>();
        playerThrow = GetComponentInParent<PlayerThrow>();
    }
    public void InitializePlayerThrow(PlayerThrow playerThrowScript)
    {
        playerThrow = playerThrowScript;
    }
    private void Start()
    {
        meterImage.fillAmount = 0f;
    }

    private void Update()
    {
        meterImage.fillAmount = playerThrow.throwPower / playerThrow.maxPower;
    }
}
