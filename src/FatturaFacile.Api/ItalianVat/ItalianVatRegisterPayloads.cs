// <copyright file="ItalianVatRegisterPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.Bridge;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Application.ItalianVat.Registers;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the bodies of the register, print and bridge endpoints; a field of the wrong JSON type is reported with the rule
/// violations.
/// </summary>
public static class ItalianVatRegisterPayloads
{
    /// <summary>Reads the body of a new register line.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordItalianVatEntryCommand> ReadEntryAsync(JsonElement body, IValidator<RecordItalianVatEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordItalianVatEntryCommand
        {
            SectionId = reader.ReadGuid(body, "section_id").Value,
            EntryDate = reader.ReadDateOnly(body, "entry_date").Value,
            DocumentDate = reader.ReadDateOnly(body, "document_date").Value,
            DocumentNumber = reader.ReadString(body, "document_number").Value,
            DocumentKind = reader.ReadString(body, "document_kind").Value,
            DocumentTypeCode = reader.ReadString(body, "document_type_code").Value,
            ContactId = reader.ReadGuid(body, "contact_id").Value,
            CounterpartyName = reader.ReadString(body, "counterparty_name").Value,
            CounterpartyVat = reader.ReadString(body, "counterparty_vat").Value,
            TaxableAmount = reader.ReadDecimal(body, "taxable_amount").Value,
            VatRate = reader.ReadDecimal(body, "vat_rate").Value,
            VatAmount = reader.ReadDecimal(body, "vat_amount").Value,
            VatNature = reader.ReadString(body, "vat_nature").Value,
            ApplyProRata = reader.ReadBoolean(body, "apply_pro_rata").Value,
            DeductionPercentage = reader.ReadDecimal(body, "deduction_percentage").Value,
            NonDeductibleReason = reader.ReadString(body, "non_deductible_reason").Value,
            BranchId = reader.ReadGuid(body, "branch_id").Value,
            SeparateVatActivityArt36Id = reader.ReadGuid(body, "separate_vat_activity_art36_id").Value,
            SourceType = reader.ReadString(body, "source_type").Value,
            SourceId = reader.ReadGuid(body, "source_id").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a reversal.</summary>
    /// <param name="id">The line.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReverseItalianVatEntryCommand> ReadReversalAsync(Guid id, JsonElement body, IValidator<ReverseItalianVatEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReverseItalianVatEntryCommand(id)
        {
            EntryDate = reader.ReadDateOnly(body, "entry_date").Value,
            Reason = reader.ReadString(body, "reason").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a definitive print.</summary>
    /// <param name="sectionId">The sectional.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PrintItalianVatRegisterCommand> ReadPrintAsync(Guid sectionId, JsonElement body, IValidator<PrintItalianVatRegisterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PrintItalianVatRegisterCommand(sectionId)
        {
            Year = reader.ReadInt(body, "year").Value,
            PeriodTo = reader.ReadDateOnly(body, "period_to").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a corrispettivi bridge run.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordCorrispettiviCommand> ReadCorrispettiviAsync(JsonElement body, IValidator<RecordCorrispettiviCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordCorrispettiviCommand
        {
            From = reader.ReadDateOnly(body, "from").Value,
            To = reader.ReadDateOnly(body, "to").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
