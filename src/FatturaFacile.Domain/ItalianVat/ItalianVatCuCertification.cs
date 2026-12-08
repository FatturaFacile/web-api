// <copyright file="ItalianVatCuCertification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The Certificazione Unica of one recipient and reason for a year (Laravel table "it_cu_certifications").
/// </summary>
/// <param name="year">The year of the payments.</param>
/// <param name="supplierId">The recipient contact.</param>
/// <param name="reasonCode">The reason (causale).</param>
public sealed class ItalianVatCuCertification(int year, Guid supplierId, string reasonCode) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the recipient name.</summary>
    public const int NameMaxLength = 200;

    /// <summary>The maximum length of the identifiers.</summary>
    public const int IdentifierMaxLength = 16;

    /// <summary>The maximum length of the reason code, as long as the register may write it.</summary>
    public const int ReasonMaxLength = 10;

    /// <summary>The maximum length of the kind.</summary>
    public const int KindMaxLength = 10;

    /// <summary>The maximum length of the status.</summary>
    public const int StatusMaxLength = 20;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the year.</summary>
    public int Year { get; } = year;

    /// <summary>Gets the recipient contact.</summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>Gets the reason code.</summary>
    public string ReasonCode { get; } = reasonCode;

    /// <summary>Gets the recipient name.</summary>
    public string RecipientName { get; private set; } = string.Empty;

    /// <summary>Gets the recipient tax code.</summary>
    public string? RecipientTaxCode { get; private set; }

    /// <summary>Gets the recipient VAT number.</summary>
    public string? RecipientVatNumber { get; private set; }

    /// <summary>Gets the recipient kind.</summary>
    public string RecipientKind { get; private set; } = ItalianVatCuRecipient.Legal;

    /// <summary>Gets the amount paid.</summary>
    public decimal GrossAmount { get; private set; }

    /// <summary>Gets the part not subject to withholding.</summary>
    public decimal NonTaxableAmount { get; private set; }

    /// <summary>Gets the taxable amount.</summary>
    public decimal TaxableAmount { get; private set; }

    /// <summary>Gets the tax withheld.</summary>
    public decimal WithheldAmount { get; private set; }

    /// <summary>Gets the contributions withheld.</summary>
    public decimal ContributionsAmount { get; private set; }

    /// <summary>Gets the number of payments.</summary>
    public int PaymentsCount { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; } = ItalianVatCuStatuses.Draft;

    /// <summary>Gets the validation issues as JSON.</summary>
    public string? ValidationErrorsJson { get; private set; }

    /// <summary>Gets when the certification was issued.</summary>
    public DateTime? IssuedAt { get; private set; }

    /// <summary>Gets a value indicating whether the certification was issued.</summary>
    public bool IsIssued => string.Equals(Status, ItalianVatCuStatuses.Issued, StringComparison.Ordinal);

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the content of a certification that was not issued.</summary>
    /// <param name="content">The content.</param>
    /// <param name="valid">Whether the content validates.</param>
    /// <param name="validationErrorsJson">The validation issues as JSON.</param>
    /// <exception cref="InvalidOperationException">The certification was issued.</exception>
    public void Rebuild(ItalianVatCuContent content, bool valid, string validationErrorsJson)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (IsIssued)
        {
            throw new InvalidOperationException("An issued certification cannot be rebuilt.");
        }

        var name = content.Recipient.Name;
        RecipientName = name.Length > NameMaxLength ? name[..NameMaxLength] : name;
        RecipientTaxCode = Limit(content.Recipient.TaxCode);
        RecipientVatNumber = Limit(content.Recipient.VatNumber);
        RecipientKind = content.Recipient.Kind;
        GrossAmount = content.Figures.Gross;
        NonTaxableAmount = content.Figures.NonTaxable;
        TaxableAmount = content.Figures.Taxable;
        WithheldAmount = content.Figures.Withheld;
        ContributionsAmount = content.Figures.Contributions;
        PaymentsCount = content.Figures.PaymentsCount;
        ValidationErrorsJson = validationErrorsJson;
        Status = valid ? ItalianVatCuStatuses.Validated : ItalianVatCuStatuses.Draft;
    }

    /// <summary>Gets the content of the certification.</summary>
    /// <returns>The content.</returns>
    public ItalianVatCuContent Content() => new(
        new ItalianVatCuRecipient(RecipientName, RecipientTaxCode, RecipientVatNumber, RecipientKind),
        ReasonCode,
        new ItalianVatCuFigures(GrossAmount, NonTaxableAmount, TaxableAmount, WithheldAmount, ContributionsAmount, PaymentsCount));

    /// <summary>Issues a validated certification.</summary>
    /// <param name="at">The instant.</param>
    /// <exception cref="InvalidOperationException">The certification is not validated.</exception>
    public void Issue(DateTime at)
    {
        if (!string.Equals(Status, ItalianVatCuStatuses.Validated, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a validated certification can be issued.");
        }

        Status = ItalianVatCuStatuses.Issued;
        IssuedAt = at;
    }

    private static string? Limit(string? value) => value is { Length: > IdentifierMaxLength } ? value[..IdentifierMaxLength] : value;
}
