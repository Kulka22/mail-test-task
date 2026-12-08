using Xunit;

namespace Anserem.Mail.Tests;

public class CopyRuleProcessorTests
{
    private readonly CopyRuleProcessor _processor = new();

    [Theory]
    [InlineData("q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com",
        "f.patit@buisness.com; v.vladislavovich@alfa.com;")]
    [InlineData("t.kogni@acl.com", "i.ivanov@tbank.ru", "i.ivanov@tbank.ru")]
    [InlineData("t.kogni@acl.com; i.ivanov@tbank.ru",
        "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru", "e.gras@tbank.ru")]
    [InlineData("z.xcy@email.com", "p.rivet@email.com", "p.rivet@email.com")]
    public void Process_MatchesTheAssignmentExamples(string to, string copy, string expectedCopy)
    {
        var email = new EmailMessage { To = to, Copy = copy };

        var result = _processor.Process(email);

        Assert.Equal(email with { Copy = expectedCopy }, result);
    }

    [Fact]
    public void Process_MatchesDomainsInCopy()
    {
        var email = new EmailMessage { To = "t.kogni@acl.com", Copy = "w.petrov@alfa.com" };

        var result = _processor.Process(email);

        Assert.Equal("w.petrov@alfa.com; v.vladislavovich@alfa.com;", result.Copy);
    }

    [Fact]
    public void Process_AppliesAnExceptionOnlyToItsDomain()
    {
        var email = new EmailMessage
        {
            To = "i.ivanov@tbank.ru; w.petrov@alfa.com;",
            Copy = "t.tbankovich@tbank.ru; e.gras@tbank.ru; a.aleksandrov@vtb.ru; v.veronickovna@tbank.ru;"
        };

        var result = _processor.Process(email);

        Assert.Equal("e.gras@tbank.ru; a.aleksandrov@vtb.ru; v.vladislavovich@alfa.com;", result.Copy);
        Assert.Equal(email.To, result.To);
    }

    [Theory]
    [InlineData("s.sergeev@alfa.com")]
    [InlineData("A.ANDREEV@ALFA.COM")]
    public void Process_RemovesSubstitutionsWhenAnExceptionIsInCopy(string exception)
    {
        var email = new EmailMessage
        {
            To = "w.petrov@alfa.com",
            Copy = $"V.VLADISLAVOVICH@ALFA.COM; {exception};"
        };

        var result = _processor.Process(email);

        Assert.Equal(exception, result.Copy);
    }

    [Theory]
    [InlineData("A.ALEKSANDROV@VTB.RU", "", "")]
    [InlineData("t.tbankovich@tbank.ru", "", "v.veronickovna@tbank.ru")]
    [InlineData("w.petrov@alfa.com; client@vtb.ru;", "A.ALEKSANDROV@VTB.RU",
        "A.ALEKSANDROV@VTB.RU; v.vladislavovich@alfa.com;")]
    [InlineData("client@vtb.ru", "a.aleksandrov@vtb.ru;", "a.aleksandrov@vtb.ru;")]
    public void Process_DoesNotDuplicateSubstitutionsAlreadyInToOrCopy(string to, string copy, string expectedCopy)
    {
        var email = new EmailMessage { To = to, Copy = copy };

        var result = _processor.Process(email);

        Assert.Equal(expectedCopy, result.Copy);
    }

    [Theory]
    [InlineData("", "", "")]
    [InlineData("client@VTB.RU", "", "a.aleksandrov@vtb.ru")]
    [InlineData("i.ivanov@tbank.ru", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;", "")]
    [InlineData("x.i.ivanov@tbank.ru", "", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;")]
    public void Process_FormatsTheResultAndMatchesAddressesExactly(string to, string copy, string expectedCopy)
    {
        var email = new EmailMessage { To = to, Copy = copy };

        var result = _processor.Process(email);

        Assert.Equal(expectedCopy, result.Copy);
    }

    [Fact]
    public void Process_RequiresAnExactDomainMatch()
    {
        var email = new EmailMessage
        {
            To = "client@mail.alfa.com; client@notalfa.com; client@vtb.ru.example.com;",
            Copy = "one@example.com; two@example.com"
        };

        var result = _processor.Process(email);

        Assert.Equal(email, result);
    }

    [Fact]
    public void Process_KeepsRecipientOrderAndAppendsInRuleOrder()
    {
        var email = new EmailMessage
        {
            To = "client@vtb.ru; client@alfa.com; client@tbank.ru;",
            Copy = "first@example.com ; second@example.com"
        };

        var result = _processor.Process(email);

        Assert.Equal(
            "first@example.com; second@example.com; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru; " +
            "v.vladislavovich@alfa.com; a.aleksandrov@vtb.ru;", result.Copy);
    }

    [Fact]
    public void Process_ChangesOnlyCopyAndChecksOnlyToAndCopy()
    {
        var email = new EmailMessage
        {
            From = "s.sergeev@alfa.com",
            To = "w.petrov@alfa.com",
            Copy = "",
            BlindCopy = "client@vtb.ru; a.andreev@alfa.com;",
            Title = "Приглашение",
            Body = "Добрый день!\nВстречаемся завтра."
        };

        var result = _processor.Process(email);

        Assert.Equal(email with { Copy = "v.vladislavovich@alfa.com" }, result);
    }

    [Fact]
    public void Process_ProducesTheSameResultOnASecondRun()
    {
        var email = new EmailMessage
        {
            To = "i.ivanov@tbank.ru; client@alfa.com;",
            Copy = "t.tbankovich@tbank.ru; client@vtb.ru;"
        };

        var firstResult = _processor.Process(email);
        var secondResult = _processor.Process(firstResult);

        Assert.Equal(firstResult, secondResult);
    }

    [Theory]
    [InlineData("invalid", "", "To")]
    [InlineData("client@alfa.com", "valid@example.com; invalid@;", "Copy")]
    [InlineData("", "Иван <client@vtb.ru>", "Copy")]
    public void Process_RejectsAnInvalidRecipient(string to, string copy, string field)
    {
        var email = new EmailMessage { To = to, Copy = copy };

        var exception = Assert.Throws<FormatException>(() => _processor.Process(email));

        Assert.Contains(field, exception.Message);
    }
}
