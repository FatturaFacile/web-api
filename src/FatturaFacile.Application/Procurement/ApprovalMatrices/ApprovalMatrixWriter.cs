// <copyright file="ApprovalMatrixWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Writes an approval matrix with its cost center rule and its tiers (Laravel "ProcurementApprovalService::createMatrix" and
/// "PassiveInvoiceApprovalService::createMatrix"). Every tier is "and_parallel".
/// </summary>
/// <param name="matrices">The matrices.</param>
/// <param name="rules">The rules of the matrices.</param>
/// <param name="tiers">The tiers of the matrices.</param>
/// <param name="tenantRecords">The tenants (for the default currency).</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class ApprovalMatrixWriter(
    IRepository<ApprovalMatrix> matrices,
    IRepository<ApprovalMatrixRule> rules,
    IRepository<ApprovalMatrixTier> tiers,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants)
{
    /// <summary>
    /// The length of the target prefix of the code of a procurement matrix.
    /// </summary>
    public const int TargetPrefixLength = 8;

    /// <summary>
    /// The prefix of the code of a supplier invoice matrix.
    /// </summary>
    public const string InvoiceCodePrefix = "PI";

    /// <summary>
    /// Builds the code prefix of a procurement matrix: the first eight letters of the target, upper case.
    /// </summary>
    /// <param name="target">The target alias.</param>
    /// <returns>The prefix.</returns>
    public static string ProcurementCodePrefix(string target)
    {
        ArgumentNullException.ThrowIfNull(target);
        var upper = target.ToUpperInvariant();
        return upper.Length > TargetPrefixLength ? upper[..TargetPrefixLength] : upper;
    }

    /// <summary>
    /// Creates the matrix, its rule and its tiers; the caller saves.
    /// </summary>
    /// <param name="codePrefix">The prefix of the generated code.</param>
    /// <param name="storedType">The stored class of the governed document.</param>
    /// <param name="input">The request fields, already validated.</param>
    /// <param name="withCurrency">Whether the tiers carry a currency (the tenant currency when the request has none).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix with its tiers.</returns>
    public Task<ApprovalMatrixView> CreateAsync(string codePrefix, string storedType, ApprovalMatrixInput input, bool withCurrency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(codePrefix);
        ArgumentNullException.ThrowIfNull(storedType);
        ArgumentNullException.ThrowIfNull(input);
        return CreateCoreAsync(codePrefix, storedType, input, withCurrency, cancellationToken);
    }

    private async Task<ApprovalMatrixView> CreateCoreAsync(string codePrefix, string storedType, ApprovalMatrixInput input, bool withCurrency, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        var matrix = new ApprovalMatrix(codePrefix + "-" + Guid.CreateVersion7().ToString("D", CultureInfo.InvariantCulture), ProcurementInputs.Text(input.Name.Value)!, storedType);
        matrix.AssignTenant(tenantId);
        await matrices.AddAsync(matrix, cancellationToken).ConfigureAwait(false);
        if (input.CostCenterId.Value is { } costCenter)
        {
            var rule = ApprovalMatrixRule.ForCostCenter(matrix.Id, costCenter);
            rule.AssignTenant(tenantId);
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        var defaultCurrency = withCurrency ? await DefaultCurrencyAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var written = new List<ApprovalMatrixTier>();
        foreach (var source in input.Tiers.Value!)
        {
            var tier = new ApprovalMatrixTier(matrix.Id, source.TierLevel!.Value, ProcurementInputs.Text(source.ApproverType)!, ProcurementInputs.Text(source.ApproverValue)!);
            tier.AssignTenant(tenantId);
            var currency = withCurrency ? ProcurementInputs.Text(source.Currency) ?? defaultCurrency : null;
            tier.SetThresholds(source.ThresholdMin, source.ThresholdMax, currency);
            await tiers.AddAsync(tier, cancellationToken).ConfigureAwait(false);
            written.Add(tier);
        }

        return new ApprovalMatrixView(matrix, input.CostCenterId.Value, [.. written.OrderBy(t => t.TierLevel)]);
    }

    private async Task<string?> DefaultCurrencyAsync(Guid? tenantId, CancellationToken cancellationToken)
    {
        var tenant = tenantId is { } id ? await tenantRecords.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return ProcurementInputs.Text(tenant?.DefaultCurrency);
    }
}
