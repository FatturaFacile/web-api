// <copyright file="ExportItalianVatAnnualQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The annual summary as XML (default), PDF or JSON.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Format">The format.</param>
public sealed record ExportItalianVatAnnualQuery(int Year, string? Format = null) : IQuery<ItalianVatAnnualExport>;
