// <copyright file="RunBillingPlansCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Handles <see cref="RunBillingPlansCommand"/> (Laravel "OrderBillingService::invoiceDuePlanItems"): an item refused by a
/// business rule is reported with its plan and does not stop the others. The unit of work cannot isolate an item with
/// savepoints, so a refusal is always raised before the item stages anything.
/// </summary>
/// <param name="plans">The billing plan repository.</param>
/// <param name="items">The billing plan item repository.</param>
/// <param name="invoicer">The billing plan item invoicer.</param>
public sealed class RunBillingPlansCommandHandler(
    IRepository<BillingSchedule> plans,
    IRepository<BillingScheduleItem> items,
    BillingPlanItemInvoicer invoicer)
    : IRequestHandler<RunBillingPlansCommand, BillingPlanRunResultDto>
{
    /// <inheritdoc />
    public Task<BillingPlanRunResultDto> Handle(RunBillingPlansCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.UpToDate.Value!.Value, cancellationToken);
    }

    private async Task<BillingPlanRunResultDto> HandleCoreAsync(DateOnly upTo, CancellationToken cancellationToken)
    {
        var active = (await plans.ListAsync(p => p.Status == BillingPlanStatuses.Active, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToHashSet();
        var due = (await items.ListAsync(i => i.Status == BillingPlanStatuses.ItemPending && i.TargetDate <= upTo, cancellationToken).ConfigureAwait(false))
            .Where(i => active.Contains(i.BillingScheduleId))
            .OrderBy(i => i.TargetDate).ThenBy(i => i.Id)
            .ToList();
        var invoices = new List<InvoiceDto>();
        var errors = new List<BillingPlanRunErrorDto>();
        foreach (var item in due)
        {
            try
            {
                invoices.Add(await invoicer.InvoiceAsync(item.BillingScheduleId, item.Id, BillingOverrides.None, cancellationToken).ConfigureAwait(false));
            }
            catch (RequestValidationException exception)
            {
                errors.Add(new BillingPlanRunErrorDto(item.BillingScheduleId, item.Id, exception.Errors.Values.SelectMany(messages => messages).FirstOrDefault() ?? exception.Message));
            }
            catch (BusinessRuleViolationException exception)
            {
                errors.Add(new BillingPlanRunErrorDto(item.BillingScheduleId, item.Id, exception.Message));
            }
        }

        return new BillingPlanRunResultDto(invoices, errors);
    }
}
