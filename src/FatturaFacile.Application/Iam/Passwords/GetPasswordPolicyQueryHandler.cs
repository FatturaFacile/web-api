// <copyright file="GetPasswordPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="GetPasswordPolicyQuery"/>: the rules of the active tenant, else of the tenant the user switched
/// to last, else the defaults.
/// </summary>
/// <param name="policies">The policy provider.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="accounts">The account gateway.</param>
public sealed class GetPasswordPolicyQueryHandler(
    ISecurityPolicyProvider policies,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IAccountGateway accounts) : IRequestHandler<GetPasswordPolicyQuery, PasswordPolicyDto>
{
    /// <inheritdoc/>
    public Task<PasswordPolicyDto> Handle(GetPasswordPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PasswordPolicyDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId;
        if (tenantId is null && currentUser.UserId is { } userId)
        {
            tenantId = (await accounts.FindByIdAsync(userId, cancellationToken).ConfigureAwait(false))?.PreferredTenantId;
        }

        return PasswordPolicyDto.From(await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false));
    }
}
