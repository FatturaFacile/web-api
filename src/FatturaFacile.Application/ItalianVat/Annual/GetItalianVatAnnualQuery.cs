// <copyright file="GetItalianVatAnnualQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The annual reconciliation of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record GetItalianVatAnnualQuery(int Year) : IQuery<ItalianVatAnnualDto>;
