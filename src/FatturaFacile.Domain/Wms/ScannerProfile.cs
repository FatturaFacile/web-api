// <copyright file="ScannerProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A scanner hardware profile (Zebra DataWedge, Honeywell, Datalogic, UHF RFID, camera or keyboard wedge settings) that devices
/// share, table "wms_scanner_profiles" (Laravel "WmsScannerProfile").
/// </summary>
public sealed class ScannerProfile : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest description.</summary>
    public const int DescriptionMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScannerProfile"/> class.
    /// </summary>
    /// <param name="terms">The terms.</param>
    public ScannerProfile(ScannerProfileTerms terms)
    {
        Code = string.Empty;
        Name = string.Empty;
        VendorDriver = string.Empty;
        Change(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="ScannerProfile"/> class for the persistence layer.</summary>
    private ScannerProfile()
    {
        Code = string.Empty;
        Name = string.Empty;
        VendorDriver = string.Empty;
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the vendor driver.</summary>
    public string VendorDriver { get; private set; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets the intent and SDK settings, a JSON object.</summary>
    public string? ConfigJson { get; private set; }

    /// <summary>Gets the enabled symbologies, a JSON array.</summary>
    public string? SymbologiesJson { get; private set; }

    /// <summary>Gets the feedback rules, a JSON object.</summary>
    public string? FeedbackRulesJson { get; private set; }

    /// <summary>Gets the keyboard wedge settings, a JSON object.</summary>
    public string? WedgeJson { get; private set; }

    /// <summary>Gets the offline conflict policy of the profile.</summary>
    public string? ConflictPolicy { get; private set; }

    /// <summary>Gets a value indicating whether new devices of the driver get this profile.</summary>
    public bool IsDefault { get; private set; }

    /// <summary>Gets a value indicating whether the profile is usable.</summary>
    public bool IsActive { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Replaces the editable values.</summary>
    /// <param name="terms">The terms.</param>
    /// <exception cref="ArgumentOutOfRangeException">The driver or the conflict policy is unknown.</exception>
    public void Change(ScannerProfileTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Code = CatalogText.Required(terms.Code, CodeMaxLength, nameof(terms));
        Name = CatalogText.Required(terms.Name, NameMaxLength, nameof(terms));
        VendorDriver = WmsScannerDrivers.All.Contains(terms.VendorDriver, StringComparer.Ordinal) ? terms.VendorDriver : throw new ArgumentOutOfRangeException(nameof(terms), terms.VendorDriver, "Unknown scanner driver.");
        Description = CatalogText.Optional(terms.Description, DescriptionMaxLength, nameof(terms));
        ConfigJson = terms.ConfigJson;
        SymbologiesJson = terms.SymbologiesJson;
        FeedbackRulesJson = terms.FeedbackRulesJson;
        WedgeJson = terms.WedgeJson;
        ConflictPolicy = terms.ConflictPolicy is null || WmsScanConflictPolicies.All.Contains(terms.ConflictPolicy, StringComparer.Ordinal)
            ? terms.ConflictPolicy
            : throw new ArgumentOutOfRangeException(nameof(terms), terms.ConflictPolicy, "Unknown conflict policy.");
        IsDefault = terms.IsDefault;
        IsActive = terms.IsActive;
    }

    /// <summary>Takes the default flag away, because another profile of the driver became the default.</summary>
    public void ClearDefault() => IsDefault = false;
}
