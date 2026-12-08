// <copyright file="EbillCustomerLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// The outcome of a link.
/// </summary>
/// <param name="Customer">The linked customer.</param>
public sealed record EbillCustomerLinkDto(EbillCustomerDto Customer);
