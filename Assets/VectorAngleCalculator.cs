using UnityEngine;

public class VectorAngleCalculator : MonoBehaviour
{
    private float calculatedAngle;
    private Vector3 vectorA = new Vector3(1f, 5f, -7f);
    private Vector3 vectorB = new Vector3(1f, 0f, -1f);

    void Start()
    {
        calculatedAngle = Vector3.Angle(vectorA, vectorB);
        Debug.Log($"Кут обчислено: {calculatedAngle} градусів.");
    }

    void OnGUI()
    {
        
        GUIStyle style = new GUIStyle();
        style.fontSize = 24;
        style.normal.textColor = Color.yellow; 

        GUI.Label(new Rect(20, 20, 500, 50), $"Кут між {vectorA} та {vectorB}: {calculatedAngle:F2} градусів", style);
    }
}
