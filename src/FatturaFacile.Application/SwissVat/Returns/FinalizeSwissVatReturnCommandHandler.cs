// <copyright file="FinalizeSwissVatReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="FinalizeSwissVatReturnCommand"/>: a calculated return whose quadratura checks passed and whose reverse-charge
/// entries are all decided is frozen, and its confirmed entries become declared. A finalized return, a return that was not
/// calculated, one whose quadratura failed and one with pending entries are refused (422).
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FinalizeSwissVatReturnCommandHandler(
    IRepository<SwissVatReturn> returns,
    IRepository<SwissVatBezugsteuerEntry> entries,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<FinalizeSwissVatReturnCommand, SwissVatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<SwissVatDeclarationDto> Handle(FinalizeSwissVatReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatDeclarationDto> HandleCoreAsync(FinalizeSwissVatReturnCommand command, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        if (swissReturn.IsLocked)
        {
            throw SwissVatRefusals.ReturnLocked();
        }

        if (string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnDraft, StringComparison.Ordinal))
        {
            throw SwissVatRefusals.NotCalculated();
        }

        if (!swissReturn.QuadraturaPassed)
        {
            throw SwissVatRefusals.QuadraturaBlocked();
        }

        var pending = await SwissVatPendingEntries.CountAsync(entries, swissReturn, cancellationToken).ConfigureAwait(false);
        if (pending > 0)
        {
            throw SwissVatRefusals.EntriesPending(pending);
        }

        swissReturn.Finalize(currentUser.UserId, clock.UtcNow);
        returns.Update(swissReturn);
        var returnId = swissReturn.Id;
        foreach (var entry in await entries.ListAsync(e => e.SwissVatReturnId == returnId && e.Status == SwissVatVocabulary.BezugsteuerConfirmed, cancellationToken).ConfigureAwait(false))
        {
            entry.MarkDeclared();
            entries.Update(entry);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatDeclarationDto.From(swissReturn);
    }
}
