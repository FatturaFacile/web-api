// <copyright file="GetStatutoryLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Gets the choices and texts of the screens.</summary>
/// <param name="Locale">it, en, de or fr; Italian when not sent.</param>
public sealed record GetStatutoryLookupsQuery(string? Locale) : IQuery<StatutoryLookupsDto>;
