// <copyright file="BeginPosSessionClosingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="BeginPosSessionClosingCommand"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="clock">The clock.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BeginPosSessionClosingCommandHandler(IRepository<PosSession> sessions, IDateTimeProvider clock, PosPresenter presenter, IUnitOfWork unitOfWork) : IRequestHandler<BeginPosSessionClosingCommand, PosSessionDto>
{
    /// <inheritdoc/>
    public Task<PosSessionDto> Handle(BeginPosSessionClosingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosSessionDto> HandleCoreAsync(BeginPosSessionClosingCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.Id);
        if (!PosSessionStatuses.HoldsTerminal(session.Status))
        {
            throw new BusinessRuleViolationException("pos_session_not_open", "The session is not open.");
        }

        if (string.Equals(session.Status, PosSessionStatuses.Open, StringComparison.Ordinal))
        {
            session.Status = PosSessionStatuses.ClosingControl;
            session.ClosingStartedAt = clock.UtcNow;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await presenter.SessionAsync(session, cancellationToken).ConfigureAwait(false);
    }
}
