// <copyright file="GetCensusDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Prints a census declaration.
/// </summary>
/// <param name="Id">The declaration.</param>
public sealed record GetCensusDocumentQuery(Guid Id) : IRequest<BeekeepingFile>;
