// <copyright file="GetSignatureAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetSignatureAuditQuery"/>.</summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="logs">The audit entries.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSignatureAuditQueryHandler(SignatureEnvelopeFinder finder, IRepository<SignatureAuditLog> logs, SignatureAuditTrail audit, IMapper mapper)
    : IRequestHandler<GetSignatureAuditQuery, SignatureAuditTrailDto>
{
    /// <inheritdoc/>
    public Task<SignatureAuditTrailDto> Handle(GetSignatureAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureAuditTrailDto> HandleCoreAsync(GetSignatureAuditQuery request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var entries = await logs.ListAsync(l => l.EnvelopeId == envelope.Id, cancellationToken).ConfigureAwait(false);
        var chainValid = await audit.VerifyChainAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
        return new SignatureAuditTrailDto([.. entries.OrderBy(e => e.Sequence).Select(mapper.Map<SignatureAuditEntryDto>)], chainValid);
    }
}
