// <copyright file="ArubaRemotePage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A page of the invoices Aruba keeps.</summary>
/// <param name="Content">The invoices of the page.</param>
/// <param name="Page">The number of the page, from 1.</param>
/// <param name="Size">The size of a page.</param>
/// <param name="TotalPages">The number of pages.</param>
/// <param name="TotalElements">The number of invoices found.</param>
public sealed record ArubaRemotePage(IReadOnlyList<ArubaRemoteInvoice> Content, int Page, int Size, int TotalPages, int TotalElements);
