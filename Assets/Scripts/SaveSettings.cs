using TMPro;
using UnityEngine;

public class SaveSettings : MonoBehaviour
{
    [SerializeField] private TMP_InputField speed_text;
    [SerializeField] private TMP_InputField rotateSpeed_text;
    [SerializeField] private RoverSettings roverSettings;

    public void Save()
    {
        speed_text.text.Trim();
        if (!string.IsNullOrEmpty(speed_text.text))
        {
            int speed;
            speed = int.Parse(speed_text.text);
            
            if (speed > 0 &&  speed < 100)
                roverSettings.moveSpeed = speed;
        }
        
        rotateSpeed_text.text.Trim();
        if (!string.IsNullOrEmpty(rotateSpeed_text.text))
        {
            int speed;
            speed = int.Parse(rotateSpeed_text.text);
            
            if (speed > 0 &&  speed < 300)
                roverSettings.rotationSpeed = speed;
        }
    }
}
