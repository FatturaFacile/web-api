// <copyright file="UpdateCrmOpportunityNotesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="UpdateCrmOpportunityNotesCommand"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="references">The references.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="realtime">The realtime.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCrmOpportunityNotesCommandHandler(
    IRepository<CrmOpportunity> opportunities,
    CrmReferences references,
    CrmOpportunityPresenter presenter,
    IRealtimePublisher realtime,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCrmOpportunityNotesCommand, CrmOpportunityDto>
{
    /// <inheritdoc/>
    public Task<CrmOpportunityDto> Handle(UpdateCrmOpportunityNotesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmOpportunityDto> HandleCoreAsync(UpdateCrmOpportunityNotesCommand request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        var now = clock.UtcNow;
        deal.Notes = request.Append
            ? string.Create(CultureInfo.InvariantCulture, $"{deal.Notes}\n[{now:yyyy-MM-dd HH:mm}] {request.Notes}").TrimStart('\n')
            : request.Notes;
        deal.NotesUpdatedAt = now;
        opportunities.Update(deal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await realtime.PublishSalesPipelineChangedAsync(
            references.TenantId,
            new SalesPipelineChangedEvent(deal.Id, "noted", deal.PipelineId, deal.StageId, references.ActorId),
            cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(deal, cancellationToken).ConfigureAwait(false);
    }
}
