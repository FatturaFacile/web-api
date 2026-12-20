// <copyright file="GetArubaFinancialCommunicationProofQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaFinancialCommunicationProofQuery"/>: the proof is read from Aruba once and kept.</summary>
/// <param name="communications">The financial communications.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="storage">The file storage.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetArubaFinancialCommunicationProofQueryHandler(
    IRepository<ArubaFinancialCommunication> communications,
    IArubaGateway gateway,
    ArubaFileStorage storage,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetArubaFinancialCommunicationProofQuery, ArubaFileDto>
{
    private const string ContentType = "application/pdf";

    /// <inheritdoc/>
    public Task<ArubaFileDto> Handle(GetArubaFinancialCommunicationProofQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaFileDto> HandleCoreAsync(GetArubaFinancialCommunicationProofQuery request, CancellationToken cancellationToken)
    {
        var communication = await communications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.FinancialCommunicationNotFound();
        var fileName = $"pdd-{communication.Id:N}.pdf";
        if (communication.PddPath is { } path && await storage.ReadAsync(path, cancellationToken).ConfigureAwait(false) is { } stored)
        {
            return new ArubaFileDto(stored, fileName, ContentType);
        }

        if (!communication.PddAvailable || string.IsNullOrEmpty(communication.RequestId))
        {
            throw ArubaErrors.ProofNotAvailable();
        }

        var fetched = await gateway.GetFinancialCommunicationProofAsync(communication.RequestId, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.ProofNotAvailable();
        communication.PddPath = await storage.SaveAsync("financial-communications", $"{communication.Id:N}-pdd.pdf", fetched, cancellationToken).ConfigureAwait(false);
        communications.Update(communication);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ArubaFileDto(fetched, fileName, ContentType);
    }
}
