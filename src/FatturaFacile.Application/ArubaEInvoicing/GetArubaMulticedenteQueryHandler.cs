// <copyright file="GetArubaMulticedenteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaMulticedenteQuery"/>: a company is aligned with Aruba before it is shown, when the company has a configuration.</summary>
/// <param name="multicedenti">The companies of the account.</param>
/// <param name="store">The configuration store.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="synchronizer">Aligns the companies with Aruba.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetArubaMulticedenteQueryHandler(
    IRepository<ArubaMulticedente> multicedenti,
    ArubaConfigurationStore store,
    ArubaCredentialVault vault,
    ArubaMulticedentiSynchronizer synchronizer,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetArubaMulticedenteQuery, ArubaMulticedenteDto>
{
    /// <inheritdoc/>
    public Task<ArubaMulticedenteDto> Handle(GetArubaMulticedenteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaMulticedenteDto> HandleCoreAsync(GetArubaMulticedenteQuery request, CancellationToken cancellationToken)
    {
        var row = await multicedenti.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.MulticedenteNotFound();
        if (await store.FindAsync(cancellationToken).ConfigureAwait(false) is { } configuration)
        {
            await synchronizer.RefreshAsync(row, vault.AccountOf(configuration), cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<ArubaMulticedenteDto>(row);
    }
}
