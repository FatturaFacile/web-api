// <copyright file="CamtCsv.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>
/// Writes movements as CSV for spreadsheets: semicolons, UTF-8 with byte order mark, ISO dates, and texts that would run as
/// formulas neutralized. Italy reads a decimal comma, every other locale a decimal point.
/// </summary>
public static class CamtCsv
{
    private const string Prefix = "TOOLS.CAMT.";

    private static readonly char[] Quoted = [';', '"', '\r', '\n'];

    private static readonly string[] Columns =
    [
        "BOOKING_DATE", "VALUE_DATE", "ACCOUNT", "COUNTERPARTY", "COUNTERPARTY_IBAN", "DESCRIPTION", "REFERENCE",
        "BANK_REFERENCE", "MONEY_IN", "MONEY_OUT", "CURRENCY", "STATUS", "REVERSAL", "BATCH",
    ];

    /// <summary>Writes the file.</summary>
    /// <param name="texts">The translated labels.</param>
    /// <param name="statements">The statements of the movements.</param>
    /// <param name="movements">The movements to write.</param>
    /// <param name="locale">The locale of the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public static Task<LedgerExportFile> WriteAsync(
        ToolTexts texts,
        IReadOnlyList<CamtStatementDto> statements,
        IReadOnlyList<CamtMovementDto> movements,
        LocaleCode locale,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(statements);
        ArgumentNullException.ThrowIfNull(movements);
        ArgumentNullException.ThrowIfNull(locale);
        return WriteCoreAsync(texts, statements, movements, locale, cancellationToken);
    }

    private static async Task<LedgerExportFile> WriteCoreAsync(
        ToolTexts texts,
        IReadOnlyList<CamtStatementDto> statements,
        IReadOnlyList<CamtMovementDto> movements,
        LocaleCode locale,
        CancellationToken cancellationToken)
    {
        Task<string> Label(string name) => texts.GetAsync(Prefix + name, locale, cancellationToken);

        var header = new List<string>(Columns.Length);
        foreach (var column in Columns)
        {
            header.Add(await Label("CSV_" + column).ConfigureAwait(false));
        }

        var statuses = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CamtMovementStatuses.Booked] = await Label("STATUS_BOOKED").ConfigureAwait(false),
            [CamtMovementStatuses.Pending] = await Label("STATUS_PENDING").ConfigureAwait(false),
            [CamtMovementStatuses.Info] = await Label("STATUS_INFO").ConfigureAwait(false),
        };
        var yes = await Label("YES").ConfigureAwait(false);

        var numbers = (NumberFormatInfo)NumberFormatInfo.InvariantInfo.Clone();
        numbers.NumberDecimalSeparator = string.Equals(locale.Value, "it-IT", StringComparison.Ordinal) ? "," : ".";

        var text = new StringBuilder();
        AppendLine(text, header);
        foreach (var movement in movements)
        {
            AppendLine(
                text,
                [
                    Date(movement.BookingDate),
                    Date(movement.ValueDate),
                    Safe(statements[movement.Statement].Account),
                    Safe(movement.Counterparty),
                    Safe(movement.CounterpartyIban),
                    Safe(movement.Description),
                    Safe(movement.Reference),
                    Safe(movement.BankReference),
                    movement.Amount > 0 ? movement.Amount.ToString("0.00", numbers) : string.Empty,
                    movement.Amount < 0 ? (-movement.Amount).ToString("0.00", numbers) : string.Empty,
                    Safe(movement.Currency),
                    Safe(statuses[movement.Status]),
                    movement.Reversal ? Safe(yes) : string.Empty,
                    movement.Batch > 1 ? movement.Batch.ToString(CultureInfo.InvariantCulture) : string.Empty,
                ]);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
        return new LedgerExportFile(content, "text/csv", FileName(statements));
    }

    private static string Date(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Safe(string? value) => LedgerAccountsExporter.Neutralize(value);

    private static void AppendLine(StringBuilder text, IEnumerable<string> cells) =>
        _ = text.AppendJoin(';', cells.Select(Cell)).Append("\r\n");

    private static string Cell(string value) =>
        value.IndexOfAny(Quoted) < 0 ? value : "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";

    private static string FileName(IReadOnlyList<CamtStatementDto> statements)
    {
        var stem = statements.Count == 1 ? Path.GetFileNameWithoutExtension(statements[0].FileName) : string.Empty;
        var safe = new string([.. stem.Select(c => char.IsLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '-')]).Trim('-', '.');
        return (safe.Length == 0 ? "camt" : safe[..Math.Min(safe.Length, 100)]) + ".csv";
    }
}
