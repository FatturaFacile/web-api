// <copyright file="GetSalesRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="GetSalesRegisterQuery"/>.
/// </summary>
/// <param name="builder">The register builder.</param>
public sealed class GetSalesRegisterQueryHandler(SalesRegisterBuilder builder)
    : IRequestHandler<GetSalesRegisterQuery, SalesRegisterDto>
{
    /// <inheritdoc/>
    public Task<SalesRegisterDto> Handle(GetSalesRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var from = ReceivablesQueryRules.ReadDate(request.From)!.Value;
        var to = ReceivablesQueryRules.ReadDate(request.To)!.Value;
        var type = string.IsNullOrWhiteSpace(request.DocumentType) ? null : request.DocumentType.Trim();
        return builder.BuildAsync(from, to, type, cancellationToken);
    }
}
