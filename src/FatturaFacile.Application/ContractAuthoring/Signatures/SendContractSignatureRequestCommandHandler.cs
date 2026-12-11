// <copyright file="SendContractSignatureRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="SendContractSignatureRequestCommand"/> (Laravel "SignatureService::send"): only a draft is sent, the built-in
/// provider issues one token for each signer and the audit trail records the sending.
/// </summary>
/// <param name="workflow">The signature workflow.</param>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendContractSignatureRequestCommandHandler(
    ContractSignatureWorkflow workflow,
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers,
    IUnitOfWork unitOfWork) : IRequestHandler<SendContractSignatureRequestCommand, ContractSignatureSendResultDto>
{
    /// <inheritdoc/>
    public Task<ContractSignatureSendResultDto> Handle(SendContractSignatureRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractSignatureSendResultDto> HandleCoreAsync(SendContractSignatureRequestCommand command, CancellationToken cancellationToken)
    {
        var request = await workflow.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(request.Status, ContractSignatureStatuses.Draft, StringComparison.Ordinal))
        {
            throw ContractAuthoringErrors.SignatureOnlyDraftSend();
        }

        if (!ContractSignatureProviders.Names.Contains(request.Provider, StringComparer.Ordinal))
        {
            throw ContractAuthoringErrors.SignatureProviderUnknown();
        }

        var people = await workflow.SignersAsync(request, cancellationToken).ConfigureAwait(false);
        var tokens = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var signer in people)
        {
            var token = ContractSigningTokens.NewToken();
            tokens[signer.Id.ToString("D")] = token;
            signer.Notify(ContractSigningTokens.Hash(token));
            signers.Update(signer);
        }

        request.MarkSent("internal-" + request.Id.ToString("D"), await workflow.NowAsync(cancellationToken).ConfigureAwait(false));
        requests.Update(request);
        await workflow.RecordAsync(request, signer: null, ContractSignatureEvent.SentEvent, new Dictionary<string, string?>(StringComparer.Ordinal) { ["provider"] = request.Provider }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ContractSignatureSendResultDto(ContractAuthoringPresenter.PresentSignatureRequest(request, people, events: null), tokens);
    }
}
