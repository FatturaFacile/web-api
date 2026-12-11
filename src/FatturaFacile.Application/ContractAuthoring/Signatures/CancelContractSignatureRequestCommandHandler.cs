// <copyright file="CancelContractSignatureRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="CancelContractSignatureRequestCommand"/> (Laravel "SignatureService::cancel"). The built-in provider has
/// nothing to cancel on its side.
/// </summary>
/// <param name="workflow">The signature workflow.</param>
/// <param name="requests">The signature requests.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelContractSignatureRequestCommandHandler(
    ContractSignatureWorkflow workflow,
    IRepository<ContractSignatureRequest> requests,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelContractSignatureRequestCommand, ContractSignatureRequestDto>
{
    /// <inheritdoc/>
    public Task<ContractSignatureRequestDto> Handle(CancelContractSignatureRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractSignatureRequestDto> HandleCoreAsync(CancelContractSignatureRequestCommand command, CancellationToken cancellationToken)
    {
        var request = await workflow.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!request.IsOpen)
        {
            throw ContractAuthoringErrors.SignatureOnlyOpenCancel();
        }

        var people = await workflow.SignersAsync(request, cancellationToken).ConfigureAwait(false);
        request.Cancel();
        requests.Update(request);
        await workflow.RecordAsync(request, signer: null, ContractSignatureEvent.CancelledEvent, metadata: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentSignatureRequest(request, people, events: null);
    }
}
