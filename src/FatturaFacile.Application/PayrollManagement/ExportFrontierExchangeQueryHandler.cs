// <copyright file="ExportFrontierExchangeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ExportFrontierExchangeQuery"/>.</summary>
/// <param name="compensation">The frontier compensation data.</param>
public sealed class ExportFrontierExchangeQueryHandler(FrontierCompensation compensation) : IRequestHandler<ExportFrontierExchangeQuery, PayrollDownloadFile>
{
    /// <inheritdoc/>
    public Task<PayrollDownloadFile> Handle(ExportFrontierExchangeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return compensation.ExchangeFileAsync(request.Year!.Value, cancellationToken);
    }
}
