// <copyright file="RevokeCreditOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="RevokeCreditOverrideCommand"/> (Laravel "CreditLimitService::revokeOverride"); only a credit manager can
/// revoke an override, and one already revoked is a validation error.
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="service">The credit limit service.</param>
/// <param name="currentUser">The authenticated user.</param>
public sealed class RevokeCreditOverrideCommandHandler(CreditManagerGuard guard, CreditLimitService service, ICurrentUserService currentUser)
    : IRequestHandler<RevokeCreditOverrideCommand, CreditOverrideDto>
{
    /// <inheritdoc/>
    public Task<CreditOverrideDto> Handle(RevokeCreditOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditOverrideDto> HandleCoreAsync(RevokeCreditOverrideCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var userId = currentUser.UserId ?? throw new ForbiddenAccessException();
        var revoked = await service.RevokeOverrideAsync(command.Id, userId, command.Reason.Value, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(revoked);
    }
}
