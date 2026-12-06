// <copyright file="ResolveInvoiceMatchPartiallyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Accepts some of the discrepant lines (Laravel "InvoiceMatchResolutionController::partialResolution").
/// </summary>
/// <param name="Id">The matching run.</param>
/// <param name="Reason">Why the lines are accepted.</param>
/// <param name="LineIds">The discrepant lines to accept, as sent.</param>
public sealed record ResolveInvoiceMatchPartiallyCommand(Guid Id, string? Reason, IReadOnlyList<string>? LineIds) : ICommand<InvoiceMatchRunDto>, ITransactionalRequest;
