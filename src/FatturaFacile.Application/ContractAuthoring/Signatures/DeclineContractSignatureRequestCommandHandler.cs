// <copyright file="DeclineContractSignatureRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="DeclineContractSignatureRequestCommand"/> (Laravel "SignatureService::decline"): the request must be sent and
/// in time and the token must belong to a signer who has not signed.
/// </summary>
/// <param name="workflow">The signature workflow.</param>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeclineContractSignatureRequestCommandHandler(
    ContractSignatureWorkflow workflow,
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers,
    IUnitOfWork unitOfWork) : IRequestHandler<DeclineContractSignatureRequestCommand, ContractSignatureRequestDto>
{
    /// <inheritdoc/>
    public Task<ContractSignatureRequestDto> Handle(DeclineContractSignatureRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractSignatureRequestDto> HandleCoreAsync(DeclineContractSignatureRequestCommand command, CancellationToken cancellationToken)
    {
        var request = await workflow.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await workflow.ExpireIfDueAsync(request, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(request.Status, ContractSignatureStatuses.Sent, StringComparison.Ordinal))
        {
            throw ContractAuthoringErrors.SignatureNotOpen();
        }

        var people = await workflow.SignersAsync(request, cancellationToken).ConfigureAwait(false);
        var signer = ContractSignatureWorkflow.SignerOf(people, command.Token!);
        if (string.Equals(signer.Status, ContractSigner.SignedStatus, StringComparison.Ordinal))
        {
            throw ContractAuthoringErrors.SignatureAlreadySigned();
        }

        signer.Decline(command.Reason!);
        signers.Update(signer);
        request.Decline();
        requests.Update(request);
        await workflow.RecordAsync(request, signer, ContractSignatureEvent.DeclinedEvent, new Dictionary<string, string?>(StringComparer.Ordinal) { ["reason"] = command.Reason }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentSignatureRequest(request, people, events: null);
    }
}
