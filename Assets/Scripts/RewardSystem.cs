using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class RewardSystem : MonoBehaviour
{
    [Header("Reward Config")]
    [SerializeField] private int rewardAmount = 100;
    [SerializeField] private int streakBonus = 25;
    [SerializeField] private float claimCooldownSeconds = 10f;

    [Header("Persistence Keys")]
    [SerializeField] private string coinsKey = "player_coins";
    [SerializeField] private string lastClaimTimeKey = "last_claim_utc";
    [SerializeField] private string streakKey = "claim_streak";

    [Header("Optional UI")]
    [SerializeField] private TMP_Text coinsLabel;
    [SerializeField] private TMP_Text statusLabel;

    [Header("Events")]
    public UnityEvent<int> onCoinsChanged;
    public UnityEvent<int, int> onRewardClaimed;

    public int Coins => PlayerPrefs.GetInt(coinsKey, 0);
    public int Streak => PlayerPrefs.GetInt(streakKey, 0);

    private void Start()
    {
        RefreshUI();
    }

    public bool CanClaimReward()
    {
        if (!TryGetLastClaimUtc(out DateTime lastClaimUtc))
        {
            return true;
        }

        return (DateTime.UtcNow - lastClaimUtc).TotalSeconds >= claimCooldownSeconds;
    }

    public void ClaimReward()
    {
        if (!CanClaimReward())
        {
            var remaining = GetRemainingCooldownSeconds();
            UpdateStatus($"Reward not ready. Wait {Mathf.CeilToInt(remaining)}s.");
            return;
        }

        int updatedStreak = CalculateUpdatedStreak();
        int totalReward = rewardAmount + (updatedStreak - 1) * streakBonus;

        PlayerPrefs.SetInt(streakKey, updatedStreak);
        PlayerPrefs.SetInt(coinsKey, Coins + totalReward);
        PlayerPrefs.SetString(lastClaimTimeKey, DateTime.UtcNow.ToString("O"));
        PlayerPrefs.Save();

        onCoinsChanged?.Invoke(Coins);
        onRewardClaimed?.Invoke(totalReward, updatedStreak);

        UpdateStatus($"Claimed {totalReward} coins! Streak: {updatedStreak}");
        RefreshUI();
    }

    public float GetRemainingCooldownSeconds()
    {
        if (!TryGetLastClaimUtc(out DateTime lastClaimUtc))
        {
            return 0f;
        }

        float elapsed = (float)(DateTime.UtcNow - lastClaimUtc).TotalSeconds;
        return Mathf.Max(0f, claimCooldownSeconds - elapsed);
    }

    public void ResetRewardData()
    {
        PlayerPrefs.DeleteKey(coinsKey);
        PlayerPrefs.DeleteKey(streakKey);
        PlayerPrefs.DeleteKey(lastClaimTimeKey);
        PlayerPrefs.Save();

        UpdateStatus("Reward data reset.");
        RefreshUI();
    }

    private int CalculateUpdatedStreak()
    {
        if (!TryGetLastClaimUtc(out DateTime lastClaimUtc))
        {
            return 1;
        }

        var elapsed = DateTime.UtcNow - lastClaimUtc;

        if (elapsed.TotalSeconds <= claimCooldownSeconds * 2f)
        {
            return Streak + 1;
        }

        return 1;
    }

    private bool TryGetLastClaimUtc(out DateTime parsed)
    {
        string lastClaimRaw = PlayerPrefs.GetString(lastClaimTimeKey, string.Empty);
        if (string.IsNullOrWhiteSpace(lastClaimRaw))
        {
            parsed = default;
            return false;
        }

        return DateTime.TryParse(
            lastClaimRaw,
            null,
            System.Globalization.DateTimeStyles.RoundtripKind,
            out parsed);
    }

    private void RefreshUI()
    {
        if (coinsLabel != null)
        {
            coinsLabel.text = $"Coins: {Coins}";
        }

        if (statusLabel != null && string.IsNullOrEmpty(statusLabel.text))
        {
            statusLabel.text = CanClaimReward() ? "Reward ready!" : "Reward on cooldown.";
        }
    }

    private void UpdateStatus(string message)
    {
        if (statusLabel != null)
        {
            statusLabel.text = message;
        }
    }
}
