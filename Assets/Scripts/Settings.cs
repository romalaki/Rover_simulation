using System;
using TMPro;
using UnityEngine;

public class Settings : MonoBehaviour
{
    [SerializeField] private TMP_InputField speed;
    [SerializeField] private TMP_InputField rotateSpeed;
    [SerializeField] private TextMeshProUGUI speed_placeholder;
    [SerializeField] private TextMeshProUGUI rotateSpeed_placeholder;
    [SerializeField] private RoverSettings roverSettings;

    public void Clear()
    {
        speed.text = "";
        rotateSpeed.text = "";
        speed_placeholder.text = "Speed ("+roverSettings.moveSpeed+"): ";
        rotateSpeed_placeholder.text = "Rotation Speed ("+roverSettings.rotationSpeed+"): ";
    }
}
