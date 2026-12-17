// <copyright file="StartInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.Plans;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Starts an inspection numbered INSP-yyyy-0001 with one pending result per characteristic.</summary>
/// <param name="book">The inspection book.</param>
/// <param name="planBook">The plan book.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="results">The results.</param>
/// <param name="records">The non-conformity book, used for the company date and the ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartInspectionCommandHandler(
    InspectionBook book,
    InspectionPlanBook planBook,
    IRepository<QmcInspection> inspections,
    IRepository<QmcInspectionResult> results,
    NonconformityBook records,
    IUnitOfWork unitOfWork) : IRequestHandler<StartInspectionCommand, InspectionDto>
{
    /// <inheritdoc/>
    public Task<InspectionDto> Handle(StartInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InspectionDto> HandleCoreAsync(StartInspectionCommand request, CancellationToken cancellationToken)
    {
        var plan = await planBook.RequireAsync(request.PlanId.Value!.Value, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(plan.Status, QmcVocabulary.Active, StringComparison.Ordinal))
        {
            throw QmcErrors.PlanNotActive("plan_id", plan.Status);
        }

        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "INSP-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await inspections.ListAsync(x => x.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var inspection = new QmcInspection
        {
            Number = ReturnsNumbering.Following(stem, used.Select(x => x.Number)),
            PlanId = plan.Id,
            PlanRevision = plan.Revision,
            Type = plan.Scope,
            LotNumber = request.LotNumber.Value,
            SerialNumber = request.SerialNumber.Value,
            ReferenceType = request.ReferenceType.Value,
            ReferenceId = request.ReferenceId.Value,
            ReferenceLabel = request.ReferenceLabel.Value,
            InspectorId = request.InspectorId.Value ?? records.UserId,
            QuantityInspected = request.QuantityInspected.Value,
            AutoNcr = request.AutoNcr.Value ?? true,
        };
        await inspections.AddAsync(inspection, cancellationToken).ConfigureAwait(false);
        foreach (var item in await planBook.ItemsAsync(plan.Id, cancellationToken).ConfigureAwait(false))
        {
            await results.AddAsync(
                new QmcInspectionResult
                {
                    InspectionId = inspection.Id,
                    PlanItemId = item.Id,
                    CharacteristicCode = item.CharacteristicCode,
                    Name = item.Name,
                    InspectionType = item.InspectionType,
                    Unit = item.Unit,
                    Nominal = item.Nominal,
                    Lsl = item.Lsl,
                    Usl = item.Usl,
                    WarningMarginPct = item.WarningMarginPct,
                    Severity = item.Severity,
                    IsMandatory = item.IsMandatory,
                    MaxDefects = item.MaxDefects,
                    SortOrder = item.SortOrder,
                },
                cancellationToken).ConfigureAwait(false);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["plan"] = plan.Code, ["revision"] = plan.Revision };
        await records.Journal.AuditAsync("QMC_INSPECTION_STARTED", nameof(QmcInspection), inspection.Id, details, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(inspection, cancellationToken).ConfigureAwait(false);
    }
}
