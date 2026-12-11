// <copyright file="ContractObligationCloseBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.ContractRegister;

/// <summary>
/// The optional body of the completion or the waiver of an obligation or milestone.
/// </summary>
/// <param name="Note">The closing note, at most 1000 characters.</param>
public sealed record ContractObligationCloseBody(string? Note);
