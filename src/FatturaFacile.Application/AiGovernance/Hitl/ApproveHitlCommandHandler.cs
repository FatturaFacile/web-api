// <copyright file="ApproveHitlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.Hitl;

/// <summary>
/// Handles <see cref="ApproveHitlCommand"/>.
/// </summary>
/// <param name="service">The review service.</param>
public sealed class ApproveHitlCommandHandler(HitlReviewService service) : IRequestHandler<ApproveHitlCommand, AuditLogDto>
{
    /// <inheritdoc/>
    public Task<AuditLogDto> Handle(ApproveHitlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.DecideAsync(request.AuditLogId, approve: true, request.Notes.Value, cancellationToken);
    }
}
