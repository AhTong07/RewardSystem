using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public RewardManager rewardManager;
    public GameObject indicator;

    private bool playerInside = false;

    void Start()
    {
        indicator.SetActive(false);
    }

    void Update()
    {
        // Press E to trigger when inside
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            rewardManager.TriggerRewardSequence();
            Destroy(gameObject); // Remove trigger after use
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            indicator.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            indicator.SetActive(false);
        }
    }
}