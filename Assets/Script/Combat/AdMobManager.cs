using System;
using UnityEngine;
using GoogleMobileAds;
using GoogleMobileAds.Api;

public class AdMobManager : MonoBehaviour
{
    public static AdMobManager Instance { get; private set; }

    [Header("Ad Unit IDs")]
    [SerializeField] private string androidBannerId = "ca-app-pub-xxxxxxxxxxxxxxxx/banner";
    [SerializeField] private string androidInterstitialId = "ca-app-pub-xxxxxxxxxxxxxxxx/interstitial";
    [SerializeField] private string androidRewardedId = "ca-app-pub-xxxxxxxxxxxxxxxx/rewarded";

    [SerializeField] private string iosBannerId = "ca-app-pub-xxxxxxxxxxxxxxxx/banner";
    [SerializeField] private string iosInterstitialId = "ca-app-pub-xxxxxxxxxxxxxxxx/interstitial";
    [SerializeField] private string iosRewardedId = "ca-app-pub-xxxxxxxxxxxxxxxx/rewarded";

    [Header("Banner")]
    [SerializeField] private AdPosition bannerPosition = AdPosition.Bottom;
[SerializeField] private int maxBannerWidth = 600;
    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private bool isInitialized;

    public bool IsInitialized => isInitialized;
    public bool IsInterstitialReady => interstitialAd != null && interstitialAd.CanShowAd();
    public bool IsRewardedReady => rewardedAd != null && rewardedAd.CanShowAd();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        InitializeAds();
    }

    public void InitializeAds()
{
    if (isInitialized) return;

    MobileAds.Initialize(initStatus =>
    {
        isInitialized = true;
        Debug.Log("AdMob initialized.");

        // Bannerは必要な画面でのみ生成する
        LoadInterstitial();
        LoadRewarded();
    });
}

    private string GetBannerAdUnitId()
    {
#if UNITY_ANDROID
        return androidBannerId;
#elif UNITY_IOS
        return iosBannerId;
#else
        return "unused";
#endif
    }

    private string GetInterstitialAdUnitId()
    {
#if UNITY_ANDROID
        return androidInterstitialId;
#elif UNITY_IOS
        return iosInterstitialId;
#else
        return "unused";
#endif
    }

    private string GetRewardedAdUnitId()
    {
#if UNITY_ANDROID
        return androidRewardedId;
#elif UNITY_IOS
        return iosRewardedId;
#else
        return "unused";
#endif
    }

    // -------------------------
    // Banner
    // -------------------------
    public void LoadBanner()
{
    if (!isInitialized)
    {
        Debug.LogWarning("AdMob not initialized yet.");
        return;
    }

    DestroyBanner();

    int safeWidth = Mathf.RoundToInt(Screen.safeArea.width);
    int bannerWidth = Mathf.Min(safeWidth, maxBannerWidth);

    Debug.Log($"Banner safeWidth={safeWidth} bannerWidth={bannerWidth}");

    AdSize adSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(
        bannerWidth
    );

    bannerView = new BannerView(GetBannerAdUnitId(), adSize, bannerPosition);

    bannerView.OnBannerAdLoaded += () =>
    {
        Debug.Log("Banner loaded.");
        bannerView.Show();
    };

    bannerView.OnBannerAdLoadFailed += error =>
    {
        Debug.LogWarning("Banner load failed: " + error);
    };

    bannerView.LoadAd(new AdRequest());
}

public void ShowBanner()
{
    if (!isInitialized)
    {
        Debug.LogWarning("AdMob not initialized yet.");
        return;
    }

    if (bannerView == null)
    {
        LoadBanner();
        return;
    }

    bannerView.Show();
}

    public void HideBanner()
    {
        bannerView?.Hide();
    }

    public void DestroyBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    // -------------------------
    // Interstitial
    // -------------------------
    public void LoadInterstitial()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("AdMob not initialized yet.");
            return;
        }

        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        AdRequest request = new AdRequest();

        InterstitialAd.Load(GetInterstitialAdUnitId(), request, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("Interstitial load failed: " + error);
                return;
            }

            interstitialAd = ad;
            Debug.Log("Interstitial loaded.");

            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Interstitial closed.");
                LoadInterstitial();
            };

            interstitialAd.OnAdFullScreenContentFailed += adError =>
            {
                Debug.LogWarning("Interstitial full screen failed: " + adError);
                LoadInterstitial();
            };

            interstitialAd.OnAdPaid += adValue =>
            {
                Debug.Log($"Interstitial paid event: {adValue.Value} {adValue.CurrencyCode}");
            };
        });
    }

    public void ShowInterstitial(Action onClosed = null)
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                onClosed?.Invoke();
            };

            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial is not ready.");
            onClosed?.Invoke();
            LoadInterstitial();
        }
    }

    // -------------------------
    // Rewarded
    // -------------------------
    public void LoadRewarded()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("AdMob not initialized yet.");
            return;
        }

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        AdRequest request = new AdRequest();

        RewardedAd.Load(GetRewardedAdUnitId(), request, (ad, error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogWarning("Rewarded load failed: " + error);
                return;
            }

            rewardedAd = ad;
            Debug.Log("Rewarded loaded.");

            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                Debug.Log("Rewarded closed.");
                LoadRewarded();
            };

            rewardedAd.OnAdFullScreenContentFailed += adError =>
            {
                Debug.LogWarning("Rewarded full screen failed: " + adError);
                LoadRewarded();
            };

            rewardedAd.OnAdPaid += adValue =>
            {
                Debug.Log($"Rewarded paid event: {adValue.Value} {adValue.CurrencyCode}");
            };
        });
    }

    public void ShowRewarded(Action onRewardEarned = null, Action onClosed = null)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show(reward =>
            {
                Debug.Log($"Reward earned: {reward.Amount} {reward.Type}");
                onRewardEarned?.Invoke();
            });

            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                onClosed?.Invoke();
            };
        }
        else
        {
            Debug.Log("Rewarded is not ready.");
            onClosed?.Invoke();
            LoadRewarded();
        }
    }
}