// <copyright file="GetCurrencySettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>Gets the currency settings of the company.</summary>
public sealed record GetCurrencySettingsQuery : IQuery<CurrencySettingsDto>;
