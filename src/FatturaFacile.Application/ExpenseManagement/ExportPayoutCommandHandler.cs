// <copyright file="ExportPayoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ExportPayoutCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="payouts">The payouts.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="store">The file store.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportPayoutCommandHandler(
    IRepository<ExpenseReport> reports,
    IRepository<ExpensePayout> payouts,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    IExpenseReceiptStore store,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    AutoMapper.IMapper mapper,
    TimeProvider clock)
    : IRequestHandler<ExportPayoutCommand, ExpenseClaimPayoutDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimPayoutDto> Handle(ExportPayoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimPayoutDto> HandleCoreAsync(ExportPayoutCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        if (!viewer.IsFinance)
        {
            throw ExpenseErrors.Forbidden();
        }

        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        if (string.Equals(report.Status, ExpenseReportStatuses.Approved, StringComparison.Ordinal))
        {
            await ExpenseSettlement.PostAsync(report, viewer.UserId, now, audit, cancellationToken).ConfigureAwait(false);
            reports.Update(report);
        }
        else if (!string.Equals(report.Status, ExpenseReportStatuses.Posted, StringComparison.Ordinal))
        {
            throw ExpenseErrors.ReportInvalidTransition(report.Status, ExpenseReportStatuses.Posted);
        }

        var amount = ExpenseMoney.Round(report.ApprovedAmount);
        if (amount <= 0m)
        {
            throw ExpenseErrors.NothingToPay();
        }

        var channel = request.Channel!;
        var taxable = Math.Min(ExpenseMoney.Round(report.TaxableAmount), amount);
        var payout = new ExpensePayout
        {
            ExpenseReportId = report.Id,
            Channel = channel,
            Status = ExpensePayoutStatuses.Exported,
            MessageId = string.Equals(channel, ExpensePayoutChannels.Pain001, StringComparison.Ordinal) ? "EXP-" + Guid.CreateVersion7().ToString("N") : null,
            TotalAmount = amount,
            TaxableAmount = taxable,
            ExemptAmount = amount - taxable,
            Currency = report.Currency,
            ExecutionDate = request.ExecutionDate ?? DateOnly.FromDateTime(now),
            FileName = $"{report.ReportNumber}-{channel}.json",
            Disk = "local",
            PayloadJson = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["report_number"] = report.ReportNumber,
                ["user_id"] = report.UserId.ToString("D", CultureInfo.InvariantCulture),
                ["total_amount"] = ExpenseMoney.Text(amount),
                ["taxable_amount"] = ExpenseMoney.Text(taxable),
                ["currency"] = report.Currency,
            }),
        };
        payout.Path = $"{tenants.TenantId ?? Guid.Empty:N}/expense-management/payouts/{payout.Id:N}.json";
        await store.SaveAsync(payout.Path, Encoding.UTF8.GetBytes(payout.PayloadJson), cancellationToken).ConfigureAwait(false);
        await payouts.AddAsync(payout, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["channel"] = channel,
            ["amount"] = ExpenseMoney.Text(amount),
        };
        await audit.WriteAsync(report, new ExpenseAuditEntry("payout_exported", viewer.UserId, Payload: payload), cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await store.DeleteAsync(payout.Path).ConfigureAwait(false);
            throw;
        }

        return mapper.Map<ExpenseClaimPayoutDto>(payout);
    }
}
