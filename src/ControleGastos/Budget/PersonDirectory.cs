namespace ControleGastos.Budget;

/// <summary>Reconhece quem mandou a mensagem pelo número do WhatsApp. Número desconhecido não é reconhecido (F03).</summary>
public sealed class PersonDirectory
{
    private readonly Dictionary<string, PersonOptions> peopleByNumber;

    public PersonDirectory(IEnumerable<PersonOptions> people)
    {
        peopleByNumber = people
            .GroupBy(person => PhoneNumber.Normalize(person.PhoneNumber))
            .ToDictionary(group => group.Key, group => group.First());
    }

    public PersonOptions? Find(string? phoneNumber)
    {
        var normalized = PhoneNumber.Normalize(phoneNumber);
        return peopleByNumber.GetValueOrDefault(normalized);
    }
}
