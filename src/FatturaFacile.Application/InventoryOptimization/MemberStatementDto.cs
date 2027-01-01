// <copyright file="MemberStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The member statement dto.</summary>
/// <param name="MemberTenantId">The member tenant id.</param>
/// <param name="MemberName">The member name.</param>
/// <param name="DemandQuantity">The demand quantity.</param>
/// <param name="BaseAmount">The base amount.</param>
/// <param name="Amount">The amount.</param>
/// <param name="SavingsAmount">The savings amount.</param>
/// <param name="Lines">The lines.</param>
public sealed record MemberStatementDto(
    Guid MemberTenantId,
    string? MemberName,
    decimal DemandQuantity,
    decimal BaseAmount,
    decimal Amount,
    decimal SavingsAmount,
    IReadOnlyList<StatementLineDto> Lines);
