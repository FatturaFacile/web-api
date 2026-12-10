// <copyright file="ShippingCarrier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A shipping carrier (table "shipping_carriers"): the connection of the tenant with a carrier through one of the carrier drivers.
/// The connection settings (login, secret, sender) are stored protected in <see cref="CredentialsProtected"/>. A carrier without a
/// tenant is shared by every tenant and read-only.
/// </summary>
/// <param name="code">The code (at most 50 characters, unique per tenant).</param>
/// <param name="name">The name (at most 150 characters).</param>
/// <param name="driver">The driver code (it never changes).</param>
public sealed class ShippingCarrier(string code, string name, string driver) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>
    /// The maximum length of a code.
    /// </summary>
    public const int CodeMaxLength = 50;

    /// <summary>
    /// The maximum length of a name.
    /// </summary>
    public const int NameMaxLength = 150;

    /// <summary>
    /// The maximum length of a driver code.
    /// </summary>
    public const int DriverMaxLength = 50;

    /// <summary>
    /// The maximum length of a contract number.
    /// </summary>
    public const int ContractNumberMaxLength = 100;

    /// <summary>
    /// The maximum length of a tracking URL template.
    /// </summary>
    public const int TrackingUrlMaxLength = 255;

    /// <summary>
    /// Gets the owning tenant; null for a carrier shared by every tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the code.
    /// </summary>
    public string Code { get; } = code;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; private set; } = name;

    /// <summary>
    /// Gets the driver code.
    /// </summary>
    public string Driver { get; } = driver;

    /// <summary>
    /// Gets the contract (account) number, if any.
    /// </summary>
    public string? ContractNumber { get; private set; }

    /// <summary>
    /// Gets the tracking URL template, if any.
    /// </summary>
    public string? TrackingUrlTemplate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the carrier can be used.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets the protected JSON of the connection settings, if any.
    /// </summary>
    public string? CredentialsProtected { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the descriptive fields.
    /// </summary>
    /// <param name="newName">The name.</param>
    /// <param name="contractNumber">The contract number.</param>
    /// <param name="trackingUrlTemplate">The tracking URL template.</param>
    /// <param name="isActive">Whether the carrier can be used.</param>
    public void Describe(string newName, string? contractNumber, string? trackingUrlTemplate, bool isActive)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);
        Name = newName;
        ContractNumber = contractNumber;
        TrackingUrlTemplate = trackingUrlTemplate;
        IsActive = isActive;
    }

    /// <summary>
    /// Stores the protected connection settings.
    /// </summary>
    /// <param name="credentialsProtected">The protected JSON, or null for none.</param>
    public void SetCredentials(string? credentialsProtected) => CredentialsProtected = credentialsProtected;
}
