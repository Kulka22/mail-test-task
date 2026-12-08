using System.Net.Mail;

namespace Anserem.Mail;

public class CopyRuleProcessor
{
    private static readonly StringComparer AddressComparer = StringComparer.OrdinalIgnoreCase;

    private static readonly DomainRule[] Rules =
    [
        new("tbank.ru", ["i.ivanov@tbank.ru"], ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"]),
        new("alfa.com", ["s.sergeev@alfa.com", "a.andreev@alfa.com"], ["v.vladislavovich@alfa.com"]),
        new("vtb.ru", [], ["a.aleksandrov@vtb.ru"])
    ];

    public EmailMessage Process(EmailMessage email)
    {
        ArgumentNullException.ThrowIfNull(email);

        var recipients = ParseRecipients(email.To, nameof(email.To));
        var originalCopy = ParseRecipients(email.Copy, nameof(email.Copy));
        recipients.AddRange(originalCopy);

        var copy = originalCopy.Select(recipient => recipient.Address).ToList();
        var usedAddresses = recipients.Select(recipient => recipient.Address).ToHashSet(AddressComparer);

        foreach (var rule in Rules)
        {
            if (!recipients.Any(recipient => AddressComparer.Equals(recipient.Host, rule.Domain)))
            {
                continue;
            }

            if (recipients.Any(recipient => rule.Exceptions.Contains(recipient.Address, AddressComparer)))
            {
                copy.RemoveAll(address => rule.Substitutions.Contains(address, AddressComparer));
                continue;
            }

            foreach (var address in rule.Substitutions)
            {
                if (usedAddresses.Add(address))
                {
                    copy.Add(address);
                }
            }
        }

        if (copy.SequenceEqual(originalCopy.Select(recipient => recipient.Address)))
        {
            return email;
        }

        return email with { Copy = FormatRecipients(copy) };
    }

    private static List<MailAddress> ParseRecipients(string text, string fieldName)
    {
        var entries = text.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var recipients = new List<MailAddress>(entries.Length);

        foreach (var entry in entries)
        {
            if (!MailAddress.TryCreate(entry, out var address) || address.Address != entry)
            {
                throw new FormatException($"Укажите в поле {fieldName} адреса в формате name@example.com.");
            }

            recipients.Add(address);
        }

        return recipients;
    }

    private static string FormatRecipients(IReadOnlyList<string> recipients)
    {
        return recipients.Count switch
        {
            0 => string.Empty,
            1 => recipients[0],
            _ => string.Join("; ", recipients) + ";"
        };
    }

    private record DomainRule(string Domain, string[] Exceptions, string[] Substitutions);
}
