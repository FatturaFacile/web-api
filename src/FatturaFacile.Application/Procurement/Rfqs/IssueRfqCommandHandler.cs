// <copyright file="IssueRfqCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="IssueRfqCommand"/> (Laravel "RfqService::issue").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="invitations">The invitation repository.</param>
public sealed class IssueRfqCommandHandler(
    RfqWorkspace workspace,
    IRepository<RfqInvitation> invitations)
    : IRequestHandler<IssueRfqCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(IssueRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(IssueRfqCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!StatusMatch.Is(rfq.Status, RfqStatuses.Draft))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} does not allow this operation.");
        }

        rfq.Issue(workspace.Today);
        workspace.Update(rfq);
        foreach (var invitation in await invitations.ListAsync(i => i.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false))
        {
            invitation.MarkInvited(workspace.UtcNow);
            invitations.Update(invitation);
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = RfqStatuses.Issued };
        await workspace.RecordAsync(rfq, "issued", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Detail, cancellationToken).ConfigureAwait(false);
    }
}
