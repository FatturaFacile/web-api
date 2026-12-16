// <copyright file="PostEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Entries;

/// <summary>Handles <see cref="PostEntryCommand"/> (Laravel "FxContractService::postEntry").</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="entries">The accounting entries.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PostEntryCommandHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxAccountingEntry> entries,
    FxLedgerPoster poster,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<PostEntryCommand, EntryDto>
{
    /// <inheritdoc/>
    public Task<EntryDto> Handle(PostEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EntryDto> HandleCoreAsync(PostEntryCommand request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        var entry = await entries.GetByIdAsync(request.EntryId, cancellationToken).ConfigureAwait(false);
        if (entry is null || entry.ContractId != contract.Id)
        {
            throw FxHedgingErrors.EntryNotFound();
        }

        var posted = await poster.PostAsync(entry, cancellationToken).ConfigureAwait(false);
        entries.Update(posted);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<EntryDto>(posted);
    }
}
