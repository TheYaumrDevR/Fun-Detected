using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Presentation;

namespace Org.Ethasia.Fundetected.Interactors.Combat
{
    public class PlayerDeathInteractor : IPlayerDeathInteractor
    {
        public void NotifyPlayerDied(int lostExperiencePoints)
        {
            InternalInteractorsFactory.GetInstance().GetPlayerAnimationPresenterInstance().StartDeadAnimation();

            Tombstone tombstone = Area.ActiveArea.AddTombstoneAtPlayerPosition();
            tombstone.PhysicsBody.RegisterStopFallingEventObserver(new TombstoneLandedDeathNotificationObserver(lostExperiencePoints));

            ISoundPresenter soundPresenter = IoAdaptersFactoryForCore.GetInstance().GetSoundPresenterInstance();
            soundPresenter.PlayPlayerDeathSound();
        }

        public void NotifyPlayerTombstoneLanded(int lostExperiencePoints)
        {
            IGuiWindowsPresenter guiWindowsPresenter = IoAdaptersFactoryForInteractors.GetInstance().GetGuiWindowsPresenterInstance();
            guiWindowsPresenter.ShowDeathOverlay(lostExperiencePoints);

            ISoundPresenter soundPresenter = IoAdaptersFactoryForCore.GetInstance().GetSoundPresenterInstance();
            soundPresenter.PlayPlayerGraveStoneGroundHitSound();
        }

        public bool IsPlayerDead()
        {
            PlayerCharacter player = Area.ActiveArea.Player;
            return player != null && player.IsDead;
        }
    }
}