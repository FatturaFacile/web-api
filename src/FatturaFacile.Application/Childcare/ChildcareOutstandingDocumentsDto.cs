// <copyright file="ChildcareOutstandingDocumentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>What is missing across the active children.</summary>
/// <param name="Children">The children with missing forms.</param>
/// <param name="TotalMissing">The number of missing forms.</param>
public sealed record ChildcareOutstandingDocumentsDto(IReadOnlyList<ChildcareOutstandingChildDto> Children, int TotalMissing);
