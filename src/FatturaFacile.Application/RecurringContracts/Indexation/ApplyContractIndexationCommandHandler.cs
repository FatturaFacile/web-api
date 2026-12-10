// <copyright file="ApplyContractIndexationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Indexation;

/// <summary>
/// Handles <see cref="ApplyContractIndexationCommand"/>.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="rates">The published rates.</param>
/// <param name="service">The indexation service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyContractIndexationCommandHandler(
    RecurringContractCatalogue catalogue,
    IRepository<PriceIndexRate> rates,
    ContractIndexationService service,
    IUnitOfWork unitOfWork) : IRequestHandler<ApplyContractIndexationCommand, IndexationLogDto>
{
    /// <inheritdoc/>
    public Task<IndexationLogDto> Handle(ApplyContractIndexationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndexationLogDto> HandleCoreAsync(ApplyContractIndexationCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var rateId = command.PriceIndexRateId.Value!.Value;
        var rate = await rates.GetByIdAsync(rateId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PriceIndexRate), rateId);
        var log = await service.ApplyAsync(contract, rate, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecurringContractPresenter.PresentLog(log);
    }
}
