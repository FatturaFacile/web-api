// <copyright file="ApproveTenantAccessRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Approves an access request: the requester joins the requested company, which is created when it does not exist.
/// </summary>
/// <param name="RequestId">The request.</param>
public sealed record ApproveTenantAccessRequestCommand(Guid RequestId) : ICommand<TenantAccessRequestDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the role of the requester: "owner" in a company created by the approval, "member" otherwise.
    /// </summary>
    public string? Role { get; init; }

    /// <summary>
    /// Gets the company the request was sent for; it is prohibited in this operation and only read to report it.
    /// </summary>
    public Optional<Guid?> TenantId { get; init; }
}
