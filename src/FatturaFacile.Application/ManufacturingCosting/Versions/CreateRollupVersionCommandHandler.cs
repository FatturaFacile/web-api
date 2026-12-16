// <copyright file="CreateRollupVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="CreateRollupVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="runner">The calculation.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateRollupVersionCommandHandler(IRepository<StandardCostRollupVersion> versions, RollupRunner runner, AccountingCurrency currency, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateRollupVersionCommand, RollupVersionDto>
{
    /// <inheritdoc/>
    public Task<RollupVersionDto> Handle(CreateRollupVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RollupVersionDto> HandleCoreAsync(CreateRollupVersionCommand request, CancellationToken cancellationToken)
    {
        var version = new StandardCostRollupVersion
        {
            Code = request.Code.Value!,
            CurrencyCode = request.CurrencyCode.Value?.ToUpperInvariant() ?? await currency.CodeAsync(cancellationToken).ConfigureAwait(false),
        };
        RollupVersionRules.Apply(version, request);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        await runner.RunAsync(version, ClmValidation.ParseUuids(request.ItemIds.Value), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RollupVersionDto>(version);
    }
}
