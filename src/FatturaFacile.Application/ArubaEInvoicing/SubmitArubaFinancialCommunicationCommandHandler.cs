// <copyright file="SubmitArubaFinancialCommunicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="SubmitArubaFinancialCommunicationCommand"/>: the file is kept with the communication and sent to Aruba. The state
/// is read again by the refresh route.
/// </summary>
/// <param name="communications">The financial communications.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="storage">The file storage.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitArubaFinancialCommunicationCommandHandler(
    IRepository<ArubaFinancialCommunication> communications,
    IArubaGateway gateway,
    ArubaFileStorage storage,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitArubaFinancialCommunicationCommand, ArubaFinancialCommunicationDto>
{
    /// <inheritdoc/>
    public Task<ArubaFinancialCommunicationDto> Handle(SubmitArubaFinancialCommunicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaFinancialCommunicationDto> HandleCoreAsync(SubmitArubaFinancialCommunicationCommand request, CancellationToken cancellationToken)
    {
        var content = request.Content!.Value;
        var name = request.FileName!;
        var fileName = Path.GetFileName(name);
        var receipt = await gateway
            .SubmitFinancialCommunicationAsync(new ArubaFinancialRequest(request.ComunicationType!, fileName, content, request.ArubaUserId), cancellationToken)
            .ConfigureAwait(false);
        var now = clock.UtcNow;
        var communication = new ArubaFinancialCommunication
        {
            ComunicationType = request.ComunicationType!,
            RequestId = receipt.RequestId,
            FileName = fileName,
            FileId = receipt.FileId,
            Status = ArubaFinancialCommunicationStatuses.Submitted,
            SubmittedAt = now,
            LastCheckedAt = now,
        };
        communication.SourcePath = await storage.SaveAsync("financial-communications", $"{communication.Id:N}.dat", content, cancellationToken).ConfigureAwait(false);
        await communications.AddAsync(communication, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ArubaFinancialCommunicationDto>(communication);
    }
}
