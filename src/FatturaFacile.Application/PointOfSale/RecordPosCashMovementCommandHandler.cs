// <copyright file="RecordPosCashMovementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="RecordPosCashMovementCommand"/>.</summary>
/// <param name="sessions">The shifts.</param>
/// <param name="movements">The movements.</param>
/// <param name="drawer">The cash drawer.</param>
/// <param name="currentUser">The cashier.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordPosCashMovementCommandHandler(IRepository<PosSession> sessions, IRepository<PosCashMovement> movements, PosCashDrawer drawer, ICurrentUserService currentUser, IDateTimeProvider clock, IMapper mapper, IUnitOfWork unitOfWork) : IRequestHandler<RecordPosCashMovementCommand, PosCashMovementResult>
{
    /// <inheritdoc/>
    public Task<PosCashMovementResult> Handle(RecordPosCashMovementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosCashMovementResult> HandleCoreAsync(RecordPosCashMovementCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosSession), request.SessionId);
        var key = request.ClientOfflineUuid!.Value;
        var existing = (await movements.ListAsync(m => m.ClientOfflineUuid == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return new PosCashMovementResult(mapper.Map<PosCashMovementDto>(existing), Created: false);
        }

        if (!string.Equals(session.Status, PosSessionStatuses.Open, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("pos_session_not_open", "The session is not open.");
        }

        var amount = Math.Round(request.Amount!.Value, 2, MidpointRounding.AwayFromZero);
        if (!string.Equals(request.Type, PosCashMovementTypes.CashIn, StringComparison.Ordinal))
        {
            var available = await drawer.ExpectedCashAsync(session, cancellationToken).ConfigureAwait(false);
            if (available < amount)
            {
                // The amount in the drawer is not disclosed: the count of the closure is blind.
                throw new BusinessRuleViolationException("pos_cash_drawer_insufficient", "The cash drawer does not hold that much cash.");
            }
        }

        var movement = new PosCashMovement
        {
            PosSessionId = session.Id,
            ClientOfflineUuid = key,
            UserId = currentUser.UserId,
            Type = request.Type!,
            Amount = amount,
            Reason = request.Reason,
            Reference = request.Reference,
            OccurredAt = request.OccurredAt?.UtcDateTime ?? clock.UtcNow,
        };
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        session.LastMovementAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PosCashMovementResult(mapper.Map<PosCashMovementDto>(movement), Created: true);
    }
}
