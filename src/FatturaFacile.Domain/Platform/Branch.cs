// <copyright file="Branch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A branch location of a tenant (table "company_branch_locations"); the active branch of a request comes from the
/// "X-Active-Branch-Id" header.
/// </summary>
public sealed class Branch : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Branch"/> class.
    /// </summary>
    /// <param name="branchCode">The branch code, unique within the tenant.</param>
    /// <param name="name">The display name.</param>
    /// <param name="branchType">The kind of location.</param>
    public Branch(string branchCode, string name, BranchType branchType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(branchCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        BranchCode = branchCode.Trim().ToUpperInvariant();
        Name = name.Trim();
        BranchType = branchType;
        DefaultLanguage = "it";
        AddressCountry = "IT";
        IsActive = true;
        IsHeadquarters = branchType == BranchType.Headquarters;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets or sets the branch code, unique within the tenant.
    /// </summary>
    public string BranchCode { get; set; }

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the kind of location.
    /// </summary>
    public BranchType BranchType { get; set; }

    /// <summary>
    /// Gets or sets the Swiss canton code, when the branch is in Switzerland.
    /// </summary>
    public string? CantonCode { get; set; }

    /// <summary>
    /// Gets or sets the default document language of the branch.
    /// </summary>
    public string DefaultLanguage { get; set; }

    /// <summary>
    /// Gets or sets the street address.
    /// </summary>
    public string? AddressStreet { get; set; }

    /// <summary>
    /// Gets or sets the city.
    /// </summary>
    public string? AddressCity { get; set; }

    /// <summary>
    /// Gets or sets the postal code.
    /// </summary>
    public string? AddressPostalCode { get; set; }

    /// <summary>
    /// Gets or sets the ISO 3166-1 alpha-2 country of the address.
    /// </summary>
    public string AddressCountry { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the branch is active; inactive branches cannot be selected as active branch.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the branch is the headquarters.
    /// </summary>
    public bool IsHeadquarters { get; set; }

    /// <summary>
    /// Gets or sets the BUR number or REE establishment number of a Swiss branch.
    /// </summary>
    public string? BurReeEstablishmentId { get; set; }

    /// <summary>
    /// Gets or sets the ZEFIX UID of a Swiss branch.
    /// </summary>
    public string? ZefixBranchUid { get; set; }

    /// <summary>
    /// Gets or sets the QR-IBAN of the QR-bills of the branch.
    /// </summary>
    public string? QrIban { get; set; }

    /// <summary>
    /// Gets or sets the bank account of the QR-IBAN.
    /// </summary>
    public Guid? BankAccountId { get; set; }

    /// <summary>
    /// Gets or sets the province of the REA office of an Italian local unit.
    /// </summary>
    public string? ReaOfficeProvince { get; set; }

    /// <summary>
    /// Gets or sets the REA number of an Italian local unit.
    /// </summary>
    public string? ReaLocalUnitNumber { get; set; }

    /// <summary>
    /// Gets or sets the separate VAT activity of art. 36 DPR 633/72 of the branch.
    /// </summary>
    public Guid? SeparateVatActivityArt36Id { get; set; }

    /// <summary>
    /// Gets or sets the default warehouse.
    /// </summary>
    public Guid? DefaultWarehouseId { get; set; }

    /// <summary>
    /// Gets or sets the default bank account.
    /// </summary>
    public Guid? DefaultBankAccountId { get; set; }

    /// <summary>
    /// Gets or sets the default geographic price list.
    /// </summary>
    public Guid? DefaultGeoPriceListId { get; set; }

    /// <summary>
    /// Gets or sets the header of the documents of the branch, as HTML.
    /// </summary>
    public string? LetterheadHeaderHtml { get; set; }

    /// <summary>
    /// Gets or sets the footer of the documents of the branch, as HTML.
    /// </summary>
    public string? LetterheadFooterHtml { get; set; }

    /// <summary>
    /// Gets or sets the media of the logo.
    /// </summary>
    public Guid? LogoMediaId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Renames the branch.
    /// </summary>
    /// <param name="name">The display name.</param>
    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    /// <summary>
    /// Sets the postal address.
    /// </summary>
    /// <param name="street">The street.</param>
    /// <param name="city">The city.</param>
    /// <param name="postalCode">The postal code.</param>
    /// <param name="country">The ISO 3166-1 alpha-2 country.</param>
    /// <param name="cantonCode">The Swiss canton code, when applicable.</param>
    public void SetAddress(string? street, string? city, string? postalCode, string country, string? cantonCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        AddressStreet = Normalize(street);
        AddressCity = Normalize(city);
        AddressPostalCode = Normalize(postalCode);
        AddressCountry = country.Trim().ToUpperInvariant();
        CantonCode = Normalize(cantonCode)?.ToUpperInvariant();
    }

    /// <summary>
    /// Sets the default document language.
    /// </summary>
    /// <param name="language">The two-letter language.</param>
    public void SetDefaultLanguage(string language)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        DefaultLanguage = language.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Marks or unmarks the branch as headquarters.
    /// </summary>
    /// <param name="isHeadquarters">Whether the branch is the headquarters.</param>
    public void SetHeadquarters(bool isHeadquarters) => IsHeadquarters = isHeadquarters;

    /// <summary>
    /// Activates the branch.
    /// </summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Deactivates the branch.
    /// </summary>
    public void Deactivate() => IsActive = false;

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
