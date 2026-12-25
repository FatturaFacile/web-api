// <copyright file="HealthExpenseCsv.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>
/// Writes the export as the Laravel "ExcelCsvWriter" does: UTF-8 byte order mark, semicolons, every cell quoted, CRLF and
/// neutralised formulas.
/// </summary>
public static class HealthExpenseCsv
{
    private static readonly string[] Columns =
    [
        "pIva", "dataEmissione", "dispositivo", "numDocumento", "dataPagamento", "flagPagamentoAnticipato", "flagOperazione",
        "cfCittadino", "tipoSpesa", "flagTipoSpesa", "importo", "aliquotaIVA", "naturaIVA", "pagamentoTracciato", "tipoDocumento",
        "flagOpposizione",
    ];

    /// <summary>Builds the file.</summary>
    /// <param name="rows">The rows.</param>
    /// <returns>The bytes of the file.</returns>
    public static byte[] ToBytes(IEnumerable<HealthExpenseExportRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        Append(text, Columns);
        foreach (var row in rows)
        {
            Append(text, row.Values());
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    private static void Append(StringBuilder text, IEnumerable<string> cells) =>
        _ = text
            .AppendJoin(';', cells.Select(cell => "\"" + LedgerAccountsExporter.Neutralize(cell).Replace("\"", "\"\"", StringComparison.Ordinal) + "\""))
            .Append("\r\n");
}
