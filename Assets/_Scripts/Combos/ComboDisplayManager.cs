using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class ComboDisplayManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _comboDisplay;

    public void UpdateComboDisplay(List<KeyCode> sequence, int index)
    {
        string display = "";
        for (int i = 0; i < sequence.Count; i++)
        {
            if (i < index)
            {
                display += "<color=green>" + sequence[i] + "</color> ";
            }
            else
            {
                display += sequence[i] + " ";
            }
        }
        _comboDisplay.text = display;
    }
}
