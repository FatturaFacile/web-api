// <copyright file="ItalianVatReceiptsDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The register document of the takings of a day.
/// </summary>
public static class ItalianVatReceiptsDocument
{
    /// <summary>
    /// Describes the document "COR-yyyymmdd" with the kind of the sectional.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The document.</returns>
    public static ItalianVatDocumentDetails For(DateOnly day) =>
        new(string.Empty, DocumentNumber: "COR-" + day.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
}
