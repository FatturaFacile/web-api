// <copyright file="ItalianVatRegisterEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// One line of an Italian VAT register (Laravel "VatRegisterEntry", table "it_vat_register_entries"). Amounts are signed: a
/// credit note is stored with negative amounts. Once a definitive print covers the line it can no longer be changed or
/// deleted: a correction is a new, opposite line.
/// </summary>
public sealed class ItalianVatRegisterEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatRegisterEntry"/> class.
    /// </summary>
    /// <param name="section">The sectional of the line.</param>
    /// <param name="protocol">The position of the line.</param>
    /// <param name="details">The document.</param>
    /// <param name="amounts">The signed amounts.</param>
    public ItalianVatRegisterEntry(ItalianVatSection section, ItalianVatProtocol protocol, ItalianVatDocumentDetails details, ItalianVatAmounts amounts)
    {
        ArgumentNullException.ThrowIfNull(section);
        ArgumentNullException.ThrowIfNull(protocol);
        ArgumentNullException.ThrowIfNull(details);
        ArgumentNullException.ThrowIfNull(amounts);
        if (protocol.Number < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(protocol), protocol.Number, "The protocol number must be positive.");
        }

        SectionId = protocol.SectionId;
        RegisterType = section.RegisterType;
        ProtocolNumber = protocol.Number;
        EntryDate = protocol.EntryDate;
        Year = protocol.EntryDate.Year;
        DocumentKind = details.DocumentKind;
        DocumentDate = details.DocumentDate;
        DocumentNumber = details.DocumentNumber;
        DocumentTypeCode = details.DocumentTypeCode;
        ContactId = details.ContactId;
        CounterpartyName = details.CounterpartyName;
        CounterpartyVat = details.CounterpartyVat;
        SourceType = details.SourceType;
        SourceId = details.SourceId;
        BranchId = details.BranchId;
        SeparateVatActivityArt36Id = details.SeparateVatActivityArt36Id;
        Notes = details.Notes;
        TaxableAmount = amounts.TaxableAmount;
        VatRate = amounts.VatRate;
        VatAmount = amounts.VatAmount;
        VatNature = amounts.VatNature;
        GrossAmount = amounts.GrossAmount;
        DeductionPercentage = amounts.DeductionPercentage;
        DeductibleVat = amounts.DeductibleVat;
        NonDeductibleVat = amounts.NonDeductibleVat;
        NonDeductibleReason = amounts.NonDeductibleReason;
    }

    private ItalianVatRegisterEntry()
    {
        RegisterType = string.Empty;
        DocumentKind = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the sectional.</summary>
    public Guid SectionId { get; }

    /// <summary>Gets the register.</summary>
    public string RegisterType { get; }

    /// <summary>Gets the register year.</summary>
    public int Year { get; }

    /// <summary>Gets the progressive protocol number of the sectional and year.</summary>
    public int ProtocolNumber { get; }

    /// <summary>Gets the date of registration.</summary>
    public DateOnly EntryDate { get; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; private set; }

    /// <summary>Gets the number of the document.</summary>
    public string? DocumentNumber { get; }

    /// <summary>Gets the kind of the document.</summary>
    public string DocumentKind { get; }

    /// <summary>Gets the FatturaPA document type.</summary>
    public string? DocumentTypeCode { get; }

    /// <summary>Gets the customer or supplier.</summary>
    public Guid? ContactId { get; private set; }

    /// <summary>Gets the name of the counterparty.</summary>
    public string? CounterpartyName { get; }

    /// <summary>Gets the VAT number of the counterparty.</summary>
    public string? CounterpartyVat { get; }

    /// <summary>Gets the taxable amount.</summary>
    public decimal TaxableAmount { get; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal VatRate { get; }

    /// <summary>Gets the VAT.</summary>
    public decimal VatAmount { get; }

    /// <summary>Gets the nature of an operation without VAT.</summary>
    public string? VatNature { get; }

    /// <summary>Gets the taxable amount plus VAT.</summary>
    public decimal GrossAmount { get; }

    /// <summary>Gets the deductible percentage.</summary>
    public decimal DeductionPercentage { get; }

    /// <summary>Gets the deductible VAT.</summary>
    public decimal DeductibleVat { get; }

    /// <summary>Gets the non-deductible VAT.</summary>
    public decimal NonDeductibleVat { get; }

    /// <summary>Gets the reason of the non-deductibility.</summary>
    public string? NonDeductibleReason { get; }

    /// <summary>Gets the type of the source record.</summary>
    public string? SourceType { get; }

    /// <summary>Gets the source record.</summary>
    public Guid? SourceId { get; private set; }

    /// <summary>Gets the branch.</summary>
    public Guid? BranchId { get; private set; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Guid? SeparateVatActivityArt36Id { get; private set; }

    /// <summary>Gets the definitive print that covers the line.</summary>
    public Guid? PrintId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; }

    /// <summary>Gets a value indicating whether a definitive print locks the line.</summary>
    public bool IsLocked => PrintId is not null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Reads the signed amounts as one value.
    /// </summary>
    /// <returns>The amounts.</returns>
    public ItalianVatAmounts ToAmounts() =>
        new(TaxableAmount, VatRate, VatAmount, VatNature, GrossAmount, DeductionPercentage, DeductibleVat, NonDeductibleVat, NonDeductibleReason);

    /// <summary>
    /// Locks the line under a definitive print.
    /// </summary>
    /// <param name="printId">The print.</param>
    /// <exception cref="InvalidOperationException">The line is already printed.</exception>
    public void AttachPrint(Guid printId) => PrintId = PrintId is null ? printId : throw new InvalidOperationException("A printed line cannot be changed.");
}
