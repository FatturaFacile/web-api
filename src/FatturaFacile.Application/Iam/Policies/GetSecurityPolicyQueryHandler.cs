// <copyright file="GetSecurityPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="GetSecurityPolicyQuery"/>.
/// </summary>
/// <param name="policies">The policy provider.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetSecurityPolicyQueryHandler(ISecurityPolicyProvider policies, ITenantProvider tenantProvider)
    : IRequestHandler<GetSecurityPolicyQuery, SecurityPolicyDto>
{
    /// <inheritdoc/>
    public Task<SecurityPolicyDto> Handle(GetSecurityPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SecurityPolicyDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        SecurityPolicyDto.From(await policies.ForTenantAsync(tenantProvider.TenantId, cancellationToken).ConfigureAwait(false));
}
