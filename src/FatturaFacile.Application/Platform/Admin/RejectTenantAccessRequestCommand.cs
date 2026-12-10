// <copyright file="RejectTenantAccessRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Rejects an access request.
/// </summary>
/// <param name="RequestId">The request.</param>
public sealed record RejectTenantAccessRequestCommand(Guid RequestId) : ICommand<TenantAccessRequestDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the optional reason (at most 500 characters).
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Gets the role field, validated like in the other decisions and ignored.
    /// </summary>
    public string? Role { get; init; }

    /// <summary>
    /// Gets the company the request was sent for; it is prohibited in this operation and only read to report it.
    /// </summary>
    public Optional<Guid?> TenantId { get; init; }
}
