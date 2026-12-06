// <copyright file="GetInvoiceMatchRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="GetInvoiceMatchRunQuery"/>.
/// </summary>
/// <param name="reader">The run reader.</param>
public sealed class GetInvoiceMatchRunQueryHandler(InvoiceMatchReader reader) : IRequestHandler<GetInvoiceMatchRunQuery, InvoiceMatchRunDto>
{
    /// <inheritdoc/>
    public Task<InvoiceMatchRunDto> Handle(GetInvoiceMatchRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceMatchRunDto> HandleCoreAsync(GetInvoiceMatchRunQuery request, CancellationToken cancellationToken)
    {
        var run = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentDetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
