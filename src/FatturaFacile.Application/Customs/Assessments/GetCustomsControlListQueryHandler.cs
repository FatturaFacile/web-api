// <copyright file="GetCustomsControlListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Handles <see cref="GetCustomsControlListQuery"/>.</summary>
/// <param name="decisions">The decisions.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="runs">The retrieval runs.</param>
/// <param name="archive">The archive.</param>
/// <param name="presenter">The presentation.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCustomsControlListQueryHandler(
    IRepository<CustomsAssessmentDecision> decisions,
    IRepository<CustomsDeclaration> declarations,
    IRepository<CustomsRetrievalRun> runs,
    CustomsAssessmentArchive archive,
    CustomsAssessmentPresenter presenter,
    IDateTimeProvider clock)
    : IRequestHandler<GetCustomsControlListQuery, CustomsControlListDto>
{
    /// <inheritdoc/>
    public Task<CustomsControlListDto> Handle(GetCustomsControlListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool HasSchemaErrors(string? report)
    {
        if (report is null)
        {
            return false;
        }

        using var document = JsonDocument.Parse(report);
        return document.RootElement.TryGetProperty("schema_errors", out var errors) && errors.GetArrayLength() > 0;
    }

    private async Task<CustomsControlListDto> HandleCoreAsync(GetCustomsControlListQuery request, CancellationToken cancellationToken)
    {
        var date = request.Date ?? DateOnly.FromDateTime(clock.UtcNow);
        var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = start.AddDays(1);
        var found = await decisions.ListAsync(d => d.RetrievedAt >= start && d.RetrievedAt < end, cancellationToken).ConfigureAwait(false);
        var wanted = found.Select(d => d.DeclarationId).ToList();
        var known = (await declarations.ListAsync(d => wanted.Contains(d.Id), cancellationToken).ConfigureAwait(false)).Select(d => d.Id).ToHashSet();
        var postings = await presenter.PostingsAsync([.. found.Select(d => d.Id)], cancellationToken).ConfigureAwait(false);

        var rows = new List<CustomsControlListRowDto>();
        foreach (var decision in found.OrderBy(d => d.DocumentType, StringComparer.Ordinal).ThenBy(d => d.Mrn, StringComparer.Ordinal))
        {
            var flags = new List<string>();
            if (string.Equals(decision.SignatureStatus, CustomsSignatureStatuses.Invalid, StringComparison.Ordinal))
            {
                flags.Add("signature_invalid");
            }
            else if (!string.Equals(decision.SignatureStatus, CustomsSignatureStatuses.Verified, StringComparison.Ordinal))
            {
                flags.Add("signature_unchecked");
            }

            if (!(await archive.VerifyAsync(decision, cancellationToken).ConfigureAwait(false)).IsIntact)
            {
                flags.Add("file_altered");
            }

            if (HasSchemaErrors(decision.SignatureReport))
            {
                flags.Add("schema_mismatch");
            }

            if (decision.DeclarationId is not { } declarationId || !known.Contains(declarationId))
            {
                flags.Add("no_declaration");
            }

            if (string.Equals(decision.Direction, CustomsDeclarationTypes.Import, StringComparison.Ordinal)
                && !string.Equals(postings.GetValueOrDefault(decision.Id)?.Status, CustomsLedgerPostingStatuses.Posted, StringComparison.Ordinal))
            {
                flags.Add("not_posted");
            }

            rows.Add(new CustomsControlListRowDto(decision.Id, decision.Mrn, decision.Version, decision.DocumentType, decision.Direction, decision.DutyAmount, decision.VatAmount, flags));
        }

        var summary = new CustomsControlListSummaryDto(
            rows.Count,
            rows.Count(r => r.Flags.Count > 0),
            CustomsDossierCalculator.Round(rows.Sum(r => r.DutyAmount)),
            CustomsDossierCalculator.Round(rows.Sum(r => r.VatAmount)));
        var started = await runs.ListAsync(r => r.StartedAt >= start && r.StartedAt < end, cancellationToken).ConfigureAwait(false);
        return new CustomsControlListDto(date, summary, rows, [.. started.OrderByDescending(r => r.StartedAt).Select(presenter.Present)]);
    }
}
