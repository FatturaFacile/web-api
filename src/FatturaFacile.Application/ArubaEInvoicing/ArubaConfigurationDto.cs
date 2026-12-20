// <copyright file="ArubaConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The connection of the company to Aruba. The password, the tokens and the webhook secret are never part of it, except the new webhook secret right after it was generated.</summary>
public sealed record ArubaConfigurationDto
{
    /// <summary>Gets a value indicating whether the company saved a configuration.</summary>
    public bool Configured { get; init; }

    /// <summary>Gets the environment.</summary>
    public string Environment { get; init; } = string.Empty;

    /// <summary>Gets the user name.</summary>
    public string? Username { get; init; }

    /// <summary>Gets a value indicating whether a password is stored.</summary>
    public bool HasPassword { get; init; }

    /// <summary>Gets the code the SDI uses to deliver invoices to the company.</summary>
    public string CodiceDestinatario { get; init; } = string.Empty;

    /// <summary>Gets the VAT number of the sender of the invoices.</summary>
    public string? SenderVatCode { get; init; }

    /// <summary>Gets the country of the sender of the invoices.</summary>
    public string SenderCountryCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether Aruba signs the plain files it receives.</summary>
    public bool AutoSign { get; init; }

    /// <summary>Gets a value indicating whether the connection is in use.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets the plan.</summary>
    public int Tier { get; init; }

    /// <summary>Gets the files per hour of the plan.</summary>
    public int HourlyLimit { get; init; }

    /// <summary>Gets the files sent in the current hour.</summary>
    public int HourlyUsed { get; init; }

    /// <summary>Gets the files per year of the plan.</summary>
    public int AnnualLimit { get; init; }

    /// <summary>Gets the space used at Aruba, in kilobytes.</summary>
    public int? UsedSpaceKb { get; init; }

    /// <summary>Gets the space available at Aruba, in kilobytes.</summary>
    public int? MaxSpaceKb { get; init; }

    /// <summary>Gets what Aruba knows about the user.</summary>
    public IReadOnlyDictionary<string, string?> UserInfo { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets when the user last signed in.</summary>
    public DateTime? LastSigninAt { get; init; }

    /// <summary>Gets when the connection was last tested.</summary>
    public DateTime? LastConnectionTestAt { get; init; }

    /// <summary>Gets when the issued invoices were last aligned.</summary>
    public DateTime? LastSyncOutAt { get; init; }

    /// <summary>Gets when the received invoices were last read.</summary>
    public DateTime? LastSyncInAt { get; init; }

    /// <summary>Gets when the companies of the account were last read.</summary>
    public DateTime? LastMulticedentiSyncAt { get; init; }

    /// <summary>Gets when the used space was last updated.</summary>
    public DateTime? LastUsageUpdateAt { get; init; }

    /// <summary>Gets the last error of the connection.</summary>
    public string? LastError { get; init; }

    /// <summary>Gets a value indicating whether the company sends its invoices through Aruba.</summary>
    public bool ChannelActive { get; init; }

    /// <summary>Gets a value indicating whether a webhook secret exists.</summary>
    public bool HasWebhookSecret { get; init; }

    /// <summary>Gets the webhook secret; set only in the answer to the generation of a new one.</summary>
    public string? WebhookSecret { get; init; }

    /// <summary>Gets the address Aruba must call, with the name of the endpoint to append; set by the API.</summary>
    public string? WebhookUrl { get; init; }
}
