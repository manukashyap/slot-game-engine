using AmazonianTrail.ProfileHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.Round
{
    public class RoundProfile
    {
        private readonly BaseBetProfiles base_bet;
        private readonly AnteBetProfiles ante_bet;
        private readonly BuyProfiles buy;
        public RoundProfile(BaseBetProfiles _base_bet, AnteBetProfiles _ante_bet, BuyProfiles _buy)
        {
            base_bet = _base_bet;
            ante_bet = _ante_bet;
            buy = _buy;
        }
        public IGameProfile SelectProfile(int betVariant)
        {
            IGameProfile profile = betVariant == 0 ? base_bet : betVariant == 1 ? ante_bet : buy;
            return profile;
        }
    }
}
