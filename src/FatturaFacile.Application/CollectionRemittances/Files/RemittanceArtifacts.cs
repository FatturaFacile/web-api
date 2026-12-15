// <copyright file="RemittanceArtifacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The files of each remittance type per country (Laravel country strategies).</summary>
public static class RemittanceArtifacts
{
    /// <summary>Writes the files; the first one is the file sent to the bank or factor.</summary>
    /// <param name="country">The country of the company.</param>
    /// <param name="context">The creditor side.</param>
    /// <param name="lines">The receivables.</param>
    /// <returns>The files.</returns>
    public static IReadOnlyList<GeneratedArtifact> Generate(string country, RemittanceContext context, IReadOnlyList<RemittanceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(country);
        ArgumentNullException.ThrowIfNull(context);
        var swiss = country.IsAnyOf("CH", "LI");
        var stamp = context.BatchNumber.ToString("000000", CultureInfo.InvariantCulture);
        return context.BatchType switch
        {
            CollectionBatchTypes.CbiRiba => [new("main", $"RIBA_{stamp}.txt", CbiRiBaFile.Build(context, lines))],
            CollectionBatchTypes.SepaSdd => [new("main", $"SDD_{stamp}.xml", Pain008File.Build(context, lines))],
            CollectionBatchTypes.LsvPlus => [new("main", $"LSV_{stamp}.txt", LsvBddFile.Build(context, lines))],
            CollectionBatchTypes.Bdd => [new("main", $"BDD_{stamp}.txt", LsvBddFile.Build(context, lines))],
            _ when swiss => [new("cession_bordereau", $"CESSION_{stamp}.txt", CessionDocuments.SwissSchedule(context, lines))],
            CollectionBatchTypes.InvoiceAdvance => [new("assifact", $"ASSIFACT_{stamp}.xml", CessionDocuments.Assifact(context, lines))],
            _ =>
            [
                new("assifact", $"ASSIFACT_{stamp}.xml", CessionDocuments.Assifact(context, lines)),
                new("fatturapa_cession", $"CESSIONE_FATTURAPA_{stamp}.xml", CessionDocuments.FatturaPaNotice(context, lines)),
            ],
        };
    }
}
