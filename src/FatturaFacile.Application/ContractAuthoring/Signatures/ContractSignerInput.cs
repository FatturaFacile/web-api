// <copyright file="ContractSignerInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// A person to ask for a signature.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record ContractSignerInput(string? Name, string? Email);
