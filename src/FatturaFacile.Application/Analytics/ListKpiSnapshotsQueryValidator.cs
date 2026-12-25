// <copyright file="ListKpiSnapshotsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks the filters of the snapshot series.</summary>
public sealed class ListKpiSnapshotsQueryValidator : AbstractValidator<ListKpiSnapshotsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListKpiSnapshotsQueryValidator"/> class.</summary>
    public ListKpiSnapshotsQueryValidator()
    {
        _ = RuleFor(q => q.Kpi)
            .Must(v => v is null || AnalyticsVocabulary.SnapshotKpis.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected indicator is invalid.");
        _ = RuleFor(q => q.From).IsoDate();
        _ = RuleFor(q => q.To).IsoDate();
        _ = RuleFor(q => q.To).Must((q, to) => AnalyticsRules.InOrder(q.From, to)).WithMessage("The end of the period is before its start.");
    }
}
