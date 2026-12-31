// <copyright file="SdsAudience.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The customers a safety data sheet revision concerns.</summary>
/// <param name="EligibleCustomers">The number of B2B customers that bought the product in the last twelve months.</param>
/// <param name="Reached">The customers the revision is sent to.</param>
public sealed record SdsAudience(int EligibleCustomers, IReadOnlyList<Contact> Reached);
