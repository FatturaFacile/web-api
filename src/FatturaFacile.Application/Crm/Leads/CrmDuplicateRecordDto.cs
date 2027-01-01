// <copyright file="CrmDuplicateRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>A contact or a lead of a duplicate group.</summary>
/// <param name="Id">The record.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code of a contact.</param>
public sealed record CrmDuplicateRecordDto(Guid Id, string Name, string? Email, string? Phone, string? VatNumber, string? FiscalCode);
