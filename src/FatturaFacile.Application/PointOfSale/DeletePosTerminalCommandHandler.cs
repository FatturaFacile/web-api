// <copyright file="DeletePosTerminalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="DeletePosTerminalCommand"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="sessions">The shifts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePosTerminalCommandHandler(IRepository<PosTerminal> terminals, IRepository<PosSession> sessions, IUnitOfWork unitOfWork) : IRequestHandler<DeletePosTerminalCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeletePosTerminalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeletePosTerminalCommand request, CancellationToken cancellationToken)
    {
        var terminal = await terminals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosTerminal), request.Id);
        var held = await sessions.AnyAsync(
            s => s.PosTerminalId == terminal.Id && (s.Status == PosSessionStatuses.Open || s.Status == PosSessionStatuses.ClosingControl),
            cancellationToken).ConfigureAwait(false);
        if (held)
        {
            throw new BusinessRuleViolationException("pos_terminal_has_open_session", "The terminal has an open session.");
        }

        terminals.Remove(terminal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
