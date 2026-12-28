// <copyright file="SaveTaxProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="SaveTaxProfileCommand"/>.
/// </summary>
/// <param name="profiles">The tax profiles.</param>
/// <param name="reader">The tax profile reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTaxProfileCommandHandler(
    IRepository<TaxProfile> profiles,
    TaxProfiles reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTaxProfileCommand, TaxProfileDto>
{
    /// <inheritdoc/>
    public Task<TaxProfileDto> Handle(SaveTaxProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxProfileDto> HandleCoreAsync(SaveTaxProfileCommand request, CancellationToken cancellationToken)
    {
        var country = request.Country!;
        var regime = request.Regime!;
        if (!AgriculturalVat.IsAllowedRegime(country, regime))
        {
            throw BeekeepingErrors.TaxRegimeInvalid();
        }

        var rows = await profiles.ListAsync(p => p.Country == country, cancellationToken).ConfigureAwait(false);
        var profile = rows.Count > 0 ? rows[0] : new TaxProfile { Country = country };
        profile.Regime = regime;
        profile.CompensationOverridesJson = request.CompensationOverrides is { } overrides ? JsonSerializer.Serialize(overrides) : null;
        profile.AnnualTurnover = request.AnnualTurnover ?? 0m;
        if (rows.Count == 0)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.GetAsync(country, cancellationToken).ConfigureAwait(false);
    }
}
