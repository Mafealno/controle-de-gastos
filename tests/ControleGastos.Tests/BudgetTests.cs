using ControleGastos.Budget;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace ControleGastos.Tests;

public sealed class BudgetTests
{
    private readonly BudgetOptionsValidator validator = new();

    private static BudgetOptions ValidBudget() => new()
    {
        People =
        [
            new PersonOptions { Name = "Marcelo", PhoneNumber = "5511999990001" },
            new PersonOptions { Name = "Crislaine", PhoneNumber = "5511999990002" },
        ],
        Sources =
        [
            new SourceOptions
            {
                Name = "Cartão",
                MonthlyLimit = 3000m,
                Segments = [new SegmentOptions { Name = "Mercado", MonthlyLimit = 3000m }],
            },
        ],
    };

    private static BudgetOptions LoadFromJson(string json)
    {
        var path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, json);
        try
        {
            return new ConfigurationBuilder()
                .AddJsonFile(path, optional: false)
                .Build()
                .GetSection(BudgetOptions.SectionName)
                .Get<BudgetOptions>()!;
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_ReadsPeopleSourcesAndSegments_FromExampleFile()
    {
        var examplePath = Path.Combine(AppContext.BaseDirectory, "budget.example.json");

        var options = LoadFromJson(File.ReadAllText(examplePath));

        options.People.Select(person => person.Name).Should().Equal("Marcelo", "Crislaine");
        options.Sources.Select(source => source.Name).Should().Equal("Cartão", "VR/VA Flash", "Débito", "Pix");
        options.Sources[0].MonthlyLimit.Should().Be(3000m);
        options.Sources[0].Segments.Should().HaveCount(3);
        options.Sources[0].Segments[1].Name.Should().Be("Pessoal Marcelo");
        validator.Validate(null, options).Succeeded.Should().BeTrue();
        BudgetWarnings.FindSegmentSumMismatches(options).Should().BeEmpty();
    }

    [Fact]
    public void Validate_Succeeds_WhenBudgetIsValid()
    {
        validator.Validate(null, ValidBudget()).Succeeded.Should().BeTrue();
    }

    [Fact]
    public void Validate_Fails_WhenPhoneNumberIsDuplicatedEvenWithDifferentFormatting()
    {
        var options = ValidBudget();
        options.People[1].PhoneNumber = "+55 (11) 99999-0001";

        var result = validator.Validate(null, options);

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("repetido");
    }

    [Fact]
    public void Validate_Fails_WhenPersonNameIsEmpty()
    {
        var options = ValidBudget();
        options.People[0].Name = " ";

        validator.Validate(null, options).FailureMessage.Should().Contain("o nome não pode ser vazio");
    }

    [Fact]
    public void Validate_Fails_WhenPersonNameIsDuplicated()
    {
        var options = ValidBudget();
        options.People[1].Name = "marcelo";

        validator.Validate(null, options).FailureMessage.Should().Contain("nome repetido");
    }

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("1234567890123456")]
    public void Validate_Fails_WhenPhoneNumberHasInvalidLength(string phoneNumber)
    {
        var options = ValidBudget();
        options.People[0].PhoneNumber = phoneNumber;

        validator.Validate(null, options).FailureMessage.Should().Contain("dígitos");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Validate_Fails_WhenSourceLimitIsNotPositive(int limit)
    {
        var options = ValidBudget();
        options.Sources[0].MonthlyLimit = limit;

        validator.Validate(null, options).FailureMessage.Should().Contain("limite mensal deve ser maior que zero");
    }

    [Fact]
    public void Validate_Fails_WhenSegmentLimitIsNegative()
    {
        var options = ValidBudget();
        options.Sources[0].Segments[0].MonthlyLimit = -10m;

        validator.Validate(null, options).FailureMessage.Should().Contain("Segments[0]").And.Contain("maior que zero");
    }

    [Fact]
    public void Validate_Fails_WhenSegmentNameIsDuplicatedInSameSource()
    {
        var options = ValidBudget();
        options.Sources[0].Segments.Add(new SegmentOptions { Name = "MERCADO", MonthlyLimit = 10m });

        validator.Validate(null, options).FailureMessage.Should().Contain("nome de segmento repetido");
    }

    [Fact]
    public void Validate_Fails_WhenThereAreNoPeopleOrSources()
    {
        var result = validator.Validate(null, new BudgetOptions());

        result.Failures.Should().HaveCount(2);
    }

    [Fact]
    public void Validate_ReportsAllProblemsAtOnce()
    {
        var options = ValidBudget();
        options.People[0].Name = "";
        options.Sources[0].MonthlyLimit = -1m;

        validator.Validate(null, options).Failures.Should().HaveCountGreaterThan(1);
    }

    [Fact]
    public void Warnings_IsEmpty_WhenSegmentsMatchSourceLimit()
    {
        BudgetWarnings.FindSegmentSumMismatches(ValidBudget()).Should().BeEmpty();
    }

    [Fact]
    public void Warnings_ReportsMissingAmount_WhenSegmentsSumBelowLimit()
    {
        var options = ValidBudget();
        options.Sources[0].Segments[0].MonthlyLimit = 2500m;

        var warnings = BudgetWarnings.FindSegmentSumMismatches(options);

        warnings.Should().ContainSingle().Which.Should().Contain("Cartão").And.Contain("faltam").And.Contain("500,00");
    }

    [Fact]
    public void Warnings_ReportsExcess_WhenSegmentsSumAboveLimit()
    {
        var options = ValidBudget();
        options.Sources[0].Segments[0].MonthlyLimit = 3200m;

        var warnings = BudgetWarnings.FindSegmentSumMismatches(options);

        warnings.Should().ContainSingle().Which.Should().Contain("excede").And.Contain("200,00");
    }

    [Fact]
    public void Load_AppliesAppSettingsStyleBinding_AndWarnsWithoutBlocking()
    {
        var options = LoadFromJson("""
            { "Budget": {
                "People": [ { "Name": "Ana", "PhoneNumber": "5511988887777" } ],
                "Sources": [ { "Name": "Pix", "MonthlyLimit": 100.50, "Segments": [ { "Name": "Outros", "MonthlyLimit": 50.25 } ] } ]
            } }
            """);

        validator.Validate(null, options).Succeeded.Should().BeTrue();
        options.Sources[0].MonthlyLimit.Should().Be(100.50m);
        BudgetWarnings.FindSegmentSumMismatches(options).Should().ContainSingle();
    }

    [Theory]
    [InlineData("5511999990001")]
    [InlineData("+55 (11) 99999-0001")]
    [InlineData("55 11 99999 0001")]
    [InlineData("+5511999990001")]
    public void Directory_RecognizesPerson_WithOrWithoutFormatting(string incoming)
    {
        var directory = new PersonDirectory(ValidBudget().People);

        directory.Find(incoming).Should().NotBeNull().And.Match<PersonOptions>(person => person.Name == "Marcelo");
    }

    [Theory]
    [InlineData("5511000000000")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("abc")]
    public void Directory_ReturnsNull_WhenNumberIsUnknownOrEmpty(string? incoming)
    {
        var directory = new PersonDirectory(ValidBudget().People);

        directory.Find(incoming).Should().BeNull();
    }

    [Fact]
    public void Directory_RecognizesRegisteredNumberWrittenWithFormattingInFile()
    {
        var people = new[] { new PersonOptions { Name = "Ana", PhoneNumber = "+55 (11) 98888-7777" } };
        var directory = new PersonDirectory(people);

        directory.Find("5511988887777")!.Name.Should().Be("Ana");
    }
}
