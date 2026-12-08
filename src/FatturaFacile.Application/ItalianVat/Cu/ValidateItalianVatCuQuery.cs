// <copyright file="ValidateItalianVatCuQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Checks whether the telematic file of a year can be produced.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record ValidateItalianVatCuQuery(int Year) : IQuery<ItalianVatCuValidationDto>;
