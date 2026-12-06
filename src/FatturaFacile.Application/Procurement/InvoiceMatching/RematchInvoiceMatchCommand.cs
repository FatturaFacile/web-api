// <copyright file="RematchInvoiceMatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Matches the invoice of a blocked run again (Laravel "InvoiceMatchResolutionController::rematch").
/// </summary>
/// <param name="Id">The matching run.</param>
/// <param name="Reason">The reason, if any.</param>
public sealed record RematchInvoiceMatchCommand(Guid Id, string? Reason) : ICommand<InvoiceMatchRunDto>, ITransactionalRequest;
