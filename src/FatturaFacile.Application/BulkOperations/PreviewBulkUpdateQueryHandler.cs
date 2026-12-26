// <copyright file="PreviewBulkUpdateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Handles <see cref="PreviewBulkUpdateQuery"/>.</summary>
/// <param name="planner">The planner.</param>
/// <param name="adapters">The adapters.</param>
/// <param name="texts">The texts.</param>
public sealed class PreviewBulkUpdateQueryHandler(BulkUpdatePlanner planner, BulkRecordAdapters adapters, BulkTexts texts) : IRequestHandler<PreviewBulkUpdateQuery, BulkUpdatePreviewDto>
{
    private const int SampleSize = 10;

    /// <inheritdoc/>
    public Task<BulkUpdatePreviewDto> Handle(PreviewBulkUpdateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BulkUpdatePreviewDto> HandleCoreAsync(PreviewBulkUpdateQuery request, CancellationToken cancellationToken)
    {
        var plan = await planner.PlanAsync(request.Input, cancellationToken).ConfigureAwait(false);
        var labels = new Dictionary<string, IReadOnlyDictionary<Guid, string>>(StringComparer.Ordinal);
        foreach (var source in plan.Changes.Select(c => c.Field.LookupEntity).Where(e => e is not null).Select(e => e!).Distinct(StringComparer.Ordinal))
        {
            labels[source] = await adapters.For(source).LabelsAsync(cancellationToken).ConfigureAwait(false);
        }

        string? Display(BulkField field, string? value) =>
            field.LookupEntity is { } source && Guid.TryParse(value, out var id) ? labels[source].GetValueOrDefault(id) : value;

        var sample = new List<BulkUpdatePreviewRowDto>();
        foreach (var record in plan.Records.Take(SampleSize))
        {
            var (values, issues) = BulkUpdatePlanner.Compute(plan.Changes, record);
            var errors = new List<string>();
            foreach (var issue in issues)
            {
                errors.Add(await texts.IssueAsync(issue.Code, issue.Parameters, cancellationToken).ConfigureAwait(false));
            }

            var before = plan.Changes.ToDictionary(c => c.Field.Name, c => Display(c.Field, record.Values.GetValueOrDefault(c.Field.Column)), StringComparer.Ordinal);
            var after = plan.Changes.ToDictionary(
                c => c.Field.Name,
                c => values.TryGetValue(c.Field.Column, out var next) ? Display(c.Field, next) : null,
                StringComparer.Ordinal);
            sample.Add(new BulkUpdatePreviewRowDto(record.Id, BulkLabels.Of(record), before, after, errors));
        }

        return new BulkUpdatePreviewDto(plan.Records.Count, sample);
    }
}
