// <copyright file="CreateRmaAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Opens a return request ("POST /api/v1/rma-engine/rmas", Laravel "CreateRmaRequestCommand").
/// </summary>
public sealed record CreateRmaAuthorizationCommand : ICommand<RmaAuthorizationDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the channel the request came from.</summary>
    public Optional<string?> ReturnChannel { get; init; }

    /// <summary>Gets the kind of the source document: "invoice" or "sales_order".</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the source document.</summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>Gets the legal entity whose policy applies.</summary>
    public Optional<Guid?> LegalEntityId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets a value indicating whether an approver accepts the return after its window.</summary>
    public Optional<bool?> OverrideWindow { get; init; }

    /// <summary>Gets the lines to return.</summary>
    public Optional<IReadOnlyList<RmaAuthorizationLineInput>?> Lines { get; init; }
}
