// <copyright file="VerifyAuditChainQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Common;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Handles <see cref="VerifyAuditChainQuery"/>.
/// </summary>
/// <param name="logger">The register writer and verifier.</param>
public sealed class VerifyAuditChainQueryHandler(AiAuditLogger logger) : IRequestHandler<VerifyAuditChainQuery, AuditChainDto>
{
    /// <inheritdoc/>
    public Task<AuditChainDto> Handle(VerifyAuditChainQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return logger.VerifyAsync(cancellationToken);
    }
}
