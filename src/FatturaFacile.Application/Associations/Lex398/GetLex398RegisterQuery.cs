// <copyright file="GetLex398RegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Reads the register of a year.</summary>
/// <param name="Year">The year.</param>
public sealed record GetLex398RegisterQuery(int Year) : IRequest<Lex398RegisterDto>;
