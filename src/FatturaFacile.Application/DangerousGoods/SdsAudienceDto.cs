// <copyright file="SdsAudienceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Who a revision would reach.</summary>
/// <param name="EligibleCustomers">The customers who bought the product.</param>
/// <param name="WillReceive">The customers still to reach.</param>
/// <param name="CustomerIds">Those customers.</param>
public sealed record SdsAudienceDto(int EligibleCustomers, int WillReceive, IReadOnlyList<Guid> CustomerIds);
