// <copyright file="ContractCallOffPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Applies the rules of a framework agreement to a call-off request (Laravel "ProcurementService" assertContractUsable and
/// contractLineFor): the agreement has to be active on the order date, every line has to belong to the agreement with an
/// agreed price valid on the order date, a line cannot exceed the remaining committed quantity (counting the lines of the same
/// request that came before it) and the order cannot exceed the ceiling.
/// </summary>
public static class ContractCallOffPlanner
{
    /// <summary>
    /// The field the rules of the agreement are reported on.
    /// </summary>
    public const string ContractField = "supplier_contract_id";

    private const string ExceedsRemaining = " exceeds the remaining quantity of the agreement (";

    /// <summary>
    /// Builds the draft order of a call-off.
    /// </summary>
    /// <param name="contract">The agreement.</param>
    /// <param name="contractLines">The lines of the agreement by identifier.</param>
    /// <param name="input">The request, already validated.</param>
    /// <param name="today">Today, the default order date.</param>
    /// <returns>The draft order.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">A rule of the agreement is broken (422).</exception>
    public static CallOffOrderDraft Plan(SupplierContract contract, IReadOnlyDictionary<Guid, SupplierContractLine> contractLines, ContractCallOffInput input, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(contractLines);
        ArgumentNullException.ThrowIfNull(input);
        var orderDate = input.OrderDate.Value ?? today;
        EnsureUsable(contract, orderDate);
        var delivery = input.ExpectedDeliveryDate.Value!.Value;
        var requested = new Dictionary<Guid, decimal>();
        var drafts = new List<CallOffLineDraft>();
        var lines = input.Lines.Value!;
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var contractLine = LineFor(contractLines, line.SupplierContractLineId!.Value, index);
            var quantity = line.QuantityOrdered!.Value;
            var already = requested.GetValueOrDefault(contractLine.Id);
            EnsureCovers(contractLine, quantity, already, orderDate, index);
            requested[contractLine.Id] = already + quantity;
            drafts.Add(new CallOffLineDraft(
                contractLine.Id,
                contractLine.SupplierCatalogId,
                contractLine.Description,
                contractLine.Uom,
                quantity,
                contractLine.UnitPrice,
                contractLine.TaxRate,
                line.ExpectedDeliveryDate ?? delivery,
                ProcurementDecimal.Round(quantity * contractLine.UnitPrice)));
        }

        var net = ProcurementDecimal.Round(drafts.Sum(d => d.NetAmount));
        EnsureWithinCeiling(contract, net);
        return new CallOffOrderDraft(
            contract.Id,
            contract.SupplierId,
            contract.Currency,
            orderDate,
            delivery,
            input.CostCenterId.Value,
            input.ProjectId.Value,
            ProcurementInputs.Text(input.Notes.Value) ?? ("Call-off of agreement " + contract.ContractNumber),
            net,
            drafts);
    }

    private static void EnsureWithinCeiling(SupplierContract contract, decimal net)
    {
        if (contract.TotalCommittedAmount > 0m && contract.ConsumedAmount + net > contract.TotalCommittedAmount)
        {
            throw ProcurementErrors.RuleViolation(ContractField, "The order exceeds the remaining amount of the framework agreement.");
        }
    }

    private static void EnsureUsable(SupplierContract contract, DateOnly orderDate)
    {
        if (!string.Equals(contract.Status, SupplierContractStatuses.Active, StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation(ContractField, $"The agreement is {contract.Status}: no call-off can be ordered.");
        }

        if (!contract.CoversDay(orderDate))
        {
            throw ProcurementErrors.RuleViolation(ContractField, "The order date is outside the validity of the agreement.");
        }
    }

    private static SupplierContractLine LineFor(IReadOnlyDictionary<Guid, SupplierContractLine> contractLines, Guid id, int index) =>
        contractLines.TryGetValue(id, out var line)
            ? line
            : throw ProcurementErrors.RuleViolation(LineField(index), "The agreement line does not belong to the agreement of the order.");

    private static void EnsureCovers(SupplierContractLine line, decimal quantity, decimal alreadyRequested, DateOnly orderDate, int index)
    {
        var position = (index + 1).ToString(CultureInfo.InvariantCulture);
        if (!line.IsPriceValidOn(orderDate))
        {
            throw ProcurementErrors.RuleViolation(LineField(index), $"The agreed price of line {position} is not valid on the order date.");
        }

        if (line.RemainingQuantity is { } remaining && quantity > remaining - alreadyRequested)
        {
            var left = ProcurementDecimal.Text(remaining - alreadyRequested, SupplierContractLine.Scale);
            throw ProcurementErrors.RuleViolation(LineField(index), $"Line {position}{ExceedsRemaining}{left}).");
        }
    }

    private static string LineField(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".supplier_contract_line_id";
}
