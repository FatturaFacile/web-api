// <copyright file="WorkflowMatrixEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Reads the matrices and the rates and picks the approvers of a document.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="rates">The exchange rates.</param>
public sealed class WorkflowMatrixEvaluator(
    IRepository<WorkflowApprovalMatrix> matrices,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    ExchangeRateResolver rates)
{
    /// <summary>Evaluates the active matrices of a subject type.</summary>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="attributes">The document attributes: "amount", "currency" and any field the conditions read.</param>
    /// <param name="matrixId">Restricts the evaluation to one matrix.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<WorkflowMatrixResult> EvaluateAsync(string subjectType, JsonElement attributes, Guid? matrixId, CancellationToken cancellationToken)
    {
        var found = await matrices.ListAsync(m => m.SubjectType == subjectType && m.IsActive, cancellationToken).ConfigureAwait(false);
        List<WorkflowApprovalMatrix> active = [.. found.Where(m => matrixId is null || m.Id == matrixId)];
        var amount = Number(attributes, "amount") ?? 0m;
        var currency = attributes.ValueKind == JsonValueKind.Object && attributes.TryGetProperty("currency", out var code) && code.ValueKind == JsonValueKind.String
            ? code.GetString()
            : null;
        var converted = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var functional = Number(attributes, "amount_functional");
        if (functional is null)
        {
            var home = (await tenants.GetByIdAsync(tenant.TenantId!.Value, cancellationToken).ConfigureAwait(false))?.DefaultCurrency;
            functional = await ConvertAsync(amount, currency, home, cancellationToken).ConfigureAwait(false);
        }

        if (!string.IsNullOrWhiteSpace(currency))
        {
            foreach (var target in active.SelectMany(WorkflowMatrixPicker.Tiers).Select(t => t.Currency).OfType<string>().Distinct(StringComparer.Ordinal))
            {
                converted[target] = await ConvertAsync(amount, currency, target, cancellationToken).ConfigureAwait(false);
            }
        }

        return WorkflowMatrixPicker.Pick(active, attributes, functional.Value, converted);
    }

    private static decimal? Number(JsonElement attributes, string name)
    {
        if (attributes.ValueKind != JsonValueKind.Object || !attributes.TryGetProperty(name, out var value))
        {
            return null;
        }

        var text = value.ValueKind == JsonValueKind.String ? value.GetString() : value.GetRawText();
        return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    private async Task<decimal> ConvertAsync(decimal amount, string? from, string? to, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to)
            ? amount
            : amount * await rates.ResolveAsync(from, to, cancellationToken).ConfigureAwait(false);
}
