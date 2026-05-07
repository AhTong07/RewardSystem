using UnityEngine;
using UnityEngine.Video;
using TMPro;

public class RewardManager : MonoBehaviour
{
    [Header("Video Settings")]
    public VideoPlayer videoPlayer;
    public GameObject videoScreen;
    public GameObject videoPlane;

    [Header("UI Elements")]
    public GameObject messageUI;
    public TextMeshProUGUI messageText;

    [Header("Reward Settings")]
    public GameObject rewardObject;
    public ParticleSystem rewardParticles;

    [Header("Shard Colors")]
    public Color[] shardColors = new Color[4]
    {
        new Color(1f, 0.2f, 0.2f),  // Red
        new Color(1f, 0.85f, 0f),   // Yellow
        new Color(0.2f, 0.4f, 1f),  // Blue
        new Color(0.2f, 0.8f, 0.3f) // Green
    };

    public string[] shardNames = { "Courage", "Light", "Calm", "Growth" };

    private int currentShard = 0;
    private bool isPlayingVideo = false;

    void Start()
    {
        videoScreen.SetActive(false);
        messageUI.SetActive(false);
        rewardObject.SetActive(false);
    }

    void Update()
    {
        // Skip video with Space key (for testing)
        if (isPlayingVideo && Input.GetKeyDown(KeyCode.Space))
        {
            SkipVideo();
        }
    }

    public void TriggerRewardSequence()
    {
        if (isPlayingVideo) return;

        StartCoroutine(PlayRewardSequence());
    }

    private System.Collections.IEnumerator PlayRewardSequence()
    {
        isPlayingVideo = true;

        // Step 1: Show transition message
        messageUI.SetActive(true);
        messageText.text = "Autism is NOT a burden...";
        messageText.color = Color.white;

        yield return new WaitForSeconds(2f);

        messageText.text = "They achieve greatness too.";

        yield return new WaitForSeconds(2f);

        // Step 2: Play video
        messageUI.SetActive(false);
        videoScreen.SetActive(true);
        videoPlane.GetComponent<Renderer>().material.color = Color.white;

        if (videoPlayer.clip != null)
        {
            videoPlayer.Play();
            yield return new WaitForSeconds((float)videoPlayer.clip.length);
        }
        else
        {
            // Placeholder if no video
            messageUI.SetActive(true);
            messageText.text = "[Inspirational Video Playing]\nPress SPACE to skip";
            yield return new WaitForSeconds(5f);
        }

        SkipVideo();
    }

    private void SkipVideo()
    {
        videoPlayer.Stop();
        videoScreen.SetActive(false);
        GiveReward();
    }

    private void GiveReward()
    {
        // Step 3: Show reward
        rewardObject.SetActive(true);

        // Set color based on current shard
        Renderer rend = rewardObject.GetComponent<Renderer>();
        rend.material.color = shardColors[currentShard];

        // Position reward in front of player
        rewardObject.transform.position = transform.position + transform.forward * 2 + Vector3.up;

        // Play particles
        if (rewardParticles != null)
        {
            var main = rewardParticles.main;
            main.startColor = shardColors[currentShard];
            rewardParticles.Play();
        }

        // Show message
        messageUI.SetActive(true);
        messageText.text = $"You received the {shardNames[currentShard]} Shard!";
        messageText.color = shardColors[currentShard];

        currentShard++;
        isPlayingVideo = false;

        // Auto hide after 3 seconds
        Invoke("HideReward", 3f);
    }

    private void HideReward()
    {
        rewardObject.SetActive(false);
        messageUI.SetActive(false);
    }
}