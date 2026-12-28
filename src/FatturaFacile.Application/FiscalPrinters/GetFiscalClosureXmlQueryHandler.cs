// <copyright file="GetFiscalClosureXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="GetFiscalClosureXmlQuery"/>.</summary>
/// <param name="closures">The closures.</param>
public sealed class GetFiscalClosureXmlQueryHandler(IRepository<DailyCorrispettiviClosure> closures) : IRequestHandler<GetFiscalClosureXmlQuery, FiscalClosureXmlDto>
{
    /// <inheritdoc/>
    public Task<FiscalClosureXmlDto> Handle(GetFiscalClosureXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<FiscalClosureXmlDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var closure = await closures.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DailyCorrispettiviClosure), id);
        var name = string.Create(CultureInfo.InvariantCulture, $"z-report-{closure.ClosureDate:yyyy-MM-dd}-{closure.ZReportNumber}.xml");
        return new FiscalClosureXmlDto(name, closure.RawZXmlPayload ?? string.Empty);
    }
}
