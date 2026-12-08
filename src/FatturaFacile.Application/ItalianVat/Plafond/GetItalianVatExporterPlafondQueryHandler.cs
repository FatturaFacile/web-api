// <copyright file="GetItalianVatExporterPlafondQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Handles <see cref="GetItalianVatExporterPlafondQuery"/>.
/// </summary>
/// <param name="service">The plafond service.</param>
public sealed class GetItalianVatExporterPlafondQueryHandler(ItalianVatExporterPlafondService service)
    : IRequestHandler<GetItalianVatExporterPlafondQuery, ItalianVatExporterPlafondDto>
{
    /// <inheritdoc/>
    public Task<ItalianVatExporterPlafondDto> Handle(GetItalianVatExporterPlafondQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.AssessAsync(request.Mode, request.AsOf, cancellationToken);
    }
}
