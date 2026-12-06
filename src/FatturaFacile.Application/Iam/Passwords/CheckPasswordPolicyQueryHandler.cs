// <copyright file="CheckPasswordPolicyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="CheckPasswordPolicyQuery"/>.
/// </summary>
/// <param name="policies">The policy provider.</param>
public sealed class CheckPasswordPolicyQueryHandler(ISecurityPolicyProvider policies) : IRequestHandler<CheckPasswordPolicyQuery, PasswordCheck>
{
    /// <inheritdoc/>
    public Task<PasswordCheck> Handle(CheckPasswordPolicyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PasswordCheck> HandleCoreAsync(CheckPasswordPolicyQuery request, CancellationToken cancellationToken)
    {
        var policy = await policies.ForTenantAsync(request.TenantId, cancellationToken).ConfigureAwait(false);
        return PasswordPolicyEvaluator.Evaluate(request.Password, policy);
    }
}
