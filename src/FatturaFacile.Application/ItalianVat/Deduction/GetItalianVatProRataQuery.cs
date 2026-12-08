// <copyright file="GetItalianVatProRataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// The pro-rata of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record GetItalianVatProRataQuery(int Year) : IQuery<ItalianVatProRataDto>;
