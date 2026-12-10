// <copyright file="RejectHitlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// Handles <see cref="RejectHitlCommand"/>.
/// </summary>
/// <param name="service">The review service.</param>
public sealed class RejectHitlCommandHandler(HitlReviewService service) : IRequestHandler<RejectHitlCommand, AuditLogDto>
{
    /// <inheritdoc/>
    public Task<AuditLogDto> Handle(RejectHitlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.DecideAsync(request.AuditLogId, approve: false, request.Notes.Value, cancellationToken);
    }
}
