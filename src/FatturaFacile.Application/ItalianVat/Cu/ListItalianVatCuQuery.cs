// <copyright file="ListItalianVatCuQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Lists the certifications of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record ListItalianVatCuQuery(int Year) : IQuery<IReadOnlyList<ItalianVatCuDto>>;
