// <copyright file="SaveTaxpayerProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="SaveTaxpayerProfileCommand"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="repository">The profiles, to add one.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTaxpayerProfileCommandHandler(TaxpayerProfiles profiles, IRepository<TaxpayerProfile> repository, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTaxpayerProfileCommand, TaxpayerProfileDto>
{
    /// <inheritdoc/>
    public Task<TaxpayerProfileDto> Handle(SaveTaxpayerProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(TaxpayerProfile profile, SaveTaxpayerProfileCommand request)
    {
        profile.Country = request.Country.Or(profile.Country) ?? profile.Country;
        profile.FiscalCode = request.FiscalCode.Or(profile.FiscalCode);
        profile.VatNumber = request.VatNumber.Or(profile.VatNumber);
        profile.TaxpayerName = request.TaxpayerName.Or(profile.TaxpayerName);
        profile.CantonCode = request.CantonCode.Or(profile.CantonCode);
        profile.SwissVatMethod = request.SwissVatMethod.Or(profile.SwissVatMethod) ?? profile.SwissVatMethod;
        profile.SwissUid = request.SwissUid.Or(profile.SwissUid);
        profile.OverdueTaxRollsAmount = request.OverdueTaxRollsAmount.Or(profile.OverdueTaxRollsAmount) ?? profile.OverdueTaxRollsAmount;
        profile.DebtorIban = request.DebtorIban.Or(profile.DebtorIban);
        profile.InpsMatricola = request.InpsMatricola.Or(profile.InpsMatricola);
        profile.InpsOfficeCode = request.InpsOfficeCode.Or(profile.InpsOfficeCode);
        profile.InailOfficeCode = request.InailOfficeCode.Or(profile.InailOfficeCode);
        profile.InailPosition = request.InailPosition.Or(profile.InailPosition);
    }

    private async Task<TaxpayerProfileDto> HandleCoreAsync(SaveTaxpayerProfileCommand request, CancellationToken cancellationToken)
    {
        var existing = await profiles.FindAsync(cancellationToken).ConfigureAwait(false);
        var profile = existing ?? new TaxpayerProfile();
        Apply(profile, request);
        if (existing is null)
        {
            await repository.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxpayerProfileDto>(profile);
    }
}
