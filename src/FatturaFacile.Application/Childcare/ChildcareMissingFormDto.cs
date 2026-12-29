// <copyright file="ChildcareMissingFormDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A mandatory form not yet returned or signed.</summary>
/// <param name="RequirementId">The form.</param>
/// <param name="Name">The name.</param>
public sealed record ChildcareMissingFormDto(Guid RequirementId, string Name);
