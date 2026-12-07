// <copyright file="SwissStatutoryNote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The notes (Anhang) a Swiss company adds to the annual accounts of a fiscal year (Laravel "SwissStatutoryNote", table
/// "gl_swiss_statutory_notes"): the full-time equivalents band, the valuation principles, pledged assets, leasing and pension fund
/// commitments, fire insurance values, subsequent events and the auditor fees. One row per fiscal year.
/// </summary>
/// <param name="fiscalYearId">The fiscal year.</param>
public sealed class SwissStatutoryNote(Guid fiscalYearId) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the details of a commitment.
    /// </summary>
    public const int DetailsMaxLength = 5000;

    /// <summary>
    /// The maximum length of the subsequent events.
    /// </summary>
    public const int SubsequentEventsMaxLength = 10000;

    /// <summary>
    /// The maximum length of the valuation principles.
    /// </summary>
    public const int ValuationMaxLength = 20000;

    /// <summary>
    /// The number of decimals of the amounts.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the fiscal year the notes are for.
    /// </summary>
    public Guid FiscalYearId { get; } = fiscalYearId;

    /// <summary>
    /// Gets the band of full-time equivalents, see <see cref="SwissAnhangFteBands"/>.
    /// </summary>
    public string FteBand { get; private set; } = SwissAnhangFteBands.UpTo10;

    /// <summary>
    /// Gets the valuation principles.
    /// </summary>
    public string? ValuationPrinciples { get; private set; }

    /// <summary>
    /// Gets the amount of the assets pledged to secure own liabilities.
    /// </summary>
    public decimal PledgedAssetsAmount { get; private set; }

    /// <summary>
    /// Gets the details of the pledged assets.
    /// </summary>
    public string? PledgedAssetsDetails { get; private set; }

    /// <summary>
    /// Gets the amount of the leasing commitments that do not fall due within a year.
    /// </summary>
    public decimal LeasingCommitmentsAmount { get; private set; }

    /// <summary>
    /// Gets the details of the leasing commitments.
    /// </summary>
    public string? LeasingCommitmentsDetails { get; private set; }

    /// <summary>
    /// Gets the liabilities towards pension funds, or <see langword="null"/> when there are none to report.
    /// </summary>
    public decimal? PensionFundLiabilitiesAmount { get; private set; }

    /// <summary>
    /// Gets the details of the liabilities towards pension funds.
    /// </summary>
    public string? PensionFundLiabilitiesDetails { get; private set; }

    /// <summary>
    /// Gets the fire insurance values as stored JSON (an array or an object), or <see langword="null"/>.
    /// </summary>
    public string? FireInsuranceValuesJson { get; private set; }

    /// <summary>
    /// Gets the events after the balance sheet date.
    /// </summary>
    public string? SubsequentEvents { get; private set; }

    /// <summary>
    /// Gets the auditor fees for the audit.
    /// </summary>
    public decimal AuditorFeesAudit { get; private set; }

    /// <summary>
    /// Gets the auditor fees for other services.
    /// </summary>
    public decimal AuditorFeesOther { get; private set; }

    /// <summary>
    /// Gets the other disclosures as stored JSON (an array or an object), or <see langword="null"/>.
    /// </summary>
    public string? ExtraDisclosuresJson { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the band of full-time equivalents; null restores the default.
    /// </summary>
    /// <param name="band">The band.</param>
    /// <exception cref="ArgumentException">The band is not an accepted one.</exception>
    public void SetFteBand(string? band)
    {
        if (band is not null && !SwissAnhangFteBands.IsValid(band))
        {
            throw new ArgumentException("The band of full-time equivalents is not valid.", nameof(band));
        }

        FteBand = band ?? SwissAnhangFteBands.UpTo10;
    }

    /// <summary>
    /// Sets the valuation principles.
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> for none.</param>
    public void SetValuationPrinciples(string? text) => ValuationPrinciples = CatalogText.Optional(text, ValuationMaxLength, nameof(text));

    /// <summary>
    /// Sets the pledged assets amount; null means zero.
    /// </summary>
    /// <param name="amount">The amount, not negative.</param>
    public void SetPledgedAssetsAmount(decimal? amount) => PledgedAssetsAmount = Rounded(amount);

    /// <summary>
    /// Sets the details of the pledged assets.
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> for none.</param>
    public void SetPledgedAssetsDetails(string? text) => PledgedAssetsDetails = CatalogText.Optional(text, DetailsMaxLength, nameof(text));

    /// <summary>
    /// Sets the leasing commitments amount; null means zero.
    /// </summary>
    /// <param name="amount">The amount, not negative.</param>
    public void SetLeasingCommitmentsAmount(decimal? amount) => LeasingCommitmentsAmount = Rounded(amount);

    /// <summary>
    /// Sets the details of the leasing commitments.
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> for none.</param>
    public void SetLeasingCommitmentsDetails(string? text) => LeasingCommitmentsDetails = CatalogText.Optional(text, DetailsMaxLength, nameof(text));

    /// <summary>
    /// Sets the pension fund liabilities amount; null means there is nothing to report.
    /// </summary>
    /// <param name="amount">The amount, not negative.</param>
    public void SetPensionFundLiabilitiesAmount(decimal? amount) => PensionFundLiabilitiesAmount = amount is null ? null : Rounded(amount);

    /// <summary>
    /// Sets the details of the pension fund liabilities.
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> for none.</param>
    public void SetPensionFundLiabilitiesDetails(string? text) => PensionFundLiabilitiesDetails = CatalogText.Optional(text, DetailsMaxLength, nameof(text));

    /// <summary>
    /// Sets the fire insurance values.
    /// </summary>
    /// <param name="json">The JSON array or object, or <see langword="null"/> for none.</param>
    public void SetFireInsuranceValues(string? json) => FireInsuranceValuesJson = json;

    /// <summary>
    /// Sets the events after the balance sheet date.
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> for none.</param>
    public void SetSubsequentEvents(string? text) => SubsequentEvents = CatalogText.Optional(text, SubsequentEventsMaxLength, nameof(text));

    /// <summary>
    /// Sets the auditor fees for the audit; null means zero.
    /// </summary>
    /// <param name="amount">The amount, not negative.</param>
    public void SetAuditorFeesAudit(decimal? amount) => AuditorFeesAudit = Rounded(amount);

    /// <summary>
    /// Sets the auditor fees for other services; null means zero.
    /// </summary>
    /// <param name="amount">The amount, not negative.</param>
    public void SetAuditorFeesOther(decimal? amount) => AuditorFeesOther = Rounded(amount);

    /// <summary>
    /// Sets the other disclosures.
    /// </summary>
    /// <param name="json">The JSON array or object, or <see langword="null"/> for none.</param>
    public void SetExtraDisclosures(string? json) => ExtraDisclosuresJson = json;

    private static decimal Rounded(decimal? value) =>
        value < 0m
            ? throw new ArgumentOutOfRangeException(nameof(value), "An amount cannot be negative.")
            : decimal.Round(value ?? 0m, AmountDecimals, MidpointRounding.AwayFromZero);
}
