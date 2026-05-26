namespace PayEFCoreWeb.Validation
{
    /// <summary>
    /// Lightweight, framework-agnostic validation helpers.
    /// Replaces the WinForms-coupled ValidationBoth class.
    /// Validation errors are surfaced through ASP.NET ModelState,
    /// not MessageBox.Show().
    /// </summary>
    public static class ValidationHelper
    {
        public static bool TryParseDecimal(
            string? input, decimal min, decimal max, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(input))       return false;
            if (!decimal.TryParse(input, out decimal p)) return false;
            if (p < min || p > max)                      return false;
            value = p;
            return true;
        }

        public static bool TryParseInteger(
            string? input, int min, int max, out int value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input))    return false;
            if (!int.TryParse(input, out int p))      return false;
            if (p < min || p > max)                   return false;
            value = p;
            return true;
        }
    }
}
