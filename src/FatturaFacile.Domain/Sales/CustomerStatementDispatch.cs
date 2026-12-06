// <copyright file="CustomerStatementDispatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The request to e-mail the account statement of a customer (table "customer_statement_dispatches"): it is queued and a
/// transport sends it later.
/// </summary>
/// <param name="customerId">The customer.</param>
/// <param name="periodFrom">The first day of the statement.</param>
/// <param name="periodTo">The last day of the statement.</param>
/// <param name="recipient">The e-mail address.</param>
/// <param name="locale">The language of the statement.</param>
public sealed class CustomerStatementDispatch(Guid customerId, DateOnly periodFrom, DateOnly periodTo, string recipient, string locale) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a request waiting for the transport.</summary>
    public const string StatusQueued = "queued";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the first day of the statement.
    /// </summary>
    public DateOnly PeriodFrom { get; } = periodFrom;

    /// <summary>
    /// Gets the last day of the statement.
    /// </summary>
    public DateOnly PeriodTo { get; } = periodTo;

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public string Recipient { get; } = recipient;

    /// <summary>
    /// Gets the language of the statement.
    /// </summary>
    public string Locale { get; } = locale;

    /// <summary>
    /// Gets the status of the request.
    /// </summary>
    public string Status { get; } = StatusQueued;

    /// <summary>
    /// Gets the error of a failed delivery.
    /// </summary>
    public string? Error { get; }

    /// <summary>
    /// Gets the user who requested the statement.
    /// </summary>
    public Guid? RequestedBy { get; private set; }

    /// <summary>
    /// Gets when the statement was sent.
    /// </summary>
    public DateTime? SentAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who requested the statement.
    /// </summary>
    /// <param name="requestedBy">The user.</param>
    public void RequestedByUser(Guid? requestedBy) => RequestedBy = requestedBy;
}
