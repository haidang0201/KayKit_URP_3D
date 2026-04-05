// Script này gắn vào NPC (có CharacterStats + TargetDetector)

using UnityEngine;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;       // tốc độ di chuyển
    public float attackRange = 1.5f;   // tầm đánh

    private Node root;

    void Start()
    {
        CharacterStats stats = GetComponent<CharacterStats>();
        TargetDetector detector = GetComponent<TargetDetector>();

        // ===== ACTION =====
        Node move = new MoveToTarget(transform, detector, moveSpeed);
        Node attack = new Attack(detector, 10f, attackRange);
        Node skill = new Skill(detector, 25f, attackRange);
        Node flee = new Flee(transform, detector, moveSpeed);

        // ===== LOGIC =====
        // HP > 60 → đánh thường
        Node normal = new Sequence(new List<Node>
        {
            new HPAbove60(stats),
            new Selector(new List<Node> { attack, move })
        });

        // HP 30–60 → skill
        Node skillNode = new Sequence(new List<Node>
        {
            new HP30To60(stats),
            new Selector(new List<Node> { skill, move })
        });

        // HP < 30 → bỏ chạy
        Node fleeNode = new Sequence(new List<Node>
        {
            new HPBelow30(stats),
            flee
        });

        // ROOT
        root = new Selector(new List<Node>
        {
            fleeNode,
            skillNode,
            normal
        });
    }

    void Update()
    {
        root.Evaluate();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red; // vùng attack
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}