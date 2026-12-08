// <copyright file="ListSwissVatRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Handles <see cref="ListSwissVatRatesQuery"/>.
/// </summary>
public sealed class ListSwissVatRatesQueryHandler : IRequestHandler<ListSwissVatRatesQuery, IReadOnlyList<SwissVatRateDto>>
{
    private static readonly SwissVatRateDto[] Rates =
    [
        new("standard", "8.1"),
        new("reduced", "2.6"),
        new("accommodation", "3.8"),
        new("exempt", "0"),
    ];

    /// <inheritdoc />
    public Task<IReadOnlyList<SwissVatRateDto>> Handle(ListSwissVatRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult<IReadOnlyList<SwissVatRateDto>>(Rates);
    }
}
