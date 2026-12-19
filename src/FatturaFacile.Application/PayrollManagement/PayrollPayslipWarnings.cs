// <copyright file="PayrollPayslipWarnings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads the warnings stored with a payslip.</summary>
public static class PayrollPayslipWarnings
{
    /// <summary>Reads the stored text.</summary>
    /// <param name="json">The JSON array of codes.</param>
    /// <returns>The codes; empty when the text is blank or damaged.</returns>
    public static IReadOnlyList<string> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
