// <copyright file="EbillBulkVerifyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Customers;

/// <summary>
/// What a bulk verification covered.
/// </summary>
/// <param name="QueuedCustomers">The number of customers named in the request.</param>
/// <param name="AllCustomers">Whether every customer was verified.</param>
public sealed record EbillBulkVerifyDto(int QueuedCustomers, bool AllCustomers);
