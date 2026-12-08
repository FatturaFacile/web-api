// <copyright file="DownloadItalianVatCuFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Downloads the telematic file of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record DownloadItalianVatCuFileQuery(int Year) : IQuery<ItalianVatExportFile>;
