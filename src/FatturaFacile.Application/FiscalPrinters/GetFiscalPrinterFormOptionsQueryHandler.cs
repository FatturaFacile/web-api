// <copyright file="GetFiscalPrinterFormOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="GetFiscalPrinterFormOptionsQuery"/>.</summary>
public sealed class GetFiscalPrinterFormOptionsQueryHandler : IRequestHandler<GetFiscalPrinterFormOptionsQuery, FiscalPrinterFormOptionsDto>
{
    /// <inheritdoc/>
    public Task<FiscalPrinterFormOptionsDto> Handle(GetFiscalPrinterFormOptionsQuery request, CancellationToken cancellationToken)
    {
        var drivers = FiscalDriverProtocols.All
            .Select(d => new FiscalDriverOptionDto(d, $"FISCAL_PRINTERS.V.{d}", FiscalDriverProtocols.CountriesOf(d), FiscalDriverProtocols.PayloadFormatOf(d)))
            .ToList();
        return Task.FromResult(new FiscalPrinterFormOptionsDto(drivers, FiscalCountries.All, FiscalTerminalProviders.All, ItalianVatDepartments.Defaults, ["8.1", "2.6", "3.8", "0.0"], SwissCashRounding.Step));
    }
}
