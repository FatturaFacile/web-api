// <copyright file="RunDeferredInvoicingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="RunDeferredInvoicingCommand"/>.
/// </summary>
/// <param name="run">The deferred billing run.</param>
public sealed class RunDeferredInvoicingCommandHandler(DeferredInvoicingRun run) : IRequestHandler<RunDeferredInvoicingCommand, DeferredRunResultDto>
{
    /// <inheritdoc />
    public Task<DeferredRunResultDto> Handle(RunDeferredInvoicingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var overrides = new BillingOverrides { Date = request.Date, DueDate = request.DueDate };
        return run.RunAsync(request.UpToDate.Value!.Value, request.ContactId.Value, overrides, cancellationToken);
    }
}
