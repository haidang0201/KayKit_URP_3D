using UnityEngine;

public class PlacementValidator : MonoBehaviour
{
    private MeshRenderer[] renderers;
    private int overlapCount = 0;

    void Awake() => renderers = GetComponentsInChildren<MeshRenderer>();

    public bool CanPlace() => overlapCount == 0; // Trả về true nếu không chạm ai

    public void SetVisual(bool isValid)
    {
        // Xanh nếu đặt được, Đỏ nếu vướng
        Color c = isValid ? Color.green : Color.red;
        foreach (var r in renderers)
        {
            foreach (var mat in r.materials) mat.color = c;
        }
    }

    public void ResetVisual()
    {
        foreach (var r in renderers)
        {
            foreach (var mat in r.materials) mat.color = Color.white;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Building")) overlapCount++;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Building")) overlapCount--;
    }
}