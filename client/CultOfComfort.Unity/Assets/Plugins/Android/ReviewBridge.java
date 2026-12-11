package com.lechdigital.cultofcomfort.review;

import android.app.Activity;
import android.util.Log;

import com.google.android.play.core.review.ReviewManager;
import com.google.android.play.core.review.ReviewManagerFactory;

/**
 * Google Play's in-app review for Unity (2026-12-11, as in Coo). When to ask is decided in C# (ReviewPolicy); this
 * only asks Play, which shows its own dialog or quietly doesn't. Every failure (no Play Store, a copy not installed
 * from Play) is logged and dropped: the game never hears of it.
 */
public final class ReviewBridge {
    private static final String TAG = "CoC";

    private ReviewBridge() {
    }

    public static void launch(final Activity activity) {
        activity.runOnUiThread(() -> {
            try {
                final ReviewManager manager = ReviewManagerFactory.create(activity);
                manager.requestReviewFlow().addOnCompleteListener(request -> {
                    if (!request.isSuccessful()) {
                        Log.i(TAG, "[CoC] Play has no review flow: " + request.getException());
                        return;
                    }

                    try {
                        manager.launchReviewFlow(activity, request.getResult())
                            .addOnCompleteListener(flow -> Log.i(TAG, "[CoC] Review flow done."));
                    } catch (Exception e) {
                        Log.i(TAG, "[CoC] Review flow failed: " + e);
                    }
                });
            } catch (Exception e) {
                Log.i(TAG, "[CoC] Review flow failed: " + e);
            }
        });
    }
}
