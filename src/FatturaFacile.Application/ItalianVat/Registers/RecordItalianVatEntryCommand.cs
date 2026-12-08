// <copyright file="RecordItalianVatEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Records a document in a register ("POST /api/v1/italian-vat/register-entries", Laravel "RecordEntryRequest").
/// </summary>
public sealed record RecordItalianVatEntryCommand : ICommand<ItalianVatRegisterEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the sectional.</summary>
    public Guid? SectionId { get; init; }

    /// <summary>Gets the date of registration.</summary>
    public DateOnly? EntryDate { get; init; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; init; }

    /// <summary>Gets the number of the document.</summary>
    public string? DocumentNumber { get; init; }

    /// <summary>Gets the kind of the document.</summary>
    public string? DocumentKind { get; init; }

    /// <summary>Gets the FatturaPA document type.</summary>
    public string? DocumentTypeCode { get; init; }

    /// <summary>Gets the counterparty record.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the name of the counterparty.</summary>
    public string? CounterpartyName { get; init; }

    /// <summary>Gets the VAT number of the counterparty.</summary>
    public string? CounterpartyVat { get; init; }

    /// <summary>Gets the taxable amount.</summary>
    public decimal? TaxableAmount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the VAT.</summary>
    public decimal? VatAmount { get; init; }

    /// <summary>Gets the nature.</summary>
    public string? VatNature { get; init; }

    /// <summary>Gets a value indicating whether the pro-rata applies.</summary>
    public bool? ApplyProRata { get; init; }

    /// <summary>Gets the deductible percentage.</summary>
    public decimal? DeductionPercentage { get; init; }

    /// <summary>Gets the reason of the non-deductibility.</summary>
    public string? NonDeductibleReason { get; init; }

    /// <summary>Gets the branch (Mod 185).</summary>
    public Guid? BranchId { get; init; }

    /// <summary>Gets the separate VAT activity (Mod 185).</summary>
    public Guid? SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the type of the source record.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the source record.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
