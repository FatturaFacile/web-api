// <copyright file="DeleteCreditLimitCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="DeleteCreditLimitCommand"/>; only a credit manager can delete a limit, and the credit profile is kept in
/// line with the limit that remains in force.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="service">The credit limit service.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class DeleteCreditLimitCommandHandler(CreditManagerGuard guard, CreditLimitService service, ICurrentUserService currentUser)
    : IRequestHandler<DeleteCreditLimitCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCreditLimitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        await service.DeleteAsync(id, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
