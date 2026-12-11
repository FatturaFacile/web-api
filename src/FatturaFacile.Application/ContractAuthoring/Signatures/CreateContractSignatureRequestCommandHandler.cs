// <copyright file="CreateContractSignatureRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Handles <see cref="CreateContractSignatureRequestCommand"/> (Laravel "SignatureService::create"): the text must belong to the
/// contract and have no request that is still running. The numbering of the signers has no transaction lock.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="versions">The document versions.</param>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
/// <param name="events">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractSignatureRequestCommandHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractDocumentVersion> versions,
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers,
    IRepository<ContractSignatureEvent> events,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateContractSignatureRequestCommand, ContractSignatureRequestDto>
{
    /// <inheritdoc/>
    public Task<ContractSignatureRequestDto> Handle(CreateContractSignatureRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractSignatureRequestDto> HandleCoreAsync(CreateContractSignatureRequestCommand command, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var provider = command.Provider ?? ContractSignatureRequest.InternalProvider;
        if (!ContractSignatureProviders.Names.Contains(provider, StringComparer.Ordinal))
        {
            throw ContractAuthoringErrors.SignatureProviderUnknown();
        }

        var versionId = command.DocumentVersionId!.Value;
        var version = await versions.GetByIdAsync(versionId, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.VersionNotFound();
        if (!string.Equals(version.ContractKind, command.Kind, StringComparison.Ordinal) || version.ContractId != command.ContractId)
        {
            throw ContractAuthoringErrors.SignatureVersionMismatch();
        }

        if (await requests.AnyAsync(r => r.DocumentVersionId == versionId && (r.Status == ContractSignatureStatuses.Draft || r.Status == ContractSignatureStatuses.Sent), cancellationToken).ConfigureAwait(false))
        {
            throw ContractAuthoringErrors.SignaturePendingExists();
        }

        var created = new ContractSignatureRequest(command.Kind, command.ContractId, versionId, provider, command.OrderMode ?? ContractSignatureOrderModes.Sequential, version.BodyHash, command.ExpiresOn);
        await requests.AddAsync(created, cancellationToken).ConfigureAwait(false);
        var people = new List<ContractSigner>();
        foreach (var (input, index) in command.Signers!.Select((input, index) => (input, index)))
        {
            var signer = new ContractSigner(created.Id, input.Name!, input.Email!, index + 1);
            people.Add(signer);
            await signers.AddAsync(signer, cancellationToken).ConfigureAwait(false);
        }

        var entry = new ContractSignatureEvent(created.Id, signerId: null, ContractSignatureEvent.CreatedEvent, currentUser.UserId, metadata: null);
        await events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentSignatureRequest(created, people, events: null);
    }
}
