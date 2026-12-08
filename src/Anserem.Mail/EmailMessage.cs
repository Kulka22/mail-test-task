namespace Anserem.Mail;

public record EmailMessage
{
    public string From { get; init; } = string.Empty;
    public string To { get; init; } = string.Empty;
    public string Copy { get; init; } = string.Empty;
    public string BlindCopy { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
}
