// <copyright file="OmniSendRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A text to send, free-form or from an approved template.</summary>
/// <param name="Account">The account and its credentials.</param>
/// <param name="Recipient">The E.164 number, or the Telegram chat.</param>
/// <param name="Body">The text.</param>
public sealed record OmniSendRequest(OmniProbeAccount Account, string Recipient, string Body)
{
    /// <summary>Gets the SMS sender.</summary>
    public string? Sender { get; init; }

    /// <summary>Gets the address of the SMS delivery reports.</summary>
    public Uri? StatusCallbackUrl { get; init; }

    /// <summary>Gets the template name at the provider; null for a free-form text.</summary>
    public string? TemplateName { get; init; }

    /// <summary>Gets the language the template was approved in.</summary>
    public string LanguageCode { get; init; } = "en";

    /// <summary>Gets the values of {{1}}, {{2}} and so on.</summary>
    public IReadOnlyList<string> TemplateParameters { get; init; } = [];

    /// <summary>Gets the buttons.</summary>
    public IReadOnlyList<OmniButton> Buttons { get; init; } = [];

    /// <summary>Gets the temporary address of the attached PDF.</summary>
    public Uri? DocumentUrl { get; init; }

    /// <summary>Gets the file name of the attached PDF.</summary>
    public string? DocumentFilename { get; init; }

    /// <summary>Keeps the recipient, the text and the secrets out of logs.</summary>
    /// <returns>The channel type.</returns>
    public override string ToString() => Account.ChannelType;
}
