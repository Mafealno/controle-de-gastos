namespace ControleGastos.Budget;

public static class PhoneNumber
{
    /// <summary>Mantém só os dígitos: "+55 (11) 99999-9999" vira "5511999999999".</summary>
    public static string Normalize(string? phoneNumber) =>
        string.IsNullOrEmpty(phoneNumber) ? string.Empty : new string(phoneNumber.Where(char.IsAsciiDigit).ToArray());
}
