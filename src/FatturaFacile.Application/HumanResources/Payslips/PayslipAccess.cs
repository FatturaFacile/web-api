// <copyright file="PayslipAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Guards the payslip batches and builds their views.</summary>
/// <param name="batches">The batches.</param>
/// <param name="viewers">The viewer resolution.</param>
/// <param name="protector">The field protector.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayslipAccess(IRepository<PayslipSplitBatch> batches, DossierViewerResolver viewers, ISecretProtector protector, IMapper mapper)
{
    /// <summary>Stops a user who may not see pay data.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ForbiddenAccessException">The user has no sensitive access.</exception>
    public async Task RequireSensitiveAsync(CancellationToken cancellationToken)
    {
        if (!(await viewers.ResolveAsync(cancellationToken).ConfigureAwait(false)).Sensitive)
        {
            throw new ForbiddenAccessException();
        }
    }

    /// <summary>Loads a batch.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch.</returns>
    /// <exception cref="EntityNotFoundException">The batch does not exist.</exception>
    public async Task<PayslipSplitBatch> BatchAsync(Guid id, CancellationToken cancellationToken) =>
        await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.PayslipBatchNotFound();

    /// <summary>Reads the pages still to assign.</summary>
    /// <param name="batch">The batch.</param>
    /// <returns>The pages.</returns>
    public IReadOnlyList<UnmatchedPageDto> Unmatched(PayslipSplitBatch batch)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return batch.UnmatchedReport is null ? [] : JsonSerializer.Deserialize<List<UnmatchedPageDto>>(protector.Unprotect(batch.UnmatchedReport)) ?? [];
    }

    /// <summary>Records the pages still to assign and the resulting status.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="pages">The pages.</param>
    public void SetUnmatched(PayslipSplitBatch batch, IReadOnlyList<UnmatchedPageDto> pages)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(pages);
        batch.UnmatchedPages = pages.Count;
        batch.UnmatchedReport = pages.Count == 0 ? null : protector.Protect(JsonSerializer.Serialize(pages));
        batch.Status = pages.Count == 0 ? PayslipBatchStatuses.Completed : PayslipBatchStatuses.PartialReviewRequired;
    }

    /// <summary>Builds the view of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="documents">The documents of the batch, when they are shown.</param>
    /// <returns>The view.</returns>
    public PayslipBatchDto View(PayslipSplitBatch batch, IEnumerable<DocumentDelivery>? documents = null)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return mapper.Map<PayslipBatchDto>(batch) with
        {
            UnmatchedPagesReport = documents is null ? [] : Unmatched(batch),
            Deliveries = documents is null ? null : [.. documents.OrderBy(x => x.CreatedAt).Select(mapper.Map<DocumentDeliveryDto>)],
        };
    }
}
