// <copyright file="DeleteItalianVatEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Handles <see cref="DeleteItalianVatEntryCommand"/>: the line is soft-deleted and its protocol number is never reused; a
/// printed line is refused with 409.
/// </summary>
/// <param name="entries">The register line repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteItalianVatEntryCommandHandler(IRepository<ItalianVatRegisterEntry> entries, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteItalianVatEntryCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteItalianVatEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteItalianVatEntryCommand command, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ItalianVatRefusals.EntryMissing();
        if (entry.IsLocked)
        {
            throw ItalianVatRefusals.Locked(entry.ProtocolNumber);
        }

        entries.Remove(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
