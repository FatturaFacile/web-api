// <copyright file="RecurringContractPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Builds the contract views: the lines, the active clause, the customer summary and, for the detail view, the indexation
/// history are read for all the contracts at once.
/// </summary>
/// <param name="lines">The lines.</param>
/// <param name="clauses">The clauses.</param>
/// <param name="logs">The indexation logs.</param>
/// <param name="contacts">The contacts.</param>
public sealed class RecurringContractPresenter(
    IRepository<RecurringContractLine> lines,
    IRepository<ContractIndexationClause> clauses,
    IRepository<ContractIndexationLog> logs,
    IRepository<Contact> contacts)
{
    /// <summary>Builds the view of an applied indexation.</summary>
    /// <param name="log">The log row.</param>
    /// <returns>The view.</returns>
    public static IndexationLogDto PresentLog(ContractIndexationLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        return ToDto(log);
    }

    /// <summary>Builds the view of a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="includeLogs">Whether the indexation history is part of the view.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<RecurringContractDto> PresentAsync(RecurringContract contract, bool includeLogs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return PresentOneAsync(contract, includeLogs, cancellationToken);
    }

    /// <summary>Builds the views of several contracts.</summary>
    /// <param name="contractList">The contracts.</param>
    /// <param name="includeLogs">Whether the indexation history is part of the views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the contracts.</returns>
    public Task<IReadOnlyList<RecurringContractDto>> PresentManyAsync(IReadOnlyList<RecurringContract> contractList, bool includeLogs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contractList);
        return PresentManyCoreAsync(contractList, includeLogs, cancellationToken);
    }

    private static RecurringContractDto Build(
        RecurringContract contract,
        IReadOnlyList<RecurringContractLine> lineList,
        ContractIndexationClause? clause,
        Contact? customer,
        ILookup<Guid, ContractIndexationLog>? logRows) =>
        new(
            contract.Id,
            contract.TenantId,
            contract.CustomerId,
            customer is null ? null : new ContractCustomerDto(customer.Id, customer.CompanyName, customer.Email, customer.VatNumber, customer.Country),
            contract.ContractNumber,
            contract.Title,
            contract.ContractType,
            contract.Status,
            contract.StartDate,
            contract.EndDate,
            contract.BillingFrequency,
            contract.CustomIntervalDays,
            contract.BillingTiming,
            contract.NextBillingDate,
            contract.LastBilledDate,
            contract.AutoRenew,
            contract.RenewalPeriodMonths,
            contract.NoticePeriodDays,
            contract.Currency,
            contract.PaymentTermId,
            contract.PaymentMethod,
            contract.InvoiceAutoIssue,
            contract.Notes,
            contract.CancellationReason,
            contract.CancelledAt,
            ContractAmounts.Format4(ContractAmounts.Subtotal(lineList)),
            ContractAmounts.Format4(ContractAmounts.Total(lineList)),
            [.. lineList.Select(ToDto)],
            clause is null ? null : ToDto(clause),
            contract.CreatedAt,
            contract.UpdatedAt)
        {
            IndexationLogs = logRows is null ? null : [.. logRows[contract.Id].OrderByDescending(l => l.AppliedAt).Select(ToDto)],
        };

    private static RecurringContractLineDto ToDto(RecurringContractLine line) =>
        new(
            line.Id,
            line.RecurringContractId,
            line.ProductId,
            line.SortOrder,
            line.Description,
            ContractAmounts.Format4(line.Quantity),
            ContractAmounts.Format4(line.UnitPrice),
            ContractAmounts.Format2(line.DiscountPercent),
            line.VatRateId,
            ContractAmounts.Format2(line.TaxRate),
            line.ProrationMode,
            ContractAmounts.Format4(ContractAmounts.LineSubtotal(line)),
            ContractAmounts.Format4(ContractAmounts.LineTax(line)),
            ContractAmounts.Format4(ContractAmounts.LineTotal(line)));

    private static IndexationClauseDto ToDto(ContractIndexationClause clause) =>
        new(
            clause.Id,
            clause.RecurringContractId,
            clause.IndexType,
            ContractAmounts.Format4(clause.BaseIndexValue),
            clause.BaseIndexPeriod,
            clause.AdjustmentFrequencyMonths,
            ContractAmounts.Format2(clause.PassThroughPercent),
            clause.FloorPercent is { } floor ? ContractAmounts.Format2(floor) : null,
            clause.CapPercent is { } cap ? ContractAmounts.Format2(cap) : null,
            clause.NextAdjustmentDate,
            clause.LastAdjustedAt,
            clause.IsActive);

    private static IndexationLogDto ToDto(ContractIndexationLog log) =>
        new(
            log.Id,
            log.RecurringContractId,
            log.ClauseId,
            log.PeriodFrom,
            log.PeriodTo,
            ContractAmounts.Format4(log.OldIndexValue),
            ContractAmounts.Format4(log.NewIndexValue),
            ContractAmounts.Format4(log.RawDeltaPercent),
            ContractAmounts.Format4(log.AppliedDeltaPercent),
            ContractAmounts.Format4(log.OldRecurringTotal),
            ContractAmounts.Format4(log.NewRecurringTotal),
            log.AppliedAt,
            log.AppliedByUserId);

    private async Task<RecurringContractDto> PresentOneAsync(RecurringContract contract, bool includeLogs, CancellationToken cancellationToken)
    {
        var views = await PresentManyCoreAsync([contract], includeLogs, cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task<IReadOnlyList<RecurringContractDto>> PresentManyCoreAsync(IReadOnlyList<RecurringContract> contractList, bool includeLogs, CancellationToken cancellationToken)
    {
        if (contractList.Count == 0)
        {
            return [];
        }

        var ids = contractList.Select(c => c.Id).ToList();
        var customerIds = contractList.Select(c => c.CustomerId).Distinct().ToList();
        var lineRows = (await lines.ListAsync(l => ids.Contains(l.RecurringContractId), cancellationToken).ConfigureAwait(false))
            .ToLookup(l => l.RecurringContractId);
        var clauseRows = (await clauses.ListAsync(c => ids.Contains(c.RecurringContractId) && c.IsActive, cancellationToken).ConfigureAwait(false))
            .ToLookup(c => c.RecurringContractId);
        var customers = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id);
        ILookup<Guid, ContractIndexationLog>? logRows = null;
        if (includeLogs)
        {
            logRows = (await logs.ListAsync(l => ids.Contains(l.RecurringContractId), cancellationToken).ConfigureAwait(false))
                .ToLookup(l => l.RecurringContractId);
        }

        return
        [
            .. contractList.Select(contract => Build(
                contract,
                [.. lineRows[contract.Id].OrderBy(l => l.SortOrder)],
                clauseRows[contract.Id].FirstOrDefault(),
                customers.GetValueOrDefault(contract.CustomerId),
                logRows)),
        ];
    }
}
