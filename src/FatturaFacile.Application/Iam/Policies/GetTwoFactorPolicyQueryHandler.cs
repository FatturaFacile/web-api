// <copyright file="GetTwoFactorPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="GetTwoFactorPolicyQuery"/>.
/// </summary>
/// <param name="policies">The policy provider.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetTwoFactorPolicyQueryHandler(ISecurityPolicyProvider policies, ITenantProvider tenantProvider)
    : IRequestHandler<GetTwoFactorPolicyQuery, TwoFactorPolicyDto>
{
    /// <inheritdoc/>
    public Task<TwoFactorPolicyDto> Handle(GetTwoFactorPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TwoFactorPolicyDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        TwoFactorPolicyDto.From(await policies.ForTenantAsync(tenantProvider.TenantId, cancellationToken).ConfigureAwait(false));
}
