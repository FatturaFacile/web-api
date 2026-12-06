// <copyright file="RopaCrossBorderTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A transfer of the data of a processing activity to another country.
/// </summary>
/// <param name="CountryCode">The destination country or region code.</param>
/// <param name="AdequacyDecision">Whether an adequacy decision covers the destination.</param>
/// <param name="SafeguardMechanism">The safeguard that legitimizes the transfer.</param>
public sealed record RopaCrossBorderTransfer(string CountryCode, bool AdequacyDecision, string SafeguardMechanism);
