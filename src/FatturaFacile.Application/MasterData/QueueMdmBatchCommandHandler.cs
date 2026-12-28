// <copyright file="QueueMdmBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="QueueMdmBatchCommand"/>.</summary>
/// <param name="queue">The queue.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="companies">The company scope.</param>
public sealed class QueueMdmBatchCommandHandler(MdmBatchQueue queue, ITenantProvider tenant, ICompanyBranchProvider companies)
    : IRequestHandler<QueueMdmBatchCommand, BatchResultDto>
{
    /// <inheritdoc/>
    public Task<BatchResultDto> Handle(QueueMdmBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = new BatchResultDto(request.Enrich ?? true, request.ScanDuplicates ?? true);
        queue.Enqueue(new MdmBatchJob(tenant.TenantId ?? Guid.Empty, companies.ActiveCompanyId, result.Enrich, result.ScanDuplicates));
        return Task.FromResult(result);
    }
}
