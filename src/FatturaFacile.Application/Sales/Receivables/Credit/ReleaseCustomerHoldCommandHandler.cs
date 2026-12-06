// <copyright file="ReleaseCustomerHoldCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="ReleaseCustomerHoldCommand"/> (Laravel "ReleaseSalesOrderHoldAction"): only a credit manager can release a
/// hold, and the order leaves the credit hold when no other hold is active.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="holds">The order holds.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class ReleaseCustomerHoldCommandHandler(CreditManagerGuard guard, OrderHolds holds, ICurrentUserService currentUser)
    : IRequestHandler<ReleaseCustomerHoldCommand, HoldReleaseDto>
{
    /// <inheritdoc/>
    public Task<HoldReleaseDto> Handle(ReleaseCustomerHoldCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HoldReleaseDto> HandleCoreAsync(ReleaseCustomerHoldCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var hold = await holds.ReleaseAsync(command.HoldId, currentUser.UserId, command.Notes.Value, cancellationToken).ConfigureAwait(false);
        return new HoldReleaseDto(hold.Id.ToString(), hold.Status);
    }
}
