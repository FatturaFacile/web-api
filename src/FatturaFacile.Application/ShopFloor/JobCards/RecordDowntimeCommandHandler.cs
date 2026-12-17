// <copyright file="RecordDowntimeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Adds downtime with its reason; it is the availability input of OEE.</summary>
/// <param name="cards">The cards.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class RecordDowntimeCommandHandler(
    IRepository<ManufacturingJobCard> cards,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordDowntimeCommand, JobCardDto>
{
    /// <inheritdoc/>
    public Task<JobCardDto> Handle(RecordDowntimeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobCardDto> HandleCoreAsync(RecordDowntimeCommand request, CancellationToken cancellationToken)
    {
        var card = await cards.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopFloorErrors.JobCardNotFound();
        if (!string.Equals(card.Status, ManufacturingJobCard.Active, StringComparison.Ordinal))
        {
            throw ShopFloorErrors.JobCardStatus(card.ExecutionNumber, card.Status);
        }

        var minutes = ProductionAmounts.Money(request.DowntimeMinutes.Value!.Value);
        var line = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{minutes:0.00} min: {request.Reason.Value!.Trim()}");
        card.DowntimeMinutes += minutes;
        card.DowntimeReason = string.IsNullOrEmpty(card.DowntimeReason) ? line : card.DowntimeReason + "\n" + line;
        cards.Update(card);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<JobCardDto>(card);
    }
}
