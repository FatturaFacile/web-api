// <copyright file="ValidationMessageKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// The translation key of one validation failure. A validator that sets it as the custom state of the failure makes the
/// answer name the key next to the localized message.
/// </summary>
/// <param name="Key">The translation key.</param>
public sealed record ValidationMessageKey(string Key);
