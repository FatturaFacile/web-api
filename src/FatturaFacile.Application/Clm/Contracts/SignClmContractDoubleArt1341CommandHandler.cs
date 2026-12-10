// <copyright file="SignClmContractDoubleArt1341CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="SignClmContractDoubleArt1341Command"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="clauses">The contract clauses.</param>
/// <param name="workflows">The signature workflows.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignClmContractDoubleArt1341CommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmContractClause> clauses,
    IRepository<ClmSignatureWorkflow> workflows,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<SignClmContractDoubleArt1341Command, ClmSignatureWorkflowDto>
{
    private const string DefaultAcknowledgment = "Specific written approval pursuant to Art. 1341-1342 of the Italian Civil Code.";

    /// <inheritdoc/>
    public Task<ClmSignatureWorkflowDto> Handle(SignClmContractDoubleArt1341Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmSignatureWorkflowDto> HandleCoreAsync(SignClmContractDoubleArt1341Command command, CancellationToken cancellationToken)
    {
        if (command.AcknowledgmentConfirmed != true)
        {
            throw ClmErrors.ConfirmationRequired();
        }

        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var workflow = (await workflows.ListAsync(w => w.ContractId == contract.Id, cancellationToken).ConfigureAwait(false))
            .Where(w => w.IsOpen)
            .OrderByDescending(w => w.CreatedAt)
            .FirstOrDefault() ?? throw ClmErrors.SignatureWorkflowMissing();
        if (!workflow.RequiresDoubleSignatureArt1341)
        {
            throw ClmErrors.DoubleSignatureNotRequired();
        }

        if (workflow.PrimarySignatureSignedAt is null)
        {
            throw ClmErrors.PrimarySignatureRequired();
        }

        var onerous = (await clauses.ListAsync(c => c.ContractId == contract.Id && c.IsOnerousArt1341, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.SortOrder)
            .ToList();
        var acknowledged = command.AcknowledgedClauseIds ?? [];
        if (onerous.Exists(c => !acknowledged.Contains(c.Id)))
        {
            throw ClmErrors.AllOnerousClausesRequired();
        }

        var signedAt = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        var signer = string.IsNullOrWhiteSpace(command.SignerName) ? workflow.SignerName : command.SignerName.Trim();
        var text = string.IsNullOrWhiteSpace(command.AcknowledgmentText) ? DefaultAcknowledgment : command.AcknowledgmentText.Trim();
        workflow.RecordDouble(signedAt, ClmSignatureHashes.SecondSignature(contract.Id, signer, onerous.Select(c => c.Id), signedAt), text);
        foreach (var clause in onerous)
        {
            clause.Acknowledge(signedAt, signer);
            clauses.Update(clause);
        }

        contract.RecordDoubleSignature(signedAt);
        workflows.Update(workflow);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentWorkflow(workflow);
    }
}
