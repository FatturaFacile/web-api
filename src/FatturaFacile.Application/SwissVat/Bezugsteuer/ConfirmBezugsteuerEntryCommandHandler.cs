// <copyright file="ConfirmBezugsteuerEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Handles <see cref="ConfirmBezugsteuerEntryCommand"/>: a detected or excluded entry becomes confirmed; a declared entry is
/// frozen (422).
/// </summary>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmBezugsteuerEntryCommandHandler(
    IRepository<SwissVatBezugsteuerEntry> entries,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ConfirmBezugsteuerEntryCommand, SwissVatBezugsteuerDto>
{
    /// <inheritdoc/>
    public Task<SwissVatBezugsteuerDto> Handle(ConfirmBezugsteuerEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatBezugsteuerDto> HandleCoreAsync(ConfirmBezugsteuerEntryCommand command, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.BezugsteuerMissing();
        if (entry.IsDeclared)
        {
            throw SwissVatRefusals.EntryDeclared();
        }

        entry.Confirm(currentUser.UserId, clock.UtcNow);
        entries.Update(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatBezugsteuerDto.From(entry);
    }
}
