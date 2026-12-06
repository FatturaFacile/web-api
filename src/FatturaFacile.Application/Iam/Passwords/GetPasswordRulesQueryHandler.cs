// <copyright file="GetPasswordRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="GetPasswordRulesQuery"/>.
/// </summary>
/// <param name="policies">The policy provider.</param>
public sealed class GetPasswordRulesQueryHandler(ISecurityPolicyProvider policies) : IRequestHandler<GetPasswordRulesQuery, PasswordPolicyDto>
{
    /// <inheritdoc/>
    public Task<PasswordPolicyDto> Handle(GetPasswordRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PasswordPolicyDto> HandleCoreAsync(GetPasswordRulesQuery request, CancellationToken cancellationToken) =>
        PasswordPolicyDto.From(await policies.ForTenantAsync(request.TenantId, cancellationToken).ConfigureAwait(false));
}
