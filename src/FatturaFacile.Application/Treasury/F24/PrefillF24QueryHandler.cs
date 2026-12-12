// <copyright file="PrefillF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="PrefillF24Query"/>.</summary>
/// <param name="prefill">The prefill service.</param>
public sealed class PrefillF24QueryHandler(F24PrefillService prefill) : IRequestHandler<PrefillF24Query, F24PrefillDto>
{
    /// <inheritdoc/>
    public Task<F24PrefillDto> Handle(PrefillF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<F24PrefillDto> HandleCoreAsync(PrefillF24Query request, CancellationToken cancellationToken)
    {
        var year = int.Parse(request.Year!, CultureInfo.InvariantCulture);
        var month = int.Parse(request.Month!, CultureInfo.InvariantCulture);
        return prefill.ForMonthAsync(year, month, cancellationToken);
    }
}
