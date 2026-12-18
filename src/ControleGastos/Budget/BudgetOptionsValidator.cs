using Microsoft.Extensions.Options;

namespace ControleGastos.Budget;

public sealed class BudgetOptionsValidator : IValidateOptions<BudgetOptions>
{
    private const int MinPhoneDigits = 10;
    private const int MaxPhoneDigits = 15;

    public ValidateOptionsResult Validate(string? name, BudgetOptions options)
    {
        var errors = new List<string>();
        ValidatePeople(options.People, errors);
        ValidateSources(options.Sources, errors);
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }

    private static void ValidatePeople(List<PersonOptions> people, List<string> errors)
    {
        if (people.Count == 0)
        {
            errors.Add("Budget:People deve ter ao menos uma pessoa.");
        }

        AddDuplicates(people.Select(person => person.Name), "Budget:People: nome repetido", errors);

        var seenNumbers = new HashSet<string>();
        for (var index = 0; index < people.Count; index++)
        {
            var person = people[index];
            if (string.IsNullOrWhiteSpace(person.Name))
            {
                errors.Add($"Budget:People[{index}]: o nome não pode ser vazio.");
            }

            var digits = PhoneNumber.Normalize(person.PhoneNumber);
            if (digits.Length is < MinPhoneDigits or > MaxPhoneDigits)
            {
                errors.Add($"Budget:People[{index}] ('{person.Name}'): o número '{person.PhoneNumber}' deve ter de {MinPhoneDigits} a {MaxPhoneDigits} dígitos, com código do país.");
            }
            else if (!seenNumbers.Add(digits))
            {
                errors.Add($"Budget:People[{index}] ('{person.Name}'): o número '{person.PhoneNumber}' está repetido.");
            }
        }
    }

    private static void ValidateSources(List<SourceOptions> sources, List<string> errors)
    {
        if (sources.Count == 0)
        {
            errors.Add("Budget:Sources deve ter ao menos uma fonte.");
        }

        AddDuplicates(sources.Select(source => source.Name), "Budget:Sources: nome de fonte repetido", errors);

        for (var index = 0; index < sources.Count; index++)
        {
            var source = sources[index];
            if (string.IsNullOrWhiteSpace(source.Name))
            {
                errors.Add($"Budget:Sources[{index}]: o nome não pode ser vazio.");
            }

            if (source.MonthlyLimit <= 0)
            {
                errors.Add($"Budget:Sources[{index}] ('{source.Name}'): o limite mensal deve ser maior que zero.");
            }

            AddDuplicates(source.Segments.Select(segment => segment.Name), $"Budget:Sources[{index}] ('{source.Name}'): nome de segmento repetido", errors);

            for (var segmentIndex = 0; segmentIndex < source.Segments.Count; segmentIndex++)
            {
                var segment = source.Segments[segmentIndex];
                if (string.IsNullOrWhiteSpace(segment.Name))
                {
                    errors.Add($"Budget:Sources[{index}]:Segments[{segmentIndex}]: o nome não pode ser vazio.");
                }

                if (segment.MonthlyLimit <= 0)
                {
                    errors.Add($"Budget:Sources[{index}]:Segments[{segmentIndex}] ('{segment.Name}'): o limite mensal deve ser maior que zero.");
                }
            }
        }
    }

    private static void AddDuplicates(IEnumerable<string> names, string message, List<string> errors)
    {
        var duplicated = names
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .GroupBy(name => name.Trim(), StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        foreach (var name in duplicated)
        {
            errors.Add($"{message}: '{name}'.");
        }
    }
}
