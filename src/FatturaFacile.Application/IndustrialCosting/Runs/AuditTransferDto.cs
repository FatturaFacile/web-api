// <copyright file="AuditTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>A transfer between centers, by code.</summary>
/// <param name="From">The supplier.</param>
/// <param name="To">The receiver.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Share">The share.</param>
/// <param name="Step">The step.</param>
public sealed record AuditTransferDto(string From, string To, decimal Amount, decimal Share, int Step);
