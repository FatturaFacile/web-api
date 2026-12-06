// <copyright file="CreditOverrideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A credit override of a customer (Laravel "CustomerCreditOverrideResource").
/// </summary>
/// <param name="Id">The override identifier.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Scope">The covered documents.</param>
/// <param name="Reason">Why the override was granted.</param>
/// <param name="AuthorizedBy">The user who granted it.</param>
/// <param name="ExpiresAt">When it expires.</param>
/// <param name="RevokedAt">When it was revoked.</param>
/// <param name="RevokeReason">Why it was revoked.</param>
/// <param name="CreatedAt">When it was granted.</param>
public sealed record CreditOverrideDto(
    Guid Id,
    Guid CustomerId,
    string Scope,
    string Reason,
    Guid AuthorizedBy,
    DateTime? ExpiresAt,
    DateTime? RevokedAt,
    string? RevokeReason,
    DateTime? CreatedAt);
