using UnityEngine;

public class ChestController : MonoBehaviour
{
    private Animator animator;
    private bool isOpen = false;

    void Start()
    {
        // Lấy component Animator được gắn trên Chest
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Nhấn phím E để tương tác
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleChest();
        }
    }

    void ToggleChest()
    {
        if (!isOpen)
        {
            // Kích hoạt animation mở rương
            animator.SetTrigger("Open");
            isOpen = true;
            Debug.Log("Rương đang mở...");
        }
        else
        {
            // Kích hoạt animation đóng rương
            animator.SetTrigger("Close");
            isOpen = false;
            Debug.Log("Rương đang đóng...");
        }
    }
}