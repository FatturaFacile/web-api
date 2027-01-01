// <copyright file="MergeCrmLeadsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="MergeCrmLeadsCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="merger">The merger.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="audit">The audit.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MergeCrmLeadsCommandHandler(
    IRepository<CrmLead> leads,
    CrmLeadMerger merger,
    CrmLeadScorer scorer,
    CrmLeadAudit audit,
    CrmLeadPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MergeCrmLeadsCommand, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(MergeCrmLeadsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(MergeCrmLeadsCommand request, CancellationToken cancellationToken)
    {
        var keep = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        var drop = await leads.GetByIdAsync(request.DuplicateId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CrmReferences.Unknown("duplicate_id");
        var none = new HashSet<string>(StringComparer.Ordinal);
        await merger.MergeAsync(keep, drop, none, none, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        _ = await scorer.ApplyAsync(keep, cancellationToken).ConfigureAwait(false);
        leads.Update(keep);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["merged_lead_id"] = drop.Id.ToString() };
        await audit.RecordAsync("LEAD_MERGED", nameof(CrmLead), keep.Id, details, cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([keep], cancellationToken).ConfigureAwait(false))[0];
    }
}
