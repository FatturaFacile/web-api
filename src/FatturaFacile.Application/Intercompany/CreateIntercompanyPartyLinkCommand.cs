// <copyright file="CreateIntercompanyPartyLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Adds a party link to a group.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record CreateIntercompanyPartyLinkCommand(Guid GroupId) : IRequest<IntercompanyPartyLinkDto>
{
    /// <summary>Gets the entity holding the contact.</summary>
    public Guid? EntityTenantId { get; init; }

    /// <summary>Gets the entity the contact stands for.</summary>
    public Guid? CounterpartyTenantId { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the role.</summary>
    public string? Role { get; init; }
}
