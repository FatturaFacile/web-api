// <copyright file="SignContractSignatureRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="SignContractSignatureRequestCommand"/> (Laravel "SignatureService::sign"): the request must be sent and in
/// time, the token must belong to a signer who has not signed, and in a sequential request the signers before must have signed.
/// </summary>
/// <param name="workflow">The signature workflow.</param>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignContractSignatureRequestCommandHandler(
    ContractSignatureWorkflow workflow,
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers,
    IUnitOfWork unitOfWork) : IRequestHandler<SignContractSignatureRequestCommand, ContractSignatureRequestDto>
{
    /// <inheritdoc/>
    public Task<ContractSignatureRequestDto> Handle(SignContractSignatureRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractSignatureRequestDto> HandleCoreAsync(SignContractSignatureRequestCommand command, CancellationToken cancellationToken)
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

        var inOrder = string.Equals(request.OrderMode, ContractSignatureOrderModes.Sequential, StringComparison.Ordinal);
        if (inOrder && people.Any(other => other.Position < signer.Position && !string.Equals(other.Status, ContractSigner.SignedStatus, StringComparison.Ordinal)))
        {
            throw ContractAuthoringErrors.SignatureSignInOrder();
        }

        var at = await workflow.NowAsync(cancellationToken).ConfigureAwait(false);
        signer.Sign(at, ContractSigningTokens.SignatureHash(request.DocumentHash, signer.Id, at));
        signers.Update(signer);
        var details = new Dictionary<string, string?>(StringComparer.Ordinal) { ["ip"] = command.ClientIp, ["document_hash"] = request.DocumentHash };
        await workflow.RecordAsync(request, signer, ContractSignatureEvent.SignedEvent, details, cancellationToken).ConfigureAwait(false);
        if (people.All(person => string.Equals(person.Status, ContractSigner.SignedStatus, StringComparison.Ordinal)))
        {
            request.Complete(at);
            requests.Update(request);
            await workflow.RecordAsync(request, signer: null, ContractSignatureEvent.CompletedEvent, metadata: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentSignatureRequest(request, people, events: null);
    }
}
