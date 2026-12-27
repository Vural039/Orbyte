using System;

namespace Orbyte
{
    public static class RewardedAds
    {
        public static Action<Action> Provider;

        public static void Show(Action onReward)
        {
            if (Provider != null) Provider(onReward);
            else onReward();
        }
    }
}
