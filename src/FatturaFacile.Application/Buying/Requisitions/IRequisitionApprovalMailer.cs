// <copyright file="IRequisitionApprovalMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Delivers the approval requests of the requisitions by email.
/// </summary>
public interface IRequisitionApprovalMailer
{
    /// <summary>
    /// Sends an approval request.
    /// </summary>
    /// <param name="mail">The mail.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the mail was handed over.</returns>
    public Task SendAsync(RequisitionApprovalMail mail, CancellationToken cancellationToken);
}
