// <copyright file="IMobileApprovalGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The window of the mobile app on the approval workflow engine (Laravel "Modules\Workflow": "WorkflowInstanceStep" and
/// "RecordDecisionAction"). The engine is migrated by the workflow slices; until then the default adapter reports no steps.
/// </summary>
public interface IMobileApprovalGateway
{
    /// <summary>Lists the pending steps assigned to a user or to one of their roles, ordered by due date.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="roles">The roles of the user in the company.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of steps.</returns>
    public Task<MobileApprovalPage> ListPendingAsync(Guid userId, IReadOnlyCollection<string> roles, int page, int perPage, CancellationToken cancellationToken);

    /// <summary>Counts the pending steps assigned to a user or to one of their roles.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="roles">The roles of the user in the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of steps.</returns>
    public Task<int> CountPendingAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken);

    /// <summary>Records the decision of a user on a step.</summary>
    /// <param name="request">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The step after the decision, or <see langword="null"/> when the step does not exist in the company.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user may not decide the step.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The step cannot be decided in its current state.</exception>
    public Task<MobileApprovalOutcome?> DecideAsync(MobileApprovalDecision request, CancellationToken cancellationToken);
}
