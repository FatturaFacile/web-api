// <copyright file="ListItalianVatF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Lists the F24 payments of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record ListItalianVatF24Query(int Year) : IQuery<IReadOnlyList<ItalianVatF24Dto>>;
