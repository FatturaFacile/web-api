// <copyright file="WorkflowMatrixWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>Writes a matrix as a whole, keeping codes unique and one default per subject type.</summary>
/// <param name="matrices">The matrices.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenant">The current tenant.</param>
public sealed class WorkflowMatrixWriter(IRepository<WorkflowApprovalMatrix> matrices, IRepository<Tenant> tenants, ITenantProvider tenant)
{
    /// <summary>Applies the fields to a matrix.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="fields">The validated fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The code is taken.</exception>
    public Task ApplyAsync(WorkflowApprovalMatrix matrix, WorkflowMatrixFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(matrix, fields, cancellationToken);
    }

    private static string Value(string? text) => text?.Trim() ?? string.Empty;

    private static string? Code(string? currency) => string.IsNullOrWhiteSpace(currency) ? null : currency.Trim().ToUpperInvariant();

    private async Task ApplyCoreAsync(WorkflowApprovalMatrix matrix, WorkflowMatrixFields fields, CancellationToken cancellationToken)
    {
        var subject = fields.SubjectType.Value!;
        var id = matrix.Id;
        var code = Value(fields.Code.Value);
        if (code.Length > 0 && !string.Equals(code, matrix.Code, StringComparison.Ordinal))
        {
            if (await matrices.AnyAsync(m => m.Code == code && m.Id != id, cancellationToken).ConfigureAwait(false))
            {
                throw WorkflowErrors.MatrixCodeTaken();
            }

            matrix.Code = code;
        }
        else if (matrix.Code.Length == 0)
        {
            matrix.Code = await NextCodeAsync(subject, cancellationToken).ConfigureAwait(false);
        }

        matrix.Name = Value(fields.Name.Value);
        matrix.SubjectType = subject;
        matrix.Currency = Code(fields.Currency.Value);
        matrix.Priority = fields.Priority.Value ?? WorkflowApprovalMatrix.DefaultPriority;
        matrix.IsActive = fields.IsActive.Value ?? true;
        matrix.IsDefault = fields.IsDefault.Value ?? false;
        matrix.AutoApproveBelow = fields.AutoApproveBelow.Value;
        matrix.FallbackApproverType = fields.HasFallback ? fields.FallbackType.Value : null;
        matrix.FallbackApproverValue = fields.HasFallback ? fields.FallbackValue.Value : null;
        var functional = Code((await tenants.GetByIdAsync(tenant.TenantId!.Value, cancellationToken).ConfigureAwait(false))?.DefaultCurrency);
        matrix.ConditionsJson = JsonSerializer.Serialize(fields.Conditions.Select(c => new WorkflowMatrixCondition(
            Guid.CreateVersion7(),
            c.Field.Value!,
            WorkflowMatrixOperators.Canonical(c.Operator.Value!),
            c.Value.Value ?? WorkflowJson.Element("null"))));
        matrix.TiersJson = JsonSerializer.Serialize(fields.Tiers.OrderBy(t => t.TierLevel.Value).Select(t => new WorkflowMatrixTier
        {
            Id = Guid.CreateVersion7(),
            TierLevel = t.TierLevel.Value!.Value,
            ApproverType = t.ApproverType.Value!,
            ApproverValue = Value(t.ApproverValue.Value),
            ApprovalType = t.ApprovalType.Value ?? WorkflowApprovalTypes.OrParallel,
            ThresholdMin = t.ThresholdMin.Value,
            ThresholdMax = t.ThresholdMax.Value,
            ThresholdMinInclusive = t.ThresholdMinInclusive.Value ?? true,
            Currency = Code(t.Currency.Value) ?? functional,
        }));
        if (matrix.IsDefault)
        {
            foreach (var other in await matrices.ListAsync(m => m.SubjectType == subject && m.IsDefault && m.Id != id, cancellationToken).ConfigureAwait(false))
            {
                other.IsDefault = false;
                matrices.Update(other);
            }
        }
    }

    private async Task<string> NextCodeAsync(string subject, CancellationToken cancellationToken)
    {
#pragma warning disable CA1308 // Codes are written in capitals.
        var prefix = $"MX-{subject.ToUpperInvariant()}-";
#pragma warning restore CA1308
        var taken = (await matrices.ListAsync(m => m.Code.StartsWith(prefix), cancellationToken).ConfigureAwait(false))
            .Select(m => m.Code)
            .ToHashSet(StringComparer.Ordinal);
        var number = taken.Count;
        string code;
        do
        {
            code = prefix + (++number).ToString(CultureInfo.InvariantCulture);
        }
        while (taken.Contains(code));

        return code;
    }
}
