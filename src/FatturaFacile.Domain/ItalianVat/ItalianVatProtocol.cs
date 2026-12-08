// <copyright file="ItalianVatProtocol.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The position of a line in a sectional: the register date and the progressive protocol number of its year.
/// </summary>
/// <param name="SectionId">The sectional.</param>
/// <param name="Number">The protocol number.</param>
/// <param name="EntryDate">The date of registration.</param>
public sealed record ItalianVatProtocol(Guid SectionId, int Number, DateOnly EntryDate);
