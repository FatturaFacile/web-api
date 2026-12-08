// <copyright file="GetItalianVatExporterPlafondQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Reads the plafond of the habitual exporter without raising anything.
/// </summary>
/// <param name="Mode">The mode.</param>
/// <param name="AsOf">The date.</param>
public sealed record GetItalianVatExporterPlafondQuery(string? Mode, DateOnly? AsOf) : IQuery<ItalianVatExporterPlafondDto>, IItalianVatExporterPlafondRequest;
