// <copyright file="ExportedReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>A receipt of the exported person.</summary>
/// <param name="Number">The number.</param>
/// <param name="IssuedOn">The issue date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Description">The description.</param>
public sealed record ExportedReceiptDto(string Number, DateOnly IssuedOn, decimal Amount, string Description);
