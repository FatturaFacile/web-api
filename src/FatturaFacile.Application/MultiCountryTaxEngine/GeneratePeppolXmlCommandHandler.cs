// <copyright file="GeneratePeppolXmlCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="GeneratePeppolXmlCommand"/>.</summary>
/// <param name="resolver">The resolution.</param>
/// <param name="clock">The clock.</param>
public sealed class GeneratePeppolXmlCommandHandler(TaxRegimeResolver resolver, IDateTimeProvider clock)
    : IRequestHandler<GeneratePeppolXmlCommand, PeppolXmlDto>
{
    /// <inheritdoc/>
    public Task<PeppolXmlDto> Handle(GeneratePeppolXmlCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PeppolXmlDto> HandleCoreAsync(GeneratePeppolXmlCommand request, CancellationToken cancellationToken)
    {
        var resolution = await resolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        return PeppolInvoiceXml.Build(
            TaxSupplyDefaults.InvoiceNumber(request, now),
            request.IssueDate ?? DateOnly.FromDateTime(now),
            TaxSupplyDefaults.Currency(request),
            resolution);
    }
}
