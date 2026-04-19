using UnityEngine;
using Zenject;

namespace _Source
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private int maxHp = 100;
        [SerializeField] private int maxMana = 100;
        [SerializeField] private float lowHp = 0.25f;
        [SerializeField] private int spellMana = 20;
        [SerializeField] private StatusView statusView;

        public override void InstallBindings()
        {
            Container.Bind<PlayerModel>().AsSingle().WithArguments(maxHp, maxMana, lowHp, spellMana);
            Container.BindInstance(statusView).AsSingle();
            Container.BindInterfacesAndSelfTo<StatusPressent>().AsSingle();
            Container.BindInterfacesAndSelfTo<EnemyDamage>().FromComponentInHierarchy().AsSingle();
        }
    }
}