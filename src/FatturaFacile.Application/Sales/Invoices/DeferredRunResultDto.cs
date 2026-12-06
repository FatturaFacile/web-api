// <copyright file="DeferredRunResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The outcome of a deferred billing run: the invoices issued and the groups that were refused.
/// </summary>
/// <param name="Invoices">The issued deferred invoices.</param>
/// <param name="Errors">The refused groups.</param>
public sealed record DeferredRunResultDto(IReadOnlyList<InvoiceDto> Invoices, IReadOnlyList<DeferredRunErrorDto> Errors);
