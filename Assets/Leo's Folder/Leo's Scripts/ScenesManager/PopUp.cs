using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI popUpText;
    public string text;
    void Start()
    {
        popUpText.text = text;
    }
}
