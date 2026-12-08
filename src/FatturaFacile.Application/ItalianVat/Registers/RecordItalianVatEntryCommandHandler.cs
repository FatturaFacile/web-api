// <copyright file="RecordItalianVatEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Handles <see cref="RecordItalianVatEntryCommand"/>: the references must belong to the tenant, then the line takes the next
/// protocol of the sectional. The multi-branch tables of Mod 185 are not ported, so no branch or separate activity exists yet.
/// </summary>
/// <param name="sections">The sectional repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordItalianVatEntryCommandHandler(
    IRepository<ItalianVatSection> sections,
    IRepository<Contact> contacts,
    ItalianVatRegisterRecorder recorder,
    IMapper mapper) : IRequestHandler<RecordItalianVatEntryCommand, ItalianVatRegisterEntryDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatRegisterEntryDto> Handle(RecordItalianVatEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatRegisterEntryDto> HandleCoreAsync(RecordItalianVatEntryCommand command, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var section = await sections.GetByIdAsync(command.SectionId!.Value, cancellationToken).ConfigureAwait(false);
        if (section is null)
        {
            errors["section_id"] = ["The selected section id is invalid."];
        }

        if (command.ContactId is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            errors["contact_id"] = ["The selected contact id is invalid."];
        }

        if (command.BranchId is not null)
        {
            errors["branch_id"] = ["The selected branch id is invalid."];
        }

        if (command.SeparateVatActivityArt36Id is not null)
        {
            errors["separate_vat_activity_art36_id"] = ["The selected separate vat activity art36 id is invalid."];
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        var document = new ItalianVatDocumentDetails(
            command.DocumentKind ?? string.Empty,
            command.DocumentDate,
            command.DocumentNumber,
            command.DocumentTypeCode,
            command.ContactId,
            command.CounterpartyName,
            command.CounterpartyVat,
            command.SourceType,
            command.SourceId,
            Notes: command.Notes);
        var input = new ItalianVatRegisterInput(command.EntryDate!.Value, command.TaxableAmount!.Value, document)
        {
            VatRate = command.VatRate,
            VatAmount = command.VatAmount,
            VatNature = command.VatNature,
            ApplyProRata = command.ApplyProRata ?? false,
            DeductionPercentage = command.DeductionPercentage,
            NonDeductibleReason = command.NonDeductibleReason,
        };
        var entry = await recorder.RecordAsync(section!, input, cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianVatRegisterEntryDto>(entry);
    }
}
