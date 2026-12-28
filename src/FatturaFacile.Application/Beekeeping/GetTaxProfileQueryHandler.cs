// <copyright file="GetTaxProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetTaxProfileQuery"/>.
/// </summary>
/// <param name="profiles">The tax profile reader.</param>
public sealed class GetTaxProfileQueryHandler(
    TaxProfiles profiles)
    : IRequestHandler<GetTaxProfileQuery, TaxProfileDto>
{
    /// <inheritdoc/>
    public Task<TaxProfileDto> Handle(GetTaxProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<TaxProfileDto> HandleCoreAsync(GetTaxProfileQuery request, CancellationToken cancellationToken) =>
        profiles.GetAsync(
            BeekeepingVocabulary.Countries.Contains(request.Country, StringComparer.Ordinal) ? request.Country! : "IT",
            cancellationToken);
}
