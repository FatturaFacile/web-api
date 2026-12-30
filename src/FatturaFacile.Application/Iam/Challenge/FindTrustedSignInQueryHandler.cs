// <copyright file="FindTrustedSignInQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Handles <see cref="FindTrustedSignInQuery"/>.
/// </summary>
/// <param name="accounts">The account gateway (password check).</param>
/// <param name="factors">The second factor facts of the accounts.</param>
/// <param name="devices">The trusted devices.</param>
/// <param name="clock">The clock.</param>
public sealed class FindTrustedSignInQueryHandler(
    IAccountGateway accounts,
    IFactorAccountGateway factors,
    IRepository<TrustedDevice> devices,
    IDateTimeProvider clock) : IRequestHandler<FindTrustedSignInQuery, Guid?>
{
    /// <inheritdoc/>
    public Task<Guid?> Handle(FindTrustedSignInQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid?> HandleCoreAsync(FindTrustedSignInQuery request, CancellationToken cancellationToken)
    {
        var profile = await factors.FindByEmailAsync(request.Email.Trim(), cancellationToken).ConfigureAwait(false);
        if (profile is not { IsActive: true, EmailConfirmed: true, IsLockedOut: false } || profile.EnrolledMethods().Count == 0)
        {
            return null;
        }

        var hash = OpaqueToken.Hash(request.TrustedDeviceToken);
        var now = clock.UtcNow;
        var rows = await devices.ListAsync(d => d.UserId == profile.Id && d.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        return rows.Any(d => d.IsValid(now)) && await accounts.CheckPasswordAsync(profile.Id, request.Password, cancellationToken).ConfigureAwait(false)
            ? profile.Id
            : null;
    }
}
