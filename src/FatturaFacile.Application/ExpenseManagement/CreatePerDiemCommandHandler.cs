// <copyright file="CreatePerDiemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="CreatePerDiemCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="perDiems">The per-diem allowances.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="service">The allowance calculator.</param>
/// <param name="totals">The report totals.</param>
/// <param name="audit">The history.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePerDiemCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpensePerDiem> perDiems,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpensePerDiemService service,
    ExpenseReportTotals totals,
    ExpenseAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePerDiemCommand, ExpenseClaimPerDiemDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimPerDiemDto> Handle(CreatePerDiemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimPerDiemDto> HandleCoreAsync(CreatePerDiemCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireEditableAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var preview = await service.PreviewAsync(request.Trip, report.Jurisdiction, cancellationToken).ConfigureAwait(false);
        var allowance = new ExpensePerDiem
        {
            ExpenseReportId = report.Id,
            CountryCode = preview.CountryCode,
            DestinationType = preview.DestinationType,
            AllowanceMethod = preview.AllowanceMethod,
            TripStartAt = preview.TripStartAt,
            TripEndAt = preview.TripEndAt,
            DurationHours = preview.DurationHours,
            DaysCount = preview.DaysCount,
            AllowanceRatePerDay = preview.AllowanceRatePerDay,
            GrossAllowanceAmount = preview.GrossAllowanceAmount,
            DailyTaxFreeLimit = preview.DailyTaxFreeLimit,
            TaxFreeAmount = preview.TaxFreeAmount,
            TaxableExcessAmount = preview.TaxableExcessAmount,
            MealsLodgingReductions = preview.MealsLodgingReductions,
            LodgingReimbursed = preview.LodgingReimbursed,
            MealsReimbursed = preview.MealsReimbursed,
            WarningsJson = preview.Warnings.Count == 0 ? null : JsonSerializer.Serialize(preview.Warnings),
        };
        await perDiems.AddAsync(allowance, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        await audit.WriteAsync(
            report,
            new ExpenseAuditEntry(
                "per_diem_added",
                viewer.UserId,
                Payload: new Dictionary<string, object?>(StringComparer.Ordinal) { ["days"] = ExpenseMoney.Text(preview.DaysCount), ["amount"] = ExpenseMoney.Text(preview.GrossAllowanceAmount) }),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ExpenseClaimPerDiemDto>(allowance);
    }
}
