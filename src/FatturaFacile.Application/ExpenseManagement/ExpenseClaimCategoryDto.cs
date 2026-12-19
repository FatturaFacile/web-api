// <copyright file="ExpenseClaimCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The category shown on an expense line.</summary>
/// <param name="Id">The category.</param>
/// <param name="Code">The code of the category.</param>
/// <param name="NameKey">The translation key of the name.</param>
public sealed record ExpenseClaimCategoryDto(Guid Id, string Code, string NameKey);
