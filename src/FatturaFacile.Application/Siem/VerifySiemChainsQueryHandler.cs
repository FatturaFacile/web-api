// <copyright file="VerifySiemChainsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="VerifySiemChainsQuery"/>.</summary>
/// <param name="tenants">The tenant.</param>
/// <param name="verifier">The verifier.</param>
public sealed class VerifySiemChainsQueryHandler(
    ITenantProvider tenants,
    SiemChainVerifier verifier)
    : IRequestHandler<VerifySiemChainsQuery, ChainVerificationDto>
{
    /// <inheritdoc/>
    public Task<ChainVerificationDto> Handle(VerifySiemChainsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ChainVerificationDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenant = SiemScope.Tenant(tenants);
        return new ChainVerificationDto
        {
            AccessLog = await verifier.VerifyAsync<UserAccessLog>(tenant, cancellationToken).ConfigureAwait(false),
            PersonalDataJournal = await verifier.VerifyAsync<PersonalDataAccessLog>(tenant, cancellationToken).ConfigureAwait(false),
        };
    }
}
