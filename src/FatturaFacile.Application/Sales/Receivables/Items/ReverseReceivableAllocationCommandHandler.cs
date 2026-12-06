// <copyright file="ReverseReceivableAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reverses an allocation (credit managers only).
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ReverseReceivableAllocationCommandHandler(
    CreditManagerGuard guard,
    ReceivableReconciler reconciler,
    ICurrentUserService currentUser)
    : IRequestHandler<ReverseReceivableAllocationCommand, ReceivableAllocationDto>
{
    /// <inheritdoc />
    public Task<ReceivableAllocationDto> Handle(ReverseReceivableAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivableAllocationDto> HandleCoreAsync(ReverseReceivableAllocationCommand request, CancellationToken cancellationToken)
    {

        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var allocation = await reconciler.ReverseAsync(request.AllocationId, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(allocation);
    }
}
