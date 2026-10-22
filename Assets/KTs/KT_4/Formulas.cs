namespace Project.KT_4
{
    public static class Formulas
    {
        public static float SomeFormula(this FormulaData data, float x, float y)
        {
            return data.SomeConst * x * y;
        }
    }
}