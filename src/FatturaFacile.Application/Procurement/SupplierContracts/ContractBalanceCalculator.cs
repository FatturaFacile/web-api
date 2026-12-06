// <copyright file="ContractBalanceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Computes the balance of a framework agreement (Laravel "BlanketAgreementBalanceService"). Pure: the contract, its lines and
/// the order lines go in, the balance comes out.
/// </summary>
public static class ContractBalanceCalculator
{
    /// <summary>
    /// The alert code of an ordered amount above the ceiling.
    /// </summary>
    public const string CeilingExceeded = "ceiling_exceeded";

    /// <summary>
    /// The alert code of an ordered amount close to the ceiling.
    /// </summary>
    public const string CeilingNear = "ceiling_near";

    /// <summary>
    /// The alert code of a minimum spend that was not met by the end of the agreement.
    /// </summary>
    public const string MinimumNotMet = "minimum_not_met";

    /// <summary>
    /// The alert code of a minimum spend at risk close to the end of the agreement.
    /// </summary>
    public const string MinimumAtRisk = "minimum_at_risk";

    /// <summary>
    /// The severity of an alert that needs action.
    /// </summary>
    public const string Critical = "critical";

    /// <summary>
    /// The severity of an alert that warns.
    /// </summary>
    public const string Warning = "warning";

    /// <summary>
    /// The days before the end of the agreement from which an unmet minimum spend raises an alert.
    /// </summary>
    public const int MinimumRiskWindowDays = 90;

    /// <summary>
    /// Computes the balance.
    /// </summary>
    /// <param name="contract">The agreement.</param>
    /// <param name="lines">The lines of the agreement.</param>
    /// <param name="orderLines">The lines of the active call-off orders.</param>
    /// <param name="asOf">The day the balance is computed on.</param>
    /// <returns>The balance.</returns>
    public static ContractBalanceDto Calculate(SupplierContract contract, IEnumerable<SupplierContractLine> lines, IEnumerable<ContractOrderLine> orderLines, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(orderLines);
        var (orderedRaw, received, invoiced, perLine) = Totals(orderLines);
        var ceiling = ProcurementDecimal.Round(contract.TotalCommittedAmount);
        var minimum = contract.MinimumSpendAmount is { } spend ? ProcurementDecimal.Round(spend) : (decimal?)null;
        var hasCeiling = ceiling > 0m;
        var ordered = ProcurementDecimal.Round(orderedRaw);
        var shortfall = minimum is { } floor ? ProcurementDecimal.Round(Math.Max(0m, floor - ordered)) : (decimal?)null;
        return new ContractBalanceDto(
            contract.Id,
            contract.Currency,
            contract.Status,
            ProcurementDecimal.Text(ceiling),
            ProcurementDecimal.Text(minimum),
            ProcurementDecimal.Text(ordered),
            ProcurementDecimal.Text(received),
            ProcurementDecimal.Text(invoiced),
            hasCeiling ? ProcurementDecimal.Text(ceiling - ordered) : null,
            hasCeiling ? ProcurementDecimal.Text(ProcurementDecimal.PercentOf(ordered, ceiling)) : null,
            ProcurementDecimal.Text(shortfall),
            minimum is > 0m ? ProcurementDecimal.Text(ProcurementDecimal.PercentOf(ordered, minimum.Value)) : null,
            ProcurementDecimal.Text(contract.AlertThresholdPercent),
            [.. lines.OrderBy(l => l.PriceValidFrom).Select(l => LineBalance(l, perLine))],
            Alerts(contract, ordered, ceiling, shortfall, asOf));
    }

    private static (decimal Ordered, decimal Received, decimal Invoiced, Dictionary<Guid, decimal> PerLine) Totals(IEnumerable<ContractOrderLine> orderLines)
    {
        var ordered = 0m;
        var received = 0m;
        var invoiced = 0m;
        var perLine = new Dictionary<Guid, decimal>();
        foreach (var line in orderLines)
        {
            var open = Math.Max(0m, line.QuantityOrdered - line.QuantityCancelled);
            ordered += open * line.UnitPrice;
            received += Math.Max(0m, line.QuantityReceived - line.QuantityReturned) * line.UnitPrice;
            invoiced += line.QuantityInvoiced * line.UnitPrice;
            if (line.SupplierContractLineId is { } id)
            {
                perLine[id] = perLine.GetValueOrDefault(id) + (open * line.UnitPrice);
            }
        }

        return (ordered, ProcurementDecimal.Round(received), ProcurementDecimal.Round(invoiced), perLine);
    }

    private static ContractBalanceLineDto LineBalance(SupplierContractLine line, IReadOnlyDictionary<Guid, decimal> orderedByLine) =>
        new(
            line.Id,
            line.Description,
            ProcurementDecimal.Text(line.UnitPrice, SupplierContractLine.Scale),
            ProcurementDecimal.Text(line.CommittedQuantity, SupplierContractLine.Scale),
            ProcurementDecimal.Text(line.ReleasedQuantity, SupplierContractLine.Scale),
            ProcurementDecimal.Text(line.CommittedQuantity is { } committed ? Math.Max(0m, committed - line.ReleasedQuantity) : null, SupplierContractLine.Scale),
            ProcurementDecimal.Text(orderedByLine.GetValueOrDefault(line.Id)));

    private static List<ContractBalanceAlertDto> Alerts(SupplierContract contract, decimal ordered, decimal ceiling, decimal? shortfall, DateOnly asOf)
    {
        var alerts = new List<ContractBalanceAlertDto>();
        if (ceiling > 0m && ordered > ceiling)
        {
            alerts.Add(new ContractBalanceAlertDto(CeilingExceeded, Critical));
        }
        else if (ceiling > 0m && ProcurementDecimal.PercentOf(ordered, ceiling) >= contract.AlertThresholdPercent)
        {
            alerts.Add(new ContractBalanceAlertDto(CeilingNear, Warning));
        }

        if (shortfall is > 0m)
        {
            var daysLeft = contract.EndsAt.DayNumber - asOf.DayNumber;
            if (daysLeft < 0)
            {
                alerts.Add(new ContractBalanceAlertDto(MinimumNotMet, Critical));
            }
            else if (daysLeft <= MinimumRiskWindowDays)
            {
                alerts.Add(new ContractBalanceAlertDto(MinimumAtRisk, Warning));
            }
        }

        return alerts;
    }
}
