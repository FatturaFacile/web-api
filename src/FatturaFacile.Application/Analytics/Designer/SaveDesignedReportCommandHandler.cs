// <copyright file="SaveDesignedReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Creates or replaces a designed report.</summary>
/// <param name="reports">The reports.</param>
/// <param name="access">The access rules.</param>
/// <param name="planner">The planner.</param>
/// <param name="tenants">The company.</param>
public sealed class SaveDesignedReportCommandHandler(
    IRepository<DesignedReport> reports,
    DesignedReportAccess access,
    ReportPlanner planner,
    ITenantProvider tenants)
    : IRequestHandler<SaveDesignedReportCommand, DesignedReportDto>
{
    /// <inheritdoc/>
    public Task<DesignedReportDto> Handle(SaveDesignedReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Stored(JsonElement? value) => JsonShapes.IsEmpty(value) ? null : value!.Value.GetRawText();

    private async Task<DesignedReportDto> HandleCoreAsync(SaveDesignedReportCommand request, CancellationToken cancellationToken)
    {
        var report = request.Id is { } id
            ? await access.ManageableAsync(id, cancellationToken).ConfigureAwait(false)
            : new DesignedReport { UserId = access.UserId };
        var name = request.Name!.Trim();
        var owner = report.UserId;
        var current = request.Id;
        if (await reports.AnyAsync(d => d.UserId == owner && d.Name == name && d.Id != current, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("analytics_designed_report_name_taken", "name", "A report with this name already exists.");
        }

        var users = (request.SharedWith ?? []).Select(Guid.Parse).ToList();
        if (!await access.AreMembersAsync(users, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("shared_with", "The selected users are not members of this company.");
        }

        var plan = await planner.BuildAsync(request.Document, "spec.", requirePivot: false, cancellationToken).ConfigureAwait(false);
        var visibility = request.Visibility
            ?? (request.IsShared == true ? ReportVisibilities.TenantPublic : ReportVisibilities.Private);
        report.Name = name;
        report.Description = request.Description;
        report.Dataset = plan.Dataset.Key;
        report.SpecJson = plan.Spec.ToJson();
        report.PivotJson = plan.HasLayout ? JsonSerializer.Serialize(plan.Pivot!.Layout) : null;
        report.CalculatedFieldsJson = JsonSerializer.Serialize(plan.Calculated);
        report.FormattingJson = JsonSerializer.Serialize(plan.Pivot?.Formatting ?? []);
        report.ChartJson = plan.Pivot is null ? Stored(request.Document.ChartConfig) : JsonSerializer.Serialize(plan.Pivot.Chart);
        report.Visibility = visibility;
        report.IsShared = string.Equals(visibility, ReportVisibilities.TenantPublic, StringComparison.Ordinal);
        report.SharedRoleIdsJson = JsonSerializer.Serialize(request.SharedRoleIds ?? []);
        report.SharedWithJson = JsonSerializer.Serialize(users);
        if (request.Id is null)
        {
            report.AssignTenant(tenants.TenantId);
            await reports.AddAsync(report, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            reports.Update(report);
        }

        return access.Map(report);
    }
}
