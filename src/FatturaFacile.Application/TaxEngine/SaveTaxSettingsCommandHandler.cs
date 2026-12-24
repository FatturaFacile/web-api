// <copyright file="SaveTaxSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="SaveTaxSettingsCommand"/>.</summary>
/// <param name="store">The settings.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveTaxSettingsCommandHandler(TaxSettingsStore store, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<SaveTaxSettingsCommand, TaxSettingsDto>
{
    /// <inheritdoc/>
    public Task<TaxSettingsDto> Handle(SaveTaxSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveTaxSettingsCommand request, TaxEngineSettings row)
    {
        row.FiscalCountry = request.FiscalCountry.Or(row.FiscalCountry)!;
        row.ViesActive = request.ViesActive.Or(row.ViesActive)!.Value;
        row.VatIdentificationNumber = request.VatIdentificationNumber.Or(row.VatIdentificationNumber);
        row.OssVoluntaryOptIn = request.OssVoluntaryOptIn.Or(row.OssVoluntaryOptIn)!.Value;
        row.IossRegistered = request.IossRegistered.Or(row.IossRegistered)!.Value;
        row.IossNumber = request.IossNumber.Or(row.IossNumber);
        row.ChMailOrderOptIn = request.ChMailOrderOptIn.Or(row.ChMailOrderOptIn)!.Value;
        row.ChMailOrderRegisteredAt = request.ChMailOrderRegisteredAt.Or(row.ChMailOrderRegisteredAt);
    }

    private async Task<TaxSettingsDto> HandleCoreAsync(SaveTaxSettingsCommand request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var row = await store.SaveAsync(today, settings => Apply(request, settings), cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxSettingsDto>(row);
    }
}
