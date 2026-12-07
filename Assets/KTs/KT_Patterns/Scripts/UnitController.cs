namespace KTs.KT_Patterns.Scripts
{
    public class UnitController
    {
        public UnitModel Model { get; }
        public UnitView View { get; }

        public UnitController(UnitView view, UnitModel model)
        {
            View = view;
            Model = model;

            Model.MoveRequested += View.Move;
            Model.HealthChanged += View.SetHealth;
            Model.Died += OnDied;
        }

        public void Init(float movementHalfSize)
        {
            View.Init(Model.Team, movementHalfSize);
            View.SetHealth(Model.Health, Model.MaxHealth);
            View.Appearance();
        }

        public void Tick()
        {
            if (!Model.IsAlive)
                return;

            Model.Tick();
            Model.SyncPosition(View.transform.position);

            if (Model.Team.Strategy == null)
                return;

            Model.Team.Strategy.Tick(Model);
        }

        public void Dispose()
        {
            Model.MoveRequested -= View.Move;
            Model.HealthChanged -= View.SetHealth;
            Model.Died -= OnDied;
        }

        private void OnDied()
        {
            View.Release();
        }
    }
}
