// <copyright file="RebuildIndexCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Handles <see cref="RebuildIndexCommand"/> (Laravel "RebuildTenantVectorIndexJob"). There is no queue worker in this API, so the batch
/// embedding runs inside the request and the outcome is audited.
/// </summary>
/// <param name="index">The knowledge index.</param>
/// <param name="auditor">The audit trail.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RebuildIndexCommandHandler(VectorIndexService index, AiAuditor auditor, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<RebuildIndexCommand, IndexRebuildDto>
{
    /// <inheritdoc/>
    public Task<IndexRebuildDto> Handle(RebuildIndexCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IndexRebuildDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stats = await index.RebuildAsync(cancellationToken).ConfigureAwait(false);
#pragma warning disable IDE0028 // A JsonObject is not a collection expression target.
        var payload = new JsonObject { ["indexed"] = stats.Indexed, ["reused"] = stats.Reused, ["removed"] = stats.Removed };
#pragma warning restore IDE0028
        _ = await auditor
            .RecordAsync(AiAuditEvents.IndexRebuilt, new AiAuditDetails(currentUser.UserId, PayloadJson: AiJson.Write(payload)), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new IndexRebuildDto(Queued: false, stats.Indexed, stats.Reused, stats.Removed);
    }
}
