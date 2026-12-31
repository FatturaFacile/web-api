// <copyright file="ExportDataSubjectDataCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Exports the data of the person of a request and records the export in the access log.</summary>
/// <param name="Id">The request.</param>
/// <param name="IpAddress">The address of the caller.</param>
public sealed record ExportDataSubjectDataCommand(Guid Id, string? IpAddress) : IRequest<DataSubjectExportDto>;
