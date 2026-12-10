// <copyright file="UnavailableMobileApprovalGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;

namespace FatturaFacile.Infrastructure.Mobile;

/// <summary>
/// The default <see cref="IMobileApprovalGateway"/> until the approval workflow engine is migrated: no step is pending and every
/// step is unknown, so the inbox is empty and a decision is a 404.
/// </summary>
public sealed class UnavailableMobileApprovalGateway : IMobileApprovalGateway
{
    /// <inheritdoc/>
    public Task<MobileApprovalPage> ListPendingAsync(Guid userId, IReadOnlyCollection<string> roles, int page, int perPage, CancellationToken cancellationToken) =>
        Task.FromResult(new MobileApprovalPage([], 0));

    /// <inheritdoc/>
    public Task<int> CountPendingAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken) => Task.FromResult(0);

    /// <inheritdoc/>
    public Task<MobileApprovalOutcome?> DecideAsync(MobileApprovalDecision request, CancellationToken cancellationToken) =>
        Task.FromResult<MobileApprovalOutcome?>(null);
}
