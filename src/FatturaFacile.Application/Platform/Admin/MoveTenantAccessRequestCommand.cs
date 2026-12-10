// <copyright file="MoveTenantAccessRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Approves an access request by giving the requester access to an existing company instead of the requested one.
/// </summary>
/// <param name="RequestId">The request.</param>
/// <param name="TenantId">The company the requester joins.</param>
public sealed record MoveTenantAccessRequestCommand(Guid RequestId, Guid? TenantId) : ICommand<TenantAccessRequestDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the role of the requester, "member" when absent.
    /// </summary>
    public string? Role { get; init; }
}
