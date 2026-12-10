// <copyright file="ExchangePkceCodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// Handles <see cref="ExchangePkceCodeCommand"/>: the code is single use even when the verifier does not match; a code that is
/// unknown, used, expired, or whose verifier or account does not check out is a 400 "invalid_grant".
/// </summary>
/// <param name="store">The store of the authorization codes.</param>
/// <param name="users">The user directory.</param>
/// <param name="issuer">The issuer of the bearer tokens.</param>
/// <param name="devices">The device session service.</param>
/// <param name="tenant">The tenant scope of the request, set to the company of the grant because the exchange is anonymous.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExchangePkceCodeCommandHandler(
    IPkceCodeStore store,
    IUserDirectory users,
    IMobileTokenIssuer issuer,
    DeviceSessionService devices,
    ITenantProvider tenant,
    IUnitOfWork unitOfWork) : IRequestHandler<ExchangePkceCodeCommand, PkceTokenDto>
{
    /// <summary>The code of the problem of an authorization code that cannot be redeemed.</summary>
    public const string InvalidGrantCode = "invalid_grant";

    private const string InvalidGrantMessage = "The authorization code is invalid, expired or the verifier does not match.";

    /// <inheritdoc/>
    public Task<PkceTokenDto> Handle(ExchangePkceCodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PkceTokenDto> HandleCoreAsync(ExchangePkceCodeCommand request, CancellationToken cancellationToken)
    {
        var grant = await store.TakeAsync(PkceChallenge.HashCode(request.Code!), cancellationToken).ConfigureAwait(false);
        if (grant is not { TenantId: { } tenantId } || !PkceChallenge.Matches(grant.Challenge, request.CodeVerifier!))
        {
            throw new BadRequestException(InvalidGrantCode, InvalidGrantMessage);
        }

        var account = await users.FindAsync(grant.UserId, cancellationToken).ConfigureAwait(false);
        if (account is not { IsActive: true })
        {
            throw new BadRequestException(InvalidGrantCode, InvalidGrantMessage);
        }

        tenant.SetTenant(tenantId);
        var token = await issuer.IssueAsync(grant.UserId, cancellationToken).ConfigureAwait(false)
            ?? throw new BadRequestException(InvalidGrantCode, InvalidGrantMessage);
        var device = await devices.RegisterAsync(grant.UserId, request, token.UserSessionId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PkceTokenDto(token.AccessToken, "Bearer", token.ExpiresAt, token.RefreshToken, tenantId, device.Id);
    }
}
