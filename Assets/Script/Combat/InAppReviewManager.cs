using System.Collections;
using UnityEngine;

public static class InAppReviewManager
{
    public static IEnumerator RequestReview()
    {
#if UNITY_IOS
        // iOS: システム側が表示可否を判断
        UnityEngine.iOS.Device.RequestStoreReview();
        yield break;

#elif UNITY_ANDROID
        var reviewManager = new Google.Play.Review.ReviewManager();

        var requestFlowOperation = reviewManager.RequestReviewFlow();
        yield return requestFlowOperation;

        if (requestFlowOperation.Error != Google.Play.Review.ReviewErrorCode.NoError)
        {
            Debug.LogWarning("RequestReviewFlow failed: " + requestFlowOperation.Error);
            yield break;
        }

        var playReviewInfo = requestFlowOperation.GetResult();

        var launchFlowOperation = reviewManager.LaunchReviewFlow(playReviewInfo);
        yield return launchFlowOperation;

        if (launchFlowOperation.Error != Google.Play.Review.ReviewErrorCode.NoError)
        {
            Debug.LogWarning("LaunchReviewFlow failed: " + launchFlowOperation.Error);
            yield break;
        }

        Debug.Log("In-app review flow completed.");
#else
        Debug.Log("RequestReview not supported on this platform.");
        yield break;
#endif
    }
}