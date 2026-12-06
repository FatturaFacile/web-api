// <copyright file="GrantCreditOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="GrantCreditOverrideCommand"/> (Laravel "CreditLimitService::grantOverride"); only a credit manager can
/// override a credit block.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="customers">The customer lookup.</param>
/// <param name="service">The credit limit service.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class GrantCreditOverrideCommandHandler(CreditManagerGuard guard, CreditCustomerLookup customers, CreditLimitService service, ICurrentUserService currentUser)
    : IRequestHandler<GrantCreditOverrideCommand, CreditOverrideDto>
{
    /// <inheritdoc/>
    public Task<CreditOverrideDto> Handle(GrantCreditOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditOverrideDto> HandleCoreAsync(GrantCreditOverrideCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        await customers.EnsureAsync(command.CustomerId, cancellationToken).ConfigureAwait(false);
        var userId = currentUser.UserId ?? throw new ForbiddenAccessException();
        var granted = await service.GrantOverrideAsync(command.CustomerId, command.Scope.Value!, command.Reason.Value!, command.ExpiresAt.Value, userId, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(granted);
    }
}
