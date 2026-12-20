// <copyright file="ArubaConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The connection of a company to Aruba. The credentials, the tokens and the webhook secret are kept protected.</summary>
public sealed class ArubaConfiguration : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The default code of the receiving channel of Aruba.</summary>
    public const string DefaultCodiceDestinatario = "KRRH6B9";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the environment, see <see cref="ArubaEnvironments"/>.</summary>
    public string Environment { get; set; } = ArubaEnvironments.Demo;

    /// <summary>Gets or sets the protected user name.</summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets the protected password.</summary>
    public string? Password { get; set; }

    /// <summary>Gets or sets the protected access token.</summary>
    public string? AccessToken { get; set; }

    /// <summary>Gets or sets the protected refresh token.</summary>
    public string? RefreshToken { get; set; }

    /// <summary>Gets or sets when the access token expires.</summary>
    public DateTime? AccessTokenExpiresAt { get; set; }

    /// <summary>Gets or sets when the refresh token expires.</summary>
    public DateTime? RefreshTokenExpiresAt { get; set; }

    /// <summary>Gets or sets the code the SDI uses to deliver invoices to the company.</summary>
    public string CodiceDestinatario { get; set; } = DefaultCodiceDestinatario;

    /// <summary>Gets or sets the protected secret that authenticates the calls of the webhook.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>Gets or sets the SHA-256 of the webhook secret, to find the configuration of a call.</summary>
    public string? WebhookSecretHash { get; set; }

    /// <summary>Gets or sets the VAT number of the sender of the invoices.</summary>
    public string? SenderVatCode { get; set; }

    /// <summary>Gets or sets the country of the sender of the invoices.</summary>
    public string SenderCountryCode { get; set; } = "IT";

    /// <summary>Gets or sets a value indicating whether Aruba signs the plain files it receives.</summary>
    public bool AutoSign { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the connection is in use.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets the plan, an index of <see cref="ArubaTier.All"/>.</summary>
    public int Tier { get; set; }

    /// <summary>Gets or sets the files per hour of the plan.</summary>
    public int HourlyLimit { get; set; } = ArubaTier.All[0].HourlyLimit;

    /// <summary>Gets or sets the files sent in the current hour.</summary>
    public int HourlyUsed { get; set; }

    /// <summary>Gets or sets when the current hour started.</summary>
    public DateTime? HourlyWindowStartedAt { get; set; }

    /// <summary>Gets or sets the files per year of the plan.</summary>
    public int AnnualLimit { get; set; } = ArubaTier.All[0].AnnualLimit;

    /// <summary>Gets or sets the space used at Aruba, in kilobytes.</summary>
    public int? UsedSpaceKb { get; set; }

    /// <summary>Gets or sets the space available at Aruba, in kilobytes.</summary>
    public int? MaxSpaceKb { get; set; }

    /// <summary>Gets or sets what Aruba knows about the user.</summary>
    public IReadOnlyDictionary<string, string?> UserInfo { get; set; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets or sets when the user last signed in.</summary>
    public DateTime? LastSigninAt { get; set; }

    /// <summary>Gets or sets when the connection was last tested.</summary>
    public DateTime? LastConnectionTestAt { get; set; }

    /// <summary>Gets or sets when the issued invoices were last aligned.</summary>
    public DateTime? LastSyncOutAt { get; set; }

    /// <summary>Gets or sets when the received invoices were last read.</summary>
    public DateTime? LastSyncInAt { get; set; }

    /// <summary>Gets or sets when the companies of the account were last read.</summary>
    public DateTime? LastMulticedentiSyncAt { get; set; }

    /// <summary>Gets or sets when the used space was last updated.</summary>
    public DateTime? LastUsageUpdateAt { get; set; }

    /// <summary>Gets or sets the last error of the connection.</summary>
    public string? LastError { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
