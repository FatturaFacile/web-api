// <copyright file="SaveReportDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Stores a saved report; names are unique per owner.</summary>
/// <param name="definitions">The saved reports.</param>
/// <param name="access">Who may change what.</param>
/// <param name="tenants">The company.</param>
public sealed class SaveReportDefinitionCommandHandler(
    IRepository<ReportDefinition> definitions,
    ReportDefinitionAccess access,
    ITenantProvider tenants)
    : IRequestHandler<SaveReportDefinitionCommand, ReportDefinitionDto>
{
    /// <inheritdoc/>
    public Task<ReportDefinitionDto> Handle(SaveReportDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReportDefinitionDto> HandleCoreAsync(SaveReportDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = request.Id is { } id
            ? await access.ManageableAsync(id, cancellationToken).ConfigureAwait(false)
            : new ReportDefinition { UserId = access.UserId };
        var name = request.Name!.Trim();
        var owner = definition.UserId;
        var current = request.Id;
        if (await definitions.AnyAsync(d => d.UserId == owner && d.Name == name && d.Id != current, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("analytics_report_name_taken", "name", "A saved report with this name already exists.");
        }

        var custom = string.Equals(request.PeriodPreset, AnalyticsVocabulary.PresetCustom, StringComparison.Ordinal);
        definition.Name = name;
        definition.Description = request.Description;
        definition.KpisJson = ReportKpis.Write(request.Kpis!);
        definition.PeriodPreset = request.PeriodPreset!;
        definition.FromDate = custom ? ReportPeriod.Parse(request.FromDate) : null;
        definition.ToDate = custom ? ReportPeriod.Parse(request.ToDate) : null;
        definition.Compare = request.Compare ?? AnalyticsVocabulary.CompareNone;
        definition.IsShared = request.IsShared ?? false;
        if (request.Id is null)
        {
            definition.AssignTenant(tenants.TenantId);
            await definitions.AddAsync(definition, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            definitions.Update(definition);
        }

        return access.Map(definition);
    }
}
