// <copyright file="ListSwissVatExportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Lists the XML exports of a return ("GET /api/v1/swiss-vat/returns/{id}/exports").
/// </summary>
/// <param name="ReturnId">The return.</param>
public sealed record ListSwissVatExportsQuery(Guid ReturnId) : IQuery<IReadOnlyList<SwissVatXmlExportDto>>;
