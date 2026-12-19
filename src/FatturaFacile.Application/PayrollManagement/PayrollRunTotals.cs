// <copyright file="PayrollRunTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The totals of the payslips of a run, as shown on the run and kept on the trail.</summary>
/// <param name="Employees">The number of payslips.</param>
/// <param name="Gross">The total of the gross salaries.</param>
/// <param name="Net">The total of the net salaries.</param>
public sealed record PayrollRunTotals(int Employees, decimal Gross, decimal Net)
{
    /// <summary>Gets the totals of no payslip.</summary>
    public static PayrollRunTotals None { get; } = new(0, 0m, 0m);

    /// <summary>Adds up payslips.</summary>
    /// <param name="payslips">The payslips.</param>
    /// <returns>The totals.</returns>
    public static PayrollRunTotals Of(IReadOnlyCollection<PayrollPayslip> payslips)
    {
        ArgumentNullException.ThrowIfNull(payslips);
        return new PayrollRunTotals(payslips.Count, FrontierDecimals.Round(payslips.Sum(p => p.GrossSalary)), FrontierDecimals.Round(payslips.Sum(p => p.NetSalary)));
    }

    /// <summary>Reads the totals kept on a trail row.</summary>
    /// <param name="json">The JSON object.</param>
    /// <returns>The text values by name.</returns>
    public static IReadOnlyDictionary<string, string> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return ReadOnlyDictionary<string, string>.Empty;
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(json) is { } parsed ? parsed : ReadOnlyDictionary<string, string>.Empty;
        }
        catch (JsonException)
        {
            return ReadOnlyDictionary<string, string>.Empty;
        }
    }

    /// <summary>Writes the totals the way a trail row keeps them.</summary>
    /// <returns>The JSON object.</returns>
    public string ToJson() => JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["employees_count"] = Employees.ToString(CultureInfo.InvariantCulture),
        ["total_gross"] = FrontierDecimals.Money(Gross),
        ["total_net"] = FrontierDecimals.Money(Net),
    });
}
