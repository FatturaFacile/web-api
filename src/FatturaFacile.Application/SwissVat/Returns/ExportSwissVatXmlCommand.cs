// <copyright file="ExportSwissVatXmlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Exports the eCH-0217 XML of a return and stores the file ("POST /api/v1/swiss-vat/returns/{id}/export-xml").
/// The command runs outside a transaction so that a refused attempt stays in the export history.
/// </summary>
/// <param name="Id">The return.</param>
public sealed record ExportSwissVatXmlCommand(Guid Id) : ICommand<SwissVatXmlExportDto>;
