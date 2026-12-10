// <copyright file="SignClmContractPrimaryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// Handles <see cref="SignClmContractPrimaryCommand"/>: the contract becomes active, unless the second signature of Articles
/// 1341 and 1342 is still due.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="workflows">The signature workflows.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignClmContractPrimaryCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmSignatureWorkflow> workflows,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<SignClmContractPrimaryCommand, ClmSignatureWorkflowDto>
{
    /// <inheritdoc/>
    public Task<ClmSignatureWorkflowDto> Handle(SignClmContractPrimaryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmSignatureWorkflowDto> HandleCoreAsync(SignClmContractPrimaryCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(contract.Status, ClmContractStatuses.PendingSignature, StringComparison.Ordinal))
        {
            throw ClmErrors.NotPendingSignature();
        }

        var workflow = (await workflows.ListAsync(w => w.ContractId == contract.Id, cancellationToken).ConfigureAwait(false))
            .Where(w => w.IsOpen)
            .OrderByDescending(w => w.CreatedAt)
            .FirstOrDefault() ?? throw ClmErrors.SignatureWorkflowMissing();
        if (workflow.PrimarySignatureSignedAt is not null)
        {
            throw ClmErrors.PrimaryAlreadySigned();
        }

        var signedAt = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        var signer = string.IsNullOrWhiteSpace(command.SignerName) ? workflow.SignerName : command.SignerName.Trim();
        workflow.RecordPrimary(signedAt, ClmSignatureHashes.Primary(contract.Id, signer, signedAt));
        contract.RecordPrimarySignature(signedAt, workflow.RequiresDoubleSignatureArt1341);
        workflows.Update(workflow);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentWorkflow(workflow);
    }
}
