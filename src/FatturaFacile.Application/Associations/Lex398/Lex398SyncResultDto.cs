// <copyright file="Lex398SyncResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>The outcome of a copy of the invoices into the register.</summary>
/// <param name="Added">The entries added.</param>
public sealed record Lex398SyncResultDto(int Added);
