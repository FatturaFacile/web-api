// <copyright file="ListItalianVatLipeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The LIPE communications, newest quarter first.
/// </summary>
/// <param name="Year">Only the communications of a year.</param>
public sealed record ListItalianVatLipeQuery(int? Year = null) : IQuery<IReadOnlyList<ItalianVatLipeDto>>;
