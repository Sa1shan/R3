using System;
using R3;
using Zenject;

namespace _Source
{
    public class StatusPressent : IInitializable, IDisposable
    {
        private PlayerModel _model;
        private StatusView _view;
        private CompositeDisposable _disposables = new();

        public StatusPressent(PlayerModel model, StatusView view)
        {
            _model = model;
            _view = view;
        }

        public void Initialize()
        {
            BindUI();
            BindButtons();
        }

        private void BindUI()
        {
            _model.CurrentHp.Subscribe(hp => _view.hpText.text = $"HP: {_model.MaxHp}-{hp}").AddTo(_disposables);
            _model.CurrentMana.Subscribe(m => _view.manaText.text = $"Mana: {m}").AddTo(_disposables);
            _model.Coins.Subscribe(c => _view.coinsText.text = $"Coins: {c}").AddTo(_disposables);
            _model.Medkits.Subscribe(m => _view.medkitText.text = $"x{m}").AddTo(_disposables);

            var isAlive = _model.CurrentHp.Select(hp => hp > 0).ToReadOnlyReactiveProperty();
            _model.CurrentHp.Select(hp => hp > 0 && hp < (_model.MaxHp * _model.LowHp)).Subscribe(low => _view.warningPannel.SetActive(low)).AddTo(_disposables);
            isAlive.Subscribe(alive => _view.gameOverPannel.SetActive(!alive)).AddTo(_disposables);
            _model.CurrentHp.Select(hp => hp < (_model.MaxHp * _model.LowHp) ? _view.warningColor : _view.normalColor).Subscribe(color => _view.hpText.color = color).AddTo(_disposables);
            Observable.CombineLatest(isAlive, _model.Medkits, _model.CurrentHp, (alive, kits, hp) => alive && kits > 0 && hp < _model.MaxHp).Subscribe(can => _view.healButton.interactable = can).AddTo(_disposables);
            Observable.CombineLatest(isAlive, _model.CurrentMana, _model.IsSpell, (alive, mana, cd) => alive && mana >= _model.SpellMana && !cd).Subscribe(can => _view.spellButton.interactable = can).AddTo(_disposables);
        }
        private void BindButtons()
        {
            _view.healButton.onClick.AddListener(() => _model.Heal(30));
            _view.spellButton.onClick.AddListener(() => {
                _model.Spell();
                StartCooldown(TimeSpan.FromSeconds(2));
            });
        }
        private void StartCooldown(TimeSpan duration)
        {
            _model.IsSpell.Value = true;
            Observable.Timer(duration).Subscribe(_ => _model.IsSpell.Value = false).AddTo(_disposables);
        }
        public void Dispose() => _disposables.Dispose();
    }
}