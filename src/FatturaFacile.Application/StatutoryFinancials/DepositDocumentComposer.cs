// <copyright file="DepositDocumentComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>
/// Writes the deposit documents as ordinary PDF 1.4 files (see <see cref="SimplePdfWriter"/>). They are not PDF/A: no font and no
/// colour profile is embedded, so no conformance level is claimed for them.
/// </summary>
public static class DepositDocumentComposer
{
    private const int LineWidth = 82;
    private static readonly NumberFormatInfo Format = new() { NumberDecimalSeparator = ".", NumberGroupSeparator = "'" };
    private static readonly string[] ManagementSections = ["mr.intro", "mr.performance", "mr.financial_position", "mr.risks", "mr.outlook"];

    /// <summary>Writes a document.</summary>
    /// <param name="kind">One of <see cref="StatutoryArtifactKinds.Documents"/>.</param>
    /// <param name="content">The content of the dossier.</param>
    /// <param name="meeting">The meeting of the minutes.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(string kind, DocumentContent content, MeetingDetails meeting)
    {
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(meeting);
        List<string> lines = [Label(content, "report.not_pdfa"), string.Empty];
        var title = kind switch
        {
            StatutoryArtifactKinds.ManagementReport => Management(lines, content),
            StatutoryArtifactKinds.BoardMinutes => Minutes(lines, content, meeting, "board"),
            StatutoryArtifactKinds.ShareholdersMinutes => Minutes(lines, content, meeting, "shareholders"),
            _ => Dossier(lines, content),
        };
        return SimplePdfWriter.Write(
            Latin(title + " - " + content.Placeholders["company_name"] + " " + content.Placeholders["fiscal_year"]),
            [.. lines.Select(Latin)]);
    }

    private static string Latin(string text) =>
        text.Replace('’', '\'').Replace('‘', '\'').Replace('“', '"').Replace('”', '"').Replace('–', '-').Replace('—', '-').Replace('·', '|');

    private static string Label(DocumentContent content, string key) => content.Texts.Render(key).Title;

    private static string Amount(string value, int scale) => SfMoney.Parse(value).ToString(scale == 0 ? "#,##0" : "#,##0.00", Format);

