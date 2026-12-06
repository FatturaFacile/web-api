// <copyright file="OverrideInvoiceMatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The supervisor override of the payment block (Laravel "InvoiceMatchResolutionController::override").
/// </summary>
/// <param name="Id">The matching run.</param>
/// <param name="Reason">Why the block is overridden.</param>
public sealed record OverrideInvoiceMatchCommand(Guid Id, string? Reason) : ICommand<InvoiceMatchRunDto>, ITransactionalRequest;
