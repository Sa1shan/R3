using UnityEngine;
using Zenject;

namespace _Source
{
    public class EnemyDamage : MonoBehaviour
    {
        [Inject] private PlayerModel _model;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _model.CurrentHp.Value -= 15; 
            }
            if (Input.GetKeyDown(KeyCode.L))
            {
                _model.Coins.Value += 1;
            }
        }
    }
}