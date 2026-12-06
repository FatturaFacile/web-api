// <copyright file="OneClickRequisitionActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="OneClickRequisitionActionCommand"/> (Laravel "Mod006ApprovalWorkflowAdapter::validateAndDecideByToken").
/// Laravel signs a token per approver and per action when a requisition is submitted and stores its hash in the workflow token
/// table; the signed tokens, the workflow engine and the mail and push transports are not ported, so no token is ever issued
/// and every token is refused like an unknown one (422 on the field "token").
/// </summary>
public sealed class OneClickRequisitionActionCommandHandler : IRequestHandler<OneClickRequisitionActionCommand, RequisitionDto>
{
    /// <summary>
    /// The message of the refusal.
    /// </summary>
    public const string InvalidTokenMessage = "This approval link is invalid or has expired.";

    /// <inheritdoc/>
    public Task<RequisitionDto> Handle(OneClickRequisitionActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromException<RequisitionDto>(ProcurementErrors.RuleViolation("token", InvalidTokenMessage));
    }
}
