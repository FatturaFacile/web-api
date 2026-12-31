// <copyright file="ChildcareFamilyMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A message as the family sees it.</summary>
/// <param name="Id">The message.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Direction">to_family or from_family.</param>
/// <param name="Body">The text.</param>
/// <param name="CreatedAt">When it was sent.</param>
public sealed record ChildcareFamilyMessageDto(Guid Id, Guid ChildId, string Direction, string Body, DateTime? CreatedAt);
