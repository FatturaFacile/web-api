// <copyright file="ReverseItalianVatEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Handles <see cref="ReverseItalianVatEntryCommand"/>: a printed line is never altered, it is cancelled with an opposite line
/// in an open period of the same sectional.
/// </summary>
/// <param name="entries">The register line repository.</param>
/// <param name="provider">The sectional provider.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReverseItalianVatEntryCommandHandler(
    IRepository<ItalianVatRegisterEntry> entries,
    ItalianVatSectionProvider provider,
    ItalianVatNumbering numbering,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ReverseItalianVatEntryCommand, ItalianVatRegisterEntryDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatRegisterEntryDto> Handle(ReverseItalianVatEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatRegisterEntryDto> HandleCoreAsync(ReverseItalianVatEntryCommand command, CancellationToken cancellationToken)
    {
        var original = await entries.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ItalianVatRefusals.EntryMissing();
        var section = await provider.FindAsync(original.SectionId, cancellationToken).ConfigureAwait(false);
        var protocol = await numbering.ReserveAsync(section, command.EntryDate!.Value, cancellationToken).ConfigureAwait(false);
        var document = new ItalianVatDocumentDetails(
            original.DocumentKind,
            original.DocumentDate,
            original.DocumentNumber,
            original.DocumentTypeCode,
            original.ContactId,
            original.CounterpartyName,
            original.CounterpartyVat,
            ItalianVatVocabulary.SourceRegisterEntry,
            original.Id,
            Notes: command.Reason ?? ("Reversal of protocol " + original.ProtocolNumber.ToString(CultureInfo.InvariantCulture)));
        var reversal = new ItalianVatRegisterEntry(section, protocol, document, original.ToAmounts().Reversed());
        await entries.AddAsync(reversal, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianVatRegisterEntryDto>(reversal);
    }
}
