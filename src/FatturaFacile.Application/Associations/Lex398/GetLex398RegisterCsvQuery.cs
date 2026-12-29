// <copyright file="GetLex398RegisterCsvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Exports the register of a year as CSV.</summary>
/// <param name="Year">The year.</param>
public sealed record GetLex398RegisterCsvQuery(int Year) : IRequest<AssociationFileDto>;
