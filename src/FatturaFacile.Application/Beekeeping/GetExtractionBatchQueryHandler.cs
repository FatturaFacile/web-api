// <copyright file="GetExtractionBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetExtractionBatchQuery"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="reader">The batch views.</param>
public sealed class GetExtractionBatchQueryHandler(IRepository<ExtractionBatch> batches, ExtractionBatchReader reader)
    : IRequestHandler<GetExtractionBatchQuery, ExtractionBatchDto>
{
    /// <inheritdoc/>
    public Task<ExtractionBatchDto> Handle(GetExtractionBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExtractionBatchDto> HandleCoreAsync(GetExtractionBatchQuery request, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.BatchNotFound();
        return await reader.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
