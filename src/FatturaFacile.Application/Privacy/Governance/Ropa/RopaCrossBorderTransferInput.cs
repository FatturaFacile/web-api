// <copyright file="RopaCrossBorderTransferInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// A transfer of a processing activity as sent by a client; the fields are checked by the validator.
/// </summary>
/// <param name="CountryCode">The destination country or region code.</param>
/// <param name="AdequacyDecision">Whether an adequacy decision covers the destination.</param>
/// <param name="SafeguardMechanism">The safeguard that legitimizes the transfer.</param>
public sealed record RopaCrossBorderTransferInput(string? CountryCode, bool? AdequacyDecision, string? SafeguardMechanism);
