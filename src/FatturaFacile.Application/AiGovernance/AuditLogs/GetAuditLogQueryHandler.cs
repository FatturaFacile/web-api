// <copyright file="GetAuditLogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Handles <see cref="GetAuditLogQuery"/>: a record of another company is as good as missing.
/// </summary>
/// <param name="logs">The register.</param>
public sealed class GetAuditLogQueryHandler(IRepository<AiAuditLog> logs) : IRequestHandler<GetAuditLogQuery, AuditLogDto>
{
    /// <inheritdoc/>
    public Task<AuditLogDto> Handle(GetAuditLogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<AuditLogDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var log = await logs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("ai_audit_log", id);
        return AuditLogDto.From(log);
    }
}
