// <copyright file="RequestInvoiceMatchCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Asks the supplier for a credit note (Laravel "InvoiceMatchResolutionController::requestCreditNote").
/// </summary>
/// <param name="Id">The matching run.</param>
/// <param name="Reason">Why a credit note is requested.</param>
/// <param name="ExpectedCreditAmount">The credit expected; the variance of the run when omitted.</param>
public sealed record RequestInvoiceMatchCreditNoteCommand(Guid Id, string? Reason, decimal? ExpectedCreditAmount) : ICommand<InvoiceMatchRunDto>, ITransactionalRequest;
