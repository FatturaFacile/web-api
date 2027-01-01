// <copyright file="ListCrmMdfClaimsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Lists the claims, newest first.</summary>
/// <param name="FundId">The fund filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListCrmMdfClaimsQuery(Guid? FundId = null, string? Status = null) : IQuery<IReadOnlyList<CrmMdfClaimDto>>;
