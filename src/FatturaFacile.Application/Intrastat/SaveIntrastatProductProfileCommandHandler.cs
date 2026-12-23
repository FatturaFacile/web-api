// <copyright file="SaveIntrastatProductProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="SaveIntrastatProductProfileCommand"/>: the product has to exist, and a product has one profile.</summary>
/// <param name="store">The profiles and the products.</param>
/// <param name="profiles">The profiles, to add one.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveIntrastatProductProfileCommandHandler(
    IntrastatProductProfileStore store,
    IRepository<IntrastatProductProfile> profiles,
    IntrastatProductProfilePresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveIntrastatProductProfileCommand, IntrastatProductProfileDto>
{
    /// <inheritdoc/>
    public Task<IntrastatProductProfileDto> Handle(SaveIntrastatProductProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(IntrastatProductProfile profile, SaveIntrastatProductProfileCommand request)
    {
        profile.SupplyKind = request.SupplyKind.Or(profile.SupplyKind) ?? profile.SupplyKind;
        profile.Cn8Code = request.Cn8Code.Or(profile.Cn8Code);
        profile.NetMassKg = request.NetMassKg.Or(profile.NetMassKg);
        profile.SupplementaryUnitsPerUnit = request.SupplementaryUnitsPerUnit.Or(profile.SupplementaryUnitsPerUnit);
        profile.ServiceCode = request.ServiceCode.Or(profile.ServiceCode);
        profile.OriginCountryCode = request.OriginCountryCode.Or(profile.OriginCountryCode);
        profile.OriginProvinceCode = request.OriginProvinceCode.Or(profile.OriginProvinceCode);
    }

    private async Task<IntrastatProductProfileDto> HandleCoreAsync(SaveIntrastatProductProfileCommand request, CancellationToken cancellationToken)
    {
        var product = await store.RequireProductAsync(request.ProductId, cancellationToken).ConfigureAwait(false);
        var profile = await store.FindAsync(product.Id, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            profile = new IntrastatProductProfile { ProductId = product.Id };
            Apply(profile, request);
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            Apply(profile, request);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(profile, product.Name);
    }
}
