// <copyright file="ExportCensusXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Exports a census declaration as XML.
/// </summary>
/// <param name="Id">The declaration.</param>
public sealed record ExportCensusXmlQuery(Guid Id) : IRequest<BeekeepingFile>;
