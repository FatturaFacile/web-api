// <copyright file="ChildcareOutstandingChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The forms a child still owes.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="Name">Last and first name.</param>
/// <param name="Missing">The forms.</param>
public sealed record ChildcareOutstandingChildDto(Guid ChildId, string ReferenceCode, string Name, IReadOnlyList<ChildcareMissingFormDto> Missing);
