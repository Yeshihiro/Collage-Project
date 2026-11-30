namespace KTs.KT_Patterns.Scripts
{
    public class UnitController
    {
        private readonly UnitView _view;
        private readonly UnitModel _model;
        
        public UnitController(UnitView view, UnitModel model)
        {
            _view = view;
            _model = model;
        }
    }
}