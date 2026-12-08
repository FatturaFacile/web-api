// <copyright file="DownloadItalianVatLipeXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The XML file of a LIPE communication.
/// </summary>
/// <param name="Id">The identifier.</param>
public sealed record DownloadItalianVatLipeXmlQuery(Guid Id) : IQuery<ItalianVatExportFile>;
