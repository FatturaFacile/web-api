// <copyright file="InvoiceMatchResolution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// An action taken to resolve a blocked invoice (table "invoice_match_resolutions").
/// </summary>
/// <param name="runId">The matching run.</param>
/// <param name="passiveInvoiceId">The supplier invoice.</param>
/// <param name="action">The action (see <see cref="MatchResolutionActions"/>).</param>
/// <param name="resolvedAt">When the action was taken.</param>
public sealed class InvoiceMatchResolution(Guid runId, Guid passiveInvoiceId, string action, DateTime resolvedAt)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the matching run.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the supplier invoice.
    /// </summary>
    public Guid PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets the action (see <see cref="MatchResolutionActions"/>).
    /// </summary>
    public string Action { get; } = CatalogText.Required(action, 30, nameof(action));

    /// <summary>
    /// Gets the status of the run before the action.
    /// </summary>
    public string? FromStatus { get; private set; }

    /// <summary>
    /// Gets the status of the run after the action.
    /// </summary>
    public string? ToStatus { get; private set; }

    /// <summary>
    /// Gets the reason given.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets who took the action.
    /// </summary>
    public Guid? ActorId { get; private set; }

    /// <summary>
    /// Gets the context of the action as a JSON object.
    /// </summary>
    public string? Context { get; private set; }

    /// <summary>
    /// Gets when the action was taken.
    /// </summary>
    public DateTime ResolvedAt { get; } = resolvedAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes the transition the action made.
    /// </summary>
    /// <param name="fromStatus">The status before.</param>
    /// <param name="toStatus">The status after.</param>
    /// <param name="reason">The reason given.</param>
    /// <param name="actorId">Who took the action.</param>
    /// <param name="context">The context as a JSON object.</param>
    public void Describe(string fromStatus, string toStatus, string? reason, Guid? actorId, string? context)
    {
        FromStatus = CatalogText.Optional(fromStatus, 30, nameof(fromStatus));
        ToStatus = CatalogText.Optional(toStatus, 30, nameof(toStatus));
        Reason = CatalogText.Optional(reason, ReasonMaxLength, nameof(reason));
        ActorId = actorId;
        Context = context;
    }
}
