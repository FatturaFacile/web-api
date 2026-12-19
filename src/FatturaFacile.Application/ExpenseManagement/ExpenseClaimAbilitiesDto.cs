// <copyright file="ExpenseClaimAbilitiesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>What the current user can do with an expense report.</summary>
/// <param name="Update">True when the report can be edited.</param>
/// <param name="Submit">True when the report can be submitted.</param>
/// <param name="Approve">True when the report can be approved or rejected.</param>
/// <param name="Settle">True when the report can be paid.</param>
public sealed record ExpenseClaimAbilitiesDto(bool Update, bool Submit, bool Approve, bool Settle);
