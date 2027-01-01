// <copyright file="DeclareConsumptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="DeclareConsumptionCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="planner">The planner.</param>
/// <param name="poster">The poster.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="currentUser">The currentUser.</param>
public sealed class DeclareConsumptionCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    ConsumptionPlanner planner,
    ConsumptionPoster poster,
    ITenantCalendar calendar,
    ICurrentUserService currentUser)
    : IRequestHandler<DeclareConsumptionCommand, ConsignmentConsumptionResultDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentConsumptionResultDto> Handle(DeclareConsumptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentConsumptionResultDto> HandleCoreAsync(DeclareConsumptionCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        var plan = await planner.PlanAsync(agreement, request.Mode!, request.Lines, cancellationToken).ConfigureAwait(false);
        var type = string.Equals(request.Mode, ConsignmentVocabulary.ShelfDifferenceMode, StringComparison.Ordinal)
            ? ConsignmentVocabulary.ShelfDifferenceInventory
            : ConsignmentVocabulary.PeriodicDeclaration;
        var date = request.PeriodDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var declaration = await poster.PostAsync(agreement, plan.Allocations, type, date, request.Notes, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        var alerts = await planner.AlertsAsync(agreement, [], plan.Lines.Select(l => l.ProductId), cancellationToken).ConfigureAwait(false);
        return new ConsignmentConsumptionResultDto
        {
            DeclarationId = declaration.Id,
            DeclarationType = type,
            Lines = plan.Lines,
            TotalNet = declaration.TotalNet,
            TotalGross = declaration.TotalGross,
            GeneratedDocumentType = declaration.GeneratedDocumentType,
            GeneratedDocumentId = declaration.GeneratedDocumentId,
            ReplenishmentAlerts = alerts,
        };
    }
}
