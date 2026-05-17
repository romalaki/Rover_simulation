using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "RoverSettings", menuName = "Rover/Settings")]
public class RoverSettings : ScriptableObject
{
    public float moveSpeed     = 5f;
    public float rotationSpeed = 90f;
    public float maxSlopeAngle = 45f;
}