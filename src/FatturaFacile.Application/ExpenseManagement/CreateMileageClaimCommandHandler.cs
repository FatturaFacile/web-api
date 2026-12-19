// <copyright file="CreateMileageClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="CreateMileageClaimCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="categories">The expense categories.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="mileage">The mileage rates.</param>
/// <param name="assessor">The line assessor.</param>
/// <param name="totals">The report totals.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateMileageClaimCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseMileageClaim> claims,
    IRepository<ExpenseCategory> categories,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseMileageService mileage,
    ExpenseLineAssessor assessor,
    ExpenseReportTotals totals,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateMileageClaimCommand, ExpenseClaimLineDto>
{
    private const string MileageCategory = "mileage";
    private const int MaxMerchant = 200;

    /// <inheritdoc/>
    public Task<ExpenseClaimLineDto> Handle(CreateMileageClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Merchant(string origin, string destination)
    {
        var text = $"{origin.Trim()} - {destination.Trim()}";
        return text.Length > MaxMerchant ? text[..MaxMerchant] : text;
    }

    private async Task<ExpenseClaimLineDto> HandleCoreAsync(CreateMileageClaimCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireEditableAsync(request.ReportId, viewer, cancellationToken).ConfigureAwait(false);
        var journey = request.Claim;
        var quote = await mileage.QuoteAsync(journey, report.Jurisdiction, cancellationToken).ConfigureAwait(false);
        var category = (await categories.ListAsync(c => c.Code == MileageCategory && c.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.TenantId is null ? 1 : 0)
            .FirstOrDefault() ?? throw ExpenseErrors.CategoryNotFound();
        var merchant = Merchant(journey.OriginAddress!, journey.DestinationAddress!);
        var line = new ExpenseLine
        {
            ExpenseReportId = report.Id,
            ExpenseDate = journey.ExpenseDate!.Value,
            CategoryId = category.Id,
            MerchantName = merchant,
            NormalizedMerchant = ExpenseDuplicateDetector.NormalizeMerchant(merchant),
            Description = string.IsNullOrWhiteSpace(journey.Description) ? null : journey.Description.Trim(),
            OriginalAmount = quote.CalculatedAmount,
            OriginalCurrency = report.Currency,
            ExchangeRate = 1m,
            AmountInBaseCurrency = quote.CalculatedAmount,
            PaymentMethod = ExpensePaymentMethods.EmployeeOutOfPocket,
            IsTraceablePayment = true,
            IsReimbursable = true,
            ProjectId = journey.ProjectId,
            BillableToCustomer = journey.BillableToCustomer ?? false,
        };
        await assessor.AssessAsync(report, line, category, cancellationToken).ConfigureAwait(false);
        await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        await claims.AddAsync(
            new ExpenseMileageClaim
            {
                ExpenseReportId = report.Id,
                ExpenseLineId = line.Id,
                OriginAddress = journey.OriginAddress!.Trim(),
                DestinationAddress = journey.DestinationAddress!.Trim(),
                WaypointAddressesJson = journey.WaypointAddresses is { Count: > 0 } stops ? JsonSerializer.Serialize(stops) : null,
                DistanceKm = quote.TotalKm,
                IsRoundTrip = journey.IsRoundTrip ?? false,
                VehicleId = journey.VehicleId,
                VehicleClassCode = journey.VehicleClassCode!.Trim(),
                VehicleMakeModel = string.IsNullOrWhiteSpace(journey.VehicleMakeModel) ? null : journey.VehicleMakeModel.Trim(),
                RatePerKm = quote.RatePerKm,
                CalculatedAmount = quote.CalculatedAmount,
                CalculationSource = quote.CalculationSource,
                RateEffectiveDate = quote.RateEffectiveDate,
                RatePeriod = quote.RatePeriod,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
        reports.Update(report);
        await audit.WriteAsync(
            report,
            new ExpenseAuditEntry(
                "mileage_added",
                viewer.UserId,
                Payload: new Dictionary<string, object?>(StringComparer.Ordinal) { ["distance_km"] = ExpenseMoney.Text(quote.TotalKm), ["amount"] = ExpenseMoney.Text(quote.CalculatedAmount) },
                LineId: line.Id),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.LineAsync(line, cancellationToken).ConfigureAwait(false);
    }
}
