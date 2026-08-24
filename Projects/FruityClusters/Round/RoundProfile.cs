using FruityClusters.ProfileHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace FruityClusters.Round
{
    public class RoundProfile
    {
        private readonly BaseBetProfiles base_bet;
        private readonly AnteBetProfiles ante_bet;
        private readonly Buy1_Profiles buy1;
        private readonly Buy2_Profiles buy2;
        public RoundProfile(BaseBetProfiles _base_bet, AnteBetProfiles _ante_bet, Buy1_Profiles _buy1, Buy2_Profiles _buy2)
        {
            base_bet = _base_bet;
            ante_bet = _ante_bet;
            buy1 = _buy1;
            buy2 = _buy2;
        }
        public IGameProfile SelectProfile(int betVariant)
        {
            IGameProfile profile=betVariant==0? base_bet:betVariant==1?ante_bet:betVariant==2?buy1:buy2;
            return profile;
        }
    }
}