    private static void Paragraph(List<string> lines, string text, string indent = "")
    {
        foreach (var paragraph in text.ReplaceLineEndings("\n").Split('\n'))
        {
            var current = string.Empty;
            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (current.Length > 0 && indent.Length + current.Length + 1 + word.Length > LineWidth)
                {
                    lines.Add(indent + current);
                    current = word;
                }
                else
                {
                    current = current.Length == 0 ? word : current + " " + word;
                }
            }

            lines.Add(indent + current);
        }
    }

    private static void Heading(List<string> lines, string text)
    {
        lines.Add(string.Empty);
        Paragraph(lines, text.ToUpper(CultureInfo.InvariantCulture));
    }

    private static string Management(List<string> lines, DocumentContent content)
    {
        foreach (var key in ManagementSections)
        {
            var wording = content.Texts.Render(key, content.Placeholders);
            Heading(lines, wording.Title);
            Paragraph(lines, wording.Body);
        }

        Ratios(lines, content);
        return content.Texts.Render("mr.intro").Title;
    }

    private static string Minutes(List<string> lines, DocumentContent content, MeetingDetails meeting, string body)
    {
        var parameters = new Dictionary<string, string>(content.Placeholders, StringComparer.Ordinal)
        {
            ["meeting_date"] = meeting.MeetingDate ?? string.Empty,
            ["meeting_place"] = meeting.MeetingPlace ?? string.Empty,
            ["chair"] = meeting.Chair ?? string.Empty,
            ["secretary"] = meeting.Secretary ?? string.Empty,
            ["attendees"] = string.Join(", ", meeting.Attendees),
            ["allocation"] = Allocation(content),
        };
        var wording = content.Texts.Render((content.Italian ? "it" : "ch") + ".minutes." + body, parameters);
        Paragraph(lines, wording.Body);
        return wording.Title;
    }

    private static string Dossier(List<string> lines, DocumentContent content)
    {
        Paragraph(lines, content.Placeholders["legal_reference"] + " - " + content.Placeholders["currency"]);
        Statement(lines, content, Label(content, "report.balance_sheet"), content.BalanceSheet);
        Statement(lines, content, Label(content, "report.income_statement"), content.IncomeStatement);
        if (content.CashFlow.Count > 0)
        {
            Statement(lines, content, Label(content, "report.cash_flow") + " (" + content.CashFlowLabel + ")", content.CashFlow);
        }

        if (content.Notes is { } notes)
        {
            Notes(lines, content, notes);
        }

        if (content.Allocation is not null)
        {
            Heading(lines, Label(content, "report.profit_allocation"));
            Paragraph(lines, Allocation(content));
        }

        Ratios(lines, content);
        if (content.Validation is { } validation)
        {
            Heading(lines, Label(content, "report.validation"));
            lines.Add(validation.Status.ToUpperInvariant());
            foreach (var issue in validation.Errors.Concat(validation.Warnings))
            {
                Paragraph(lines, "- " + issue.Message);
            }
        }

        return Label(content, "report.dossier_title");
    }

    private static void Statement(List<string> lines, DocumentContent content, string title, IReadOnlyList<StatutoryLineDto> rows)
    {
        Heading(lines, title);
        foreach (var line in rows)
        {
            var amounts = Amount(line.Amount, content.Scale);
            if (line.ComparativeAmount is { } before)
            {
                amounts += " | " + Amount(before, content.Scale);
            }

            Paragraph(lines, content.Texts.Line(line.Code) + ": " + amounts, new string(' ', Math.Min(line.Level, 4) * 2));
        }
    }

    private static void Notes(List<string> lines, DocumentContent content, NotesDto workspace)
    {
        Heading(lines, Label(content, content.Italian ? "report.notes_it" : "report.notes_ch"));
        foreach (var section in workspace.NarrativeTextSections)
        {
            Heading(lines, section.Title);
            Paragraph(lines, section.Body);
        }

        foreach (var row in Rows(workspace, "fixed_assets"))
        {
            Paragraph(lines, $"{row["category"]}: {Amount(row["closing_cost"]?.ToString() ?? "0", content.Scale)} | {Amount(row["net_book_value"]?.ToString() ?? "0", content.Scale)}");
        }

        foreach (var row in Rows(workspace, "equity"))
        {
            Paragraph(lines, $"{row["label"]}: {Amount(row["opening"]?.ToString() ?? "0", content.Scale)} | {Amount(row["closing"]?.ToString() ?? "0", content.Scale)}");
        }
    }

    private static IEnumerable<JsonObject> Rows(NotesDto notes, string table) =>
        (notes.QuantitativeTables[table]?["rows"] as JsonArray ?? []).OfType<JsonObject>();

    private static void Ratios(List<string> lines, DocumentContent content)
    {
        Heading(lines, Label(content, "report.ratios"));
        foreach (var indicator in content.Indicators.Indicators)
        {
            var decimals = string.Equals(indicator.Unit, "amount", StringComparison.Ordinal) ? content.Scale : 2;
            var value = indicator.Value is null ? "-" : Amount(indicator.Value, decimals);
            Paragraph(lines, indicator.Label + ": " + value + (indicator.Value is not null && string.Equals(indicator.Unit, "percent", StringComparison.Ordinal) ? " %" : string.Empty));
        }

        foreach (var alert in content.Indicators.Alerts)
        {
            Paragraph(lines, alert.Message);
        }
    }

    private static string Allocation(DocumentContent content)
    {
        if (content.Allocation is not { } allocation)
        {
            return Label(content, "allocation.none");
        }

        var parts = new (string Key, string Value)[]
        {
            ("allocation.legal_reserve", allocation.LegalReserveAllocation),
            ("allocation.dividends", allocation.Dividends),
            ("allocation.other_reserves", allocation.OtherReserves),
        }
        .Where(p => SfMoney.Parse(p.Value) > 0m)
        .Select(p => Label(content, p.Key) + " " + Amount(p.Value, content.Scale))
        .ToList();
        var carried = SfMoney.Parse(allocation.CarriedForwardOut) < 0m ? "allocation.loss_carried" : "allocation.carried_forward";
        parts.Add(Label(content, carried) + " " + Amount(allocation.CarriedForwardOut, content.Scale));
        return string.Join("; ", parts);
    }
}
