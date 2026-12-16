// <copyright file="CreateCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// Handles <see cref="CreateCaseCommand"/> (Laravel "CollectionCaseService::open"): the case collects the overdue invoices of
/// the customer, none of which may already be in an open case, and starts at the first step of the dunning strategy.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="caseInvoices">The invoices of the cases.</param>
/// <param name="strategies">The dunning strategies.</param>
/// <param name="steps">The steps of the strategies.</param>
/// <param name="source">The customer reader.</param>
/// <param name="receivables">The open invoices.</param>
/// <param name="collectors">The members of the company.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one handler, injected.")]
public sealed class CreateCaseCommandHandler(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditCaseInvoice> caseInvoices,
    IRepository<CreditDunningStrategy> strategies,
    IRepository<CreditDunningStep> steps,
    CustomerScoringSource source,
    CollectionReceivables receivables,
    CollectorDirectory collectors,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    CollectionCasePresenter presenter) : IRequestHandler<CreateCaseCommand, CollectionCaseDto>
{
    /// <inheritdoc/>
    public Task<CollectionCaseDto> Handle(CreateCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionCaseDto> HandleCoreAsync(CreateCaseCommand command, CancellationToken cancellationToken)
    {
        var customerId = command.CustomerId.Value!.Value;
        await source.EnsureCustomerAsync(customerId, cancellationToken).ConfigureAwait(false);
        var given = command.StrategyId.Value is { } strategyId
            ? await strategies.GetByIdAsync(strategyId, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.StrategyUnknown()
            : null;
        await collectors.EnsureMemberAsync(command.CollectorId.Value, "collector_id", cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var overdue = await OverdueInvoicesAsync(customerId, command.InvoiceIds.Value, today, cancellationToken).ConfigureAwait(false);
        var strategy = await ResolveStrategyAsync(given, cancellationToken).ConfigureAwait(false);
        await EnsureNotInOpenCaseAsync(overdue, cancellationToken).ConfigureAwait(false);
        var first = strategy is null ? null : await FirstStepAsync(strategy.Id, cancellationToken).ConfigureAwait(false);
        var oldestDue = overdue.Min(i => i.DueOn);
        var created = new CreditCollectionCase
        {
            CustomerId = customerId,
            CaseNumber = await NextNumberAsync(today, cancellationToken).ConfigureAwait(false),
            Status = CreditCaseStatuses.Open,
            Priority = command.Priority.Value ?? CreditCasePriorities.Normal,
            CollectorId = command.CollectorId.Value,
            StrategyId = strategy?.Id,
            OutstandingAmount = ReceivablesMath.Round(overdue.Sum(i => i.Outstanding)),
            Currency = overdue[0].Currency,
            OpenedOn = today,
            NextActionOn = first is null ? null : oldestDue.AddDays(first.DaysAfterDue),
            Notes = command.Notes.Value,
        };
        await cases.AddAsync(created, cancellationToken).ConfigureAwait(false);
        foreach (var invoice in overdue)
        {
            await caseInvoices.AddAsync(new CreditCaseInvoice { CaseId = created.Id, InvoiceId = invoice.InvoiceId, InvoiceNumber = invoice.Number, DueOn = invoice.DueOn, OutstandingAmount = invoice.Outstanding }, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(created, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<OpenInvoice>> OverdueInvoicesAsync(Guid customerId, IReadOnlyList<string>? requested, DateOnly today, CancellationToken cancellationToken)
    {
        var overdue = (await receivables.OpenInvoicesAsync(customerId, cancellationToken).ConfigureAwait(false))
            .Where(i => CreditAgingBuckets.DaysOverdue(i.DueOn, today) > 0)
            .ToList();
        if (requested is { Count: > 0 })
        {
            var wanted = requested.Select(Guid.Parse).ToHashSet();
            if (wanted.Except(overdue.Select(i => i.InvoiceId)).Any())
            {
                throw CreditManagementErrors.CaseInvoiceNotOverdue();
            }

            overdue = [.. overdue.Where(i => wanted.Contains(i.InvoiceId))];
        }

        return overdue.Count == 0 ? throw CreditManagementErrors.CaseNoOverdue() : overdue;
    }

    private async Task<CreditDunningStrategy?> ResolveStrategyAsync(CreditDunningStrategy? given, CancellationToken cancellationToken)
    {
        var chosen = given ?? (await strategies.ListAsync(s => s.IsActive && s.IsDefault, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return given is { IsActive: false } ? throw CreditManagementErrors.CaseNoStrategy() : chosen;
    }

    private async Task EnsureNotInOpenCaseAsync(List<OpenInvoice> overdue, CancellationToken cancellationToken)
    {
        var invoiceIds = overdue.ConvertAll(i => i.InvoiceId);
        var caseIds = (await caseInvoices.ListAsync(i => invoiceIds.Contains(i.InvoiceId), cancellationToken).ConfigureAwait(false)).Select(i => i.CaseId).Distinct().ToList();
        if (caseIds.Count > 0 && await cases.AnyAsync(c => caseIds.Contains(c.Id) && c.Status != CreditCaseStatuses.Resolved && c.Status != CreditCaseStatuses.WrittenOff, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.CaseInvoiceInCase();
        }
    }

    private async Task<CreditDunningStep?> FirstStepAsync(Guid strategyId, CancellationToken cancellationToken) =>
        (await steps.ListAsync(s => s.StrategyId == strategyId, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.StepOrder).FirstOrDefault();

    private async Task<string> NextNumberAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var prefix = "CC-" + today.Year.ToString("0000", CultureInfo.InvariantCulture) + "-";
        var last = (await cases.ListAsync(c => c.CaseNumber.StartsWith(prefix), cancellationToken).ConfigureAwait(false))
            .Select(c => c.CaseNumber)
            .OrderDescending(StringComparer.Ordinal)
            .FirstOrDefault();
        var next = last is not null && int.TryParse(last[prefix.Length..], NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return prefix + next.ToString("0000", CultureInfo.InvariantCulture);
    }
}
