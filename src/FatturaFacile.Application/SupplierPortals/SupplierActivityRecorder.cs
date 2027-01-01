// <copyright file="SupplierActivityRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Adds entries to the activity log; the caller saves them.</summary>
/// <param name="logs">The log.</param>
/// <param name="currentUser">The acting buyer.</param>
public sealed class SupplierActivityRecorder(IRepository<SupplierActivityLog> logs, ICurrentUserService currentUser)
{
    /// <summary>Records an action of a buyer.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="action">The action code.</param>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task BuyerAsync(Guid supplierId, string action, string subjectType, Guid subjectId, CancellationToken cancellationToken) =>
        logs.AddAsync(
            new SupplierActivityLog { SupplierId = supplierId, ActorType = "buyer", ActorId = currentUser.UserId, Action = action, SubjectType = subjectType, SubjectId = subjectId },
            cancellationToken);

    /// <summary>Records an action of a supplier.</summary>
    /// <param name="identity">The supplier session.</param>
    /// <param name="action">The action code.</param>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="client">The request origin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SupplierAsync(SupplierPortalIdentity identity, string action, string subjectType, Guid subjectId, SupplierPortalClient? client, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(identity);
        var agent = client?.UserAgent;
        var log = new SupplierActivityLog
        {
            SupplierId = identity.Supplier.Id,
            ActorType = "supplier",
            ActorId = identity.User?.Id,
            Action = action,
            SubjectType = subjectType,
            SubjectId = subjectId,
            IpAddress = client?.IpAddress,
            UserAgent = agent is { Length: > 500 } ? agent[..500] : agent,
        };
        return logs.AddAsync(log, cancellationToken);
    }
}
