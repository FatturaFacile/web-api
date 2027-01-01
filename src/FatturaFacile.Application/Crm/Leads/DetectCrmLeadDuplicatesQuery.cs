// <copyright file="DetectCrmLeadDuplicatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Finds the leads that match some identifiers.</summary>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="VatNumber">The VAT number.</param>
public sealed record DetectCrmLeadDuplicatesQuery(string? Email, string? Phone, string? CompanyName, string? VatNumber) : IQuery<IReadOnlyList<CrmLeadDto>>;
