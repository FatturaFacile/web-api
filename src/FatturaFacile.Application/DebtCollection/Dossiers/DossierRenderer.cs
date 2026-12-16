// <copyright file="DossierRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.DebtCollection;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>
/// Renders the Betreibungsbegehren (request for debt enforcement, LEF art. 67) of a dossier as a PDF: the competent office, the creditor,
/// the debtor, the claim with the default interest of every invoice and the chronology of invoices, payments and dunning notices. The
/// captions come from the "betreibung" text of the language of the dossier (Laravel "DossierRenderer").
/// </summary>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="templates">The templates.</param>
public sealed class DossierRenderer(ITabularPdfRenderer renderer, TemplateResolver templates)
{
    private const string DateFormat = "dd.MM.yyyy";

    /// <summary>Reads the frozen content of a dossier.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <returns>The snapshot; an empty one when the dossier has none.</returns>
    public static DossierSnapshot SnapshotOf(DunningDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        var empty = new DossierParty(string.Empty, Uid: null, string.Empty, string.Empty, string.Empty, Canton: null, Country: null);
        return DunningJson.Read<DossierSnapshot>(dossier.Snapshot) ?? new DossierSnapshot(DateOnly.FromDateTime(dossier.GeneratedAt ?? DateTime.UnixEpoch), empty, empty, [], [], string.Empty);
    }

    /// <summary>Renders the request.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF bytes.</returns>
    public Task<byte[]> RenderAsync(DunningDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return RenderCoreAsync(dossier, cancellationToken);
    }

    private static string Day(DateOnly value) => value.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static string Describe(DossierParty subject) =>
        string.Join(" - ", new[] { subject.Name, subject.Street, (subject.PostalCode + " " + subject.City).Trim(), string.IsNullOrEmpty(subject.Uid) ? null : "UID: " + subject.Uid }.Where(p => !string.IsNullOrWhiteSpace(p)));

    private static string Describe(DossierOfficeSnapshot? competent) =>
        competent is null ? "-" : string.Join(" - ", new[] { competent.Name, competent.Address, (competent.PostalCode + " " + competent.City).Trim() }.Where(p => !string.IsNullOrWhiteSpace(p)));

    private static string Rate(decimal percent) => percent.ToString("0.####", CultureInfo.InvariantCulture) + "%";

    private async Task<byte[]> RenderCoreAsync(DunningDossier dossier, CancellationToken cancellationToken)
    {
        var labels = await templates.LabelsAsync(DunningTemplateCodes.Betreibung, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var snapshot = SnapshotOf(dossier);
        string T(string key) => labels.GetValueOrDefault(key, string.Empty);
        string Money(decimal amount) => dossier.Currency + " " + NoticePdfRenderer.Swiss(amount);
        var office = DunningJson.Read<DossierOfficeSnapshot>(dossier.OfficeSnapshot);
        var chronology = new List<(DateOnly Day, string Text)>();
        var rows = new List<IReadOnlyList<string>>();
        var index = 0;
        foreach (var claim in snapshot.Claims)
        {
            index++;
            rows.Add([index.ToString(CultureInfo.InvariantCulture), $"{claim.DocumentNumber} ({Day(claim.IssueDate)})", Day(claim.DueDate), Money(claim.Principal), Rate(claim.RatePercent), Money(claim.Interest)]);
            chronology.Add((claim.IssueDate, $"{T("event_invoice")} {claim.DocumentNumber} {Money(claim.OriginalAmount)}"));
            chronology.Add((claim.DueDate, $"{T("event_due")} {claim.DocumentNumber}"));
            chronology.AddRange(claim.Settlements.Select(s => (s.ValueDate, $"{T("event_settlement")} ({s.Type}) {Money(s.Amount)}")));
        }

        chronology.AddRange(snapshot.Notices.Select(n => (n.IssuedOn, $"{T("event_notice")} {n.Number} - {T("level")} {n.Level.ToString(CultureInfo.InvariantCulture)} ({n.Channel})")));
        var footer = new List<string>
        {
            $"{T("office")}: {Describe(office)}",
            $"{T("creditor")}: {Describe(snapshot.Creditor)}",
            $"{T("debtor")}: {Describe(snapshot.Debtor)}",
            string.Empty,
            $"{T("total_principal")}: {Money(dossier.Principal)}",
            $"{T("total_interest")}: {Money(dossier.Interest)}",
            $"{T("total_costs")}: {Money(dossier.Fee)}",
            $"{T("total_claim")}: {Money(dossier.Total)}",
            T("interest_note"),
            string.Empty,
            T("chronology"),
        };
        footer.AddRange(chronology.OrderBy(c => c.Day).Select(c => Day(c.Day) + "  " + c.Text));
        footer.Add(string.Empty);
        footer.Add($"{T("attachments")}: {T("attachments_text")}");
        IReadOnlyList<string> headers = ["#", T("claim_reason"), T("due_date"), T("principal"), T("interest_rate"), T("interest")];
        var subtitle = $"{T("number")}: {dossier.Number} - {T("date")}: {Day(snapshot.AsOf)}";
        return await renderer.RenderAsync(new TabularPdfDocument(T("title"), subtitle, headers, rows, footer), firstPage: 1, cancellationToken).ConfigureAwait(false);
    }
}
