// <copyright file="RefreshArubaFinancialCommunicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="RefreshArubaFinancialCommunicationCommand"/>: a communication that is settled is returned as it is.</summary>
/// <param name="communications">The financial communications.</param>
/// <param name="refresher">The refresher.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshArubaFinancialCommunicationCommandHandler(
    IRepository<ArubaFinancialCommunication> communications,
    ArubaFinancialCommunicationRefresher refresher,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshArubaFinancialCommunicationCommand, ArubaFinancialCommunicationDto>
{
    /// <inheritdoc/>
    public Task<ArubaFinancialCommunicationDto> Handle(RefreshArubaFinancialCommunicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaFinancialCommunicationDto> HandleCoreAsync(RefreshArubaFinancialCommunicationCommand request, CancellationToken cancellationToken)
    {
        var communication = await communications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.FinancialCommunicationNotFound();
        await refresher.RefreshAsync(communication, cancellationToken).ConfigureAwait(false);
        communications.Update(communication);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ArubaFinancialCommunicationDto>(communication);
    }
}
