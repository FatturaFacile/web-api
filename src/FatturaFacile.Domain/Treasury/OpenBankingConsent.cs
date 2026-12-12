// <copyright file="OpenBankingConsent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The access to a bank account granted through an open banking provider, table "open_banking_consents" (Laravel "OpenBankingConsent").
/// </summary>
public sealed class OpenBankingConsent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest driver name.</summary>
    public const int DriverMaxLength = 60;

    /// <summary>The longest external consent or payment identifier.</summary>
    public const int ExternalIdMaxLength = 190;

    /// <summary>The longest status.</summary>
    public const int StatusMaxLength = 20;

    /// <summary>The status of a consent that can be used.</summary>
    public const string Active = "active";

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenBankingConsent"/> class.
    /// </summary>
    /// <param name="driver">The provider driver.</param>
    /// <param name="iban">The IBAN of the account, without spaces.</param>
    /// <param name="externalConsentId">The identifier of the consent at the provider.</param>
    /// <param name="accessToken">The access token, protected.</param>
    /// <param name="status">The status.</param>
    /// <param name="expiresAt">When the consent expires, if it does.</param>
    public OpenBankingConsent(string driver, string iban, string externalConsentId, string? accessToken, string status, DateTime? expiresAt)
    {
        Driver = CatalogText.Required(driver, DriverMaxLength, nameof(driver));
        Iban = CatalogText.Required(iban, 34, nameof(iban));
        ExternalConsentId = CatalogText.Required(externalConsentId, ExternalIdMaxLength, nameof(externalConsentId));
        AccessToken = accessToken;
        Status = CatalogText.Required(status, StatusMaxLength, nameof(status));
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OpenBankingConsent"/> class for the persistence layer.
    /// </summary>
    private OpenBankingConsent()
    {
        Driver = Iban = ExternalConsentId = Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the provider driver.</summary>
    public string Driver { get; }

    /// <summary>Gets the IBAN of the account.</summary>
    public string Iban { get; }

    /// <summary>Gets the identifier of the consent at the provider.</summary>
    public string ExternalConsentId { get; }

    /// <summary>Gets the protected access token.</summary>
    public string? AccessToken { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; }

    /// <summary>Gets when the consent expires.</summary>
    public DateTime? ExpiresAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Tells whether the consent can still be used.</summary>
    /// <param name="now">The present moment (UTC).</param>
    /// <returns><see langword="true"/> when it is active and not expired.</returns>
    public bool IsActiveAt(DateTime now) => string.Equals(Status, Active, StringComparison.Ordinal) && (ExpiresAt is null || ExpiresAt > now);
}
