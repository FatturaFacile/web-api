// <copyright file="InspectionNcrRaiser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Raises the non-conformity of an inspection, never more than one.</summary>
/// <param name="book">The inspections.</param>
/// <param name="inspections">The inspection records.</param>
/// <param name="plans">The plans.</param>
/// <param name="details">The production data of the non-conformities.</param>
/// <param name="records">The non-conformities of the quality module.</param>
/// <param name="nonconformities">The non-conformity records.</param>
public sealed class InspectionNcrRaiser(
    InspectionBook book,
    IRepository<QmcInspection> inspections,
    IRepository<QmcInspectionPlan> plans,
    IRepository<QmcNcrDetail> details,
    NonconformityBook records,
    IRepository<QualityNonconformity> nonconformities)
{
    private const int TitleLength = 190;

    private const int DescriptionLength = 4000;

    /// <summary>Returns the non-conformity of the inspection, raising it when there is none, without saving.</summary>
    /// <param name="inspection">The completed inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The non-conformity.</returns>
    public Task<QualityNonconformity> EnsureAsync(QmcInspection inspection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        return EnsureCoreAsync(inspection, cancellationToken);
    }

    private static string Cut(string text, int length) => text.Length <= length ? text : text[..length];

    private static string Number(decimal? value) => value?.ToString("0.######", CultureInfo.InvariantCulture) ?? "-";

    private static string Line(QmcInspectionResult result)
    {
        var measure = result.InspectionType switch
        {
            QmcVocabulary.Quantitative => $"{Number(result.MeasuredValue)} {result.Unit} [{Number(result.Lsl)} .. {Number(result.Usl)}]",
            QmcVocabulary.Attribute => $"{Number(result.DefectCount)} / {Number(result.MaxDefects ?? 0)}",
            _ => result.QualitativeResult ?? string.Empty,
        };
        return $"- {result.CharacteristicCode} {result.Name}: {measure} ({result.Severity})";
    }

    private async Task<QualityNonconformity> EnsureCoreAsync(QmcInspection inspection, CancellationToken cancellationToken)
    {
        if (inspection.NcrId is { } existing && await nonconformities.GetByIdAsync(existing, cancellationToken).ConfigureAwait(false) is { } found)
        {
            return found;
        }

        var plan = await plans.GetByIdAsync(inspection.PlanId, cancellationToken).ConfigureAwait(false);
        var failed = (await book.ResultsAsync(inspection.Id, cancellationToken).ConfigureAwait(false))
            .Where(x => string.Equals(x.Outcome, QmcVocabulary.Fail, StringComparison.Ordinal))
            .ToList();
        var severity = QmcVocabulary.Severities.LastOrDefault(s => failed.Exists(x => string.Equals(x.Severity, s, StringComparison.Ordinal)));
        var record = new QualityNonconformity
        {
            Title = Cut($"{inspection.Number} · {plan?.Name}", TitleLength),
            Description = failed.Count == 0 ? null : Cut(string.Join('\n', failed.Select(Line)), DescriptionLength),
            Source = inspection.Type switch
            {
                "incoming" => "supplier",
                "in_process" or "final" => QualityVocabulary.Manufacturing,
                _ => "internal",
            },
            Severity = severity ?? QmcVocabulary.Minor,
            OwnerId = inspection.InspectorId,
            ProductId = plan?.ItemId,
            LotNumber = inspection.LotNumber,
            DetectedAt = await records.TodayAsync(cancellationToken).ConfigureAwait(false),
            DetectedBy = records.UserId,
        };
        await records.RegisterAsync(record, cancellationToken).ConfigureAwait(false);
        await details.AddAsync(
            new QmcNcrDetail
            {
                NcrId = record.Id,
                ProductId = plan?.ItemId,
                LotNumber = inspection.LotNumber,
                QuantityAffected = inspection.QuantityInspected ?? 0m,
                QuantityDefective = inspection.QuantityRejected,
                InspectionId = inspection.Id,
            },
            cancellationToken).ConfigureAwait(false);
        inspection.NcrId = record.Id;
        inspections.Update(inspection);
        var audit = new Dictionary<string, object?>(StringComparer.Ordinal) { ["ncr"] = record.Number, ["severity"] = record.Severity };
        await records.Journal.AuditAsync("QMC_INSPECTION_NCR_RAISED", nameof(QmcInspection), inspection.Id, audit, cancellationToken).ConfigureAwait(false);
        return record;
    }
}
