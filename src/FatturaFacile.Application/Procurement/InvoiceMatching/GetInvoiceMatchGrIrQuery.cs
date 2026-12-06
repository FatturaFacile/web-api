// <copyright file="GetInvoiceMatchGrIrQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The GR/IR accounting of a matching run (Laravel "InvoiceMatchingController::grIr").
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetInvoiceMatchGrIrQuery(Guid Id) : IQuery<InvoiceMatchGrIrDto>;
