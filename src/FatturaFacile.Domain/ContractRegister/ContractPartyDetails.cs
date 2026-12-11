// <copyright file="ContractPartyDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The free-text details of a party of a contract.
/// </summary>
/// <param name="Name">The name; required for an external person.</param>
/// <param name="Email">The e-mail address, or null.</param>
/// <param name="Notes">Notes, or null.</param>
public sealed record ContractPartyDetails(string? Name, string? Email, string? Notes);
