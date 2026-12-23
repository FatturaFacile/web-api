// <copyright file="ExportOssReturnXmlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Exports a compiled return as schema-validated XML.</summary>
/// <param name="Id">The return.</param>
public sealed record ExportOssReturnXmlCommand(Guid Id) : IRequest<OssXmlExportDto>;
