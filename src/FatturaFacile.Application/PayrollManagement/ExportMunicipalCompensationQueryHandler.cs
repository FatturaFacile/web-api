// <copyright file="ExportMunicipalCompensationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ExportMunicipalCompensationQuery"/>.</summary>
/// <param name="compensation">The cantonal compensation.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportMunicipalCompensationQueryHandler(FrontierCompensation compensation, IDateTimeProvider clock)
    : IRequestHandler<ExportMunicipalCompensationQuery, FrontierCompensationFile>
{
    /// <inheritdoc/>
    public Task<FrontierCompensationFile> Handle(ExportMunicipalCompensationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return compensation.CompensationFileAsync(request.Filter.Year ?? clock.UtcNow.Year, request.Filter.RegimeOrDefault, cancellationToken);
    }
}
