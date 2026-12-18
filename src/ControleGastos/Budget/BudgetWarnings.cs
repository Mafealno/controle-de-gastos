using System.Globalization;

namespace ControleGastos.Budget;

public static class BudgetWarnings
{
    private static readonly CultureInfo Brazil = CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>Um aviso por fonte cujos segmentos não somam o limite. Não bloqueia a subida; o host registra em log.</summary>
    public static IReadOnlyList<string> FindSegmentSumMismatches(BudgetOptions options)
    {
        var warnings = new List<string>();
        foreach (var source in options.Sources)
        {
            var segmentsTotal = source.Segments.Sum(segment => segment.MonthlyLimit);
            var difference = source.MonthlyLimit - segmentsTotal;
            if (difference == 0)
            {
                continue;
            }

            var situation = difference > 0 ? $"faltam {difference.ToString("C", Brazil)}" : $"excede em {(-difference).ToString("C", Brazil)}";
            warnings.Add(
                $"Fonte '{source.Name}': os segmentos somam {segmentsTotal.ToString("C", Brazil)} e o limite é {source.MonthlyLimit.ToString("C", Brazil)} ({situation}).");
        }

        return warnings;
    }
}
