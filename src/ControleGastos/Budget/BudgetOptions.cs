namespace ControleGastos.Budget;

/// <summary>Orçamento lido do arquivo budget.json: pessoas, fontes e segmentos. Valores monetários em reais.</summary>
public sealed class BudgetOptions
{
    public const string SectionName = "Budget";

    public List<PersonOptions> People { get; set; } = [];

    public List<SourceOptions> Sources { get; set; } = [];
}

public sealed class PersonOptions
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Número do WhatsApp; aceita formatação, mas o recomendado é só dígitos com código do país.</summary>
    public string PhoneNumber { get; set; } = string.Empty;
}

public sealed class SourceOptions
{
    public string Name { get; set; } = string.Empty;

    public decimal MonthlyLimit { get; set; }

    public List<SegmentOptions> Segments { get; set; } = [];
}

public sealed class SegmentOptions
{
    public string Name { get; set; } = string.Empty;

    public decimal MonthlyLimit { get; set; }
}
