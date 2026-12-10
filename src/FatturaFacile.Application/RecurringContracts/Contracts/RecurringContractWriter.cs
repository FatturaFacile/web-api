// <copyright file="RecurringContractWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Creates and changes a recurring contract together with its lines and its indexation clause (the caller saves, in one
/// transaction).
/// </summary>
/// <param name="contracts">The contract repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="clauses">The clause repository.</param>
public sealed class RecurringContractWriter(
    IRepository<RecurringContract> contracts,
    IRepository<RecurringContractLine> lines,
    IRepository<ContractIndexationClause> clauses)
{
    private const string NumberPrefix = "CTR-";
    private const int GeneratedNumberLength = 8;

    /// <summary>Builds and tracks a new contract.</summary>
    /// <param name="command">The validated command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked contract.</returns>
    public Task<RecurringContract> CreateAsync(CreateRecurringContractCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CreateCoreAsync(command, cancellationToken);
    }

    /// <summary>Applies the sent fields to a contract; sent lines replace the stored ones.</summary>
    /// <param name="contract">The tracked contract.</param>
    /// <param name="command">The validated command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are tracked.</returns>
    public Task ApplyAsync(RecurringContract contract, UpdateRecurringContractCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(command);
        return ApplyCoreAsync(contract, command, cancellationToken);
    }

    private static void ApplyFields(RecurringContract contract, UpdateRecurringContractCommand command)
    {
        if (command.CustomerId.Value is { } customer)
        {
            contract.AssignCustomer(customer);
        }

        contract.Describe(
            command.ContractNumber.Value ?? contract.ContractNumber,
            command.Title.Value ?? contract.Title,
            command.ContractType.Value ?? contract.ContractType,
            command.Notes.HasValue ? command.Notes.Value : contract.Notes);
        if (command.Status.Value is { } status)
        {
            contract.SetStatus(status);
        }

        contract.SetTerm(
            command.StartDate.Value ?? contract.StartDate,
            command.EndDate.HasValue ? command.EndDate.Value : contract.EndDate);
        contract.SetBilling(
            command.BillingFrequency.Value ?? contract.BillingFrequency,
            command.CustomIntervalDays.HasValue ? command.CustomIntervalDays.Value : contract.CustomIntervalDays,
            command.BillingTiming.Value ?? contract.BillingTiming,
            command.NextBillingDate.Value ?? contract.NextBillingDate);
        contract.SetRenewal(
            command.AutoRenew.Value ?? contract.AutoRenew,
            command.RenewalPeriodMonths.HasValue ? command.RenewalPeriodMonths.Value : contract.RenewalPeriodMonths,
            command.NoticePeriodDays.Value ?? contract.NoticePeriodDays);
        if (command.Currency.Value is { } currency)
        {
            contract.SetCurrency(currency);
        }

        contract.SetPayment(
            command.PaymentTermId.HasValue ? command.PaymentTermId.Value : contract.PaymentTermId,
            command.PaymentMethod.HasValue ? command.PaymentMethod.Value : contract.PaymentMethod,
            command.InvoiceAutoIssue.Value ?? contract.InvoiceAutoIssue);
    }

    private static string GenerateNumber() =>
        NumberPrefix + Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture)[..GeneratedNumberLength].ToUpperInvariant();

    private static ContractIndexationClause NewClause(Guid contractId, IndexationClauseInput input)
    {
        var clause = new ContractIndexationClause(
            contractId,
            input.IndexType.Value!,
            input.BaseIndexValue.Value!.Value,
            input.BaseIndexPeriod.Value!,
            input.NextAdjustmentDate.Value!.Value);
        clause.SetAdjustment(
            input.AdjustmentFrequencyMonths.Value ?? ContractIndexationClause.DefaultFrequencyMonths,
            input.PassThroughPercent.Value ?? ContractIndexationClause.DefaultPassThroughPercent,
            input.FloorPercent.Value,
            input.CapPercent.Value);
        return clause;
    }

    private async Task AddLinesAsync(Guid contractId, IReadOnlyList<RecurringContractLineInput> inputs, CancellationToken cancellationToken)
    {
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var line = new RecurringContractLine(contractId, input.Description.Value!, input.Quantity.Value!.Value, input.UnitPrice.Value!.Value);
            line.Configure(
                input.ProductId.Value,
                input.SortOrder.Value ?? index,
                input.DiscountPercent.Value ?? 0m,
                input.VatRateId.Value,
                input.TaxRate.Value ?? 0m,
                input.ProrationMode.Value ?? ProrationModes.None);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<RecurringContract> CreateCoreAsync(CreateRecurringContractCommand command, CancellationToken cancellationToken)
    {
        var start = command.StartDate.Value!.Value;
        var contract = new RecurringContract(
            command.CustomerId.Value!.Value,
            command.ContractNumber.Value ?? GenerateNumber(),
            command.Title.Value!,
            command.ContractType.Value!,
            start,
            command.Currency.Value!);
        contract.SetStatus(command.Status.Value ?? RecurringContractStatuses.Draft);
        contract.Describe(contract.ContractNumber, contract.Title, contract.ContractType, command.Notes.Value);
        contract.SetTerm(start, command.EndDate.Value);
        contract.SetBilling(
            command.BillingFrequency.Value!,
            command.CustomIntervalDays.Value,
            command.BillingTiming.Value!,
            command.NextBillingDate.Value ?? start);
        contract.SetRenewal(
            command.AutoRenew.Value ?? false,
            command.RenewalPeriodMonths.Value,
            command.NoticePeriodDays.Value ?? RecurringContract.DefaultNoticePeriodDays);
        contract.SetPayment(command.PaymentTermId.Value, command.PaymentMethod.Value, command.InvoiceAutoIssue.Value ?? false);
        await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        await AddLinesAsync(contract.Id, command.Lines.Value!, cancellationToken).ConfigureAwait(false);
        if (command.IndexationClause.Value is { } clause)
        {
            await clauses.AddAsync(NewClause(contract.Id, clause), cancellationToken).ConfigureAwait(false);
        }

        return contract;
    }

    private async Task ApplyCoreAsync(RecurringContract contract, UpdateRecurringContractCommand command, CancellationToken cancellationToken)
    {
        ApplyFields(contract, command);
        contracts.Update(contract);
        if (command.Lines.Value is { } newLines)
        {
            foreach (var line in await lines.ListAsync(l => l.RecurringContractId == contract.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(line);
            }

            await AddLinesAsync(contract.Id, newLines, cancellationToken).ConfigureAwait(false);
        }

        if (command.IndexationClause.Value is { } input)
        {
            var current = (await clauses.ListAsync(c => c.RecurringContractId == contract.Id && c.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (current is null)
            {
                await clauses.AddAsync(NewClause(contract.Id, input), cancellationToken).ConfigureAwait(false);
            }
            else
            {
                current.Revise(
                    input.IndexType.Value ?? current.IndexType,
                    input.BaseIndexValue.Value ?? current.BaseIndexValue,
                    input.BaseIndexPeriod.Value ?? current.BaseIndexPeriod,
                    input.NextAdjustmentDate.Value ?? current.NextAdjustmentDate);
                current.SetAdjustment(
                    input.AdjustmentFrequencyMonths.Value ?? current.AdjustmentFrequencyMonths,
                    input.PassThroughPercent.Value ?? current.PassThroughPercent,
                    input.FloorPercent.HasValue ? input.FloorPercent.Value : current.FloorPercent,
                    input.CapPercent.HasValue ? input.CapPercent.Value : current.CapPercent);
                clauses.Update(current);
            }
        }
    }
}
