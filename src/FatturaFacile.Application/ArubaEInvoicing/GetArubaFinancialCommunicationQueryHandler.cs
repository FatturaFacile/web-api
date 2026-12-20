// <copyright file="GetArubaFinancialCommunicationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaFinancialCommunicationQuery"/>.</summary>
/// <param name="communications">The financial communications.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetArubaFinancialCommunicationQueryHandler(IRepository<ArubaFinancialCommunication> communications, IMapper mapper)
    : IRequestHandler<GetArubaFinancialCommunicationQuery, ArubaFinancialCommunicationDto>
{
    /// <inheritdoc/>
    public Task<ArubaFinancialCommunicationDto> Handle(GetArubaFinancialCommunicationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaFinancialCommunicationDto> HandleCoreAsync(GetArubaFinancialCommunicationQuery request, CancellationToken cancellationToken)
    {
        var communication = await communications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.FinancialCommunicationNotFound();
        return mapper.Map<ArubaFinancialCommunicationDto>(communication);
    }
}
