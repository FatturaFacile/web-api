// <copyright file="GetInvoiceMatchRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Gets a matching run with its lines and its resolution history (Laravel "InvoiceMatchingController::show").
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetInvoiceMatchRunQuery(Guid Id) : IQuery<InvoiceMatchRunDto>;
