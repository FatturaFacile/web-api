// <copyright file="ContractCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The customer of a contract, as much as the contract views show.
/// </summary>
/// <param name="Id">The contact.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="Country">The country code.</param>
public sealed record ContractCustomerDto(Guid Id, string? CompanyName, string? Email, string? VatNumber, string Country);
