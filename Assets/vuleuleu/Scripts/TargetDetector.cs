// Script này gắn vào NPC (tìm target theo layer trong 3D)

using UnityEngine;

public class TargetDetector : MonoBehaviour
{
    public float detectRange = 5f;      // bán kính phát hiện
    public LayerMask targetLayer;       // layer target

    public Transform currentTarget;     // target hiện tại

    void Update()
    {
        Detect();
    }

    // tìm target gần nhất
    void Detect()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectRange, targetLayer);

        float minDist = Mathf.Infinity;
        Transform nearest = null;

        foreach (Collider hit in hits)
        {
            float dist = Vector3.Distance(transform.position, hit.transform.position);

            if (dist < minDist)
            {
                minDist = dist;
                nearest = hit.transform;
            }
        }

        currentTarget = nearest;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; // vùng detect
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}