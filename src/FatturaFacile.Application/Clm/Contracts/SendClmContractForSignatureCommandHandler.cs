// <copyright file="SendClmContractForSignatureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="SendClmContractForSignatureCommand"/>: only a draft or a contract in negotiation can be sent. The
/// second signature of Articles 1341 and 1342 is needed as soon as one clause is onerous. No e-signature provider is called
/// (the contract-authoring signature module is separate), so the workflow has no envelope.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="clauses">The contract clauses.</param>
/// <param name="versions">The versions.</param>
/// <param name="workflows">The signature workflows.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendClmContractForSignatureCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmContractClause> clauses,
    IRepository<ClmContractVersion> versions,
    IRepository<ClmSignatureWorkflow> workflows,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<SendClmContractForSignatureCommand, ClmSignatureWorkflowDto>
{
    /// <inheritdoc/>
    public Task<ClmSignatureWorkflowDto> Handle(SendClmContractForSignatureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmSignatureWorkflowDto> HandleCoreAsync(SendClmContractForSignatureCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!ClmContractStatuses.CanBeSentForSignature(contract.Status))
        {
            throw ClmErrors.InvalidStatusForSignature();
        }

        var jurisdiction = command.Jurisdiction ?? ClmGoverningLaws.SignatureJurisdiction(contract.GoverningLaw);
        var onerous = (await clauses.ListAsync(c => c.ContractId == contract.Id && c.IsOnerousArt1341, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.SortOrder)
            .ToList();
        var requiresDouble = contract.RequiresDoubleSignatureArt1341 || onerous.Count > 0;
        var latest = (await versions.ListAsync(v => v.ContractId == contract.Id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault();
        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        var workflow = new ClmSignatureWorkflow(contract.Id, new ClmSignatureRequest(
            latest?.Id,
            EnvelopeId: null,
            contract.GoverningLaw,
            jurisdiction,
            requiresDouble,
            ClmJson.Serialize(onerous.ConvertAll(c => c.Id)),
            ClmJson.Serialize(onerous.ConvertAll(c => new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = c.Id, ["code"] = c.ClauseCode, ["title"] = c.Title })),
            command.SignerName!,
            command.SignerEmail!,
            now));
        await workflows.AddAsync(workflow, cancellationToken).ConfigureAwait(false);
        contract.SendForSignature(requiresDouble, envelopeId: null);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentWorkflow(workflow);
    }
}
