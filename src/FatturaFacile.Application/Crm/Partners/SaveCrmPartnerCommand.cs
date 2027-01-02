// <copyright file="SaveCrmPartnerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Creates or changes a partner.</summary>
public sealed record SaveCrmPartnerCommand : ICommand<CrmPartnerDto>
{
    /// <summary>Gets the partner, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the type.</summary>
    public string? PartnerType { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the contact address.</summary>
    public Optional<string?> ContactEmail { get; init; }

    /// <summary>Gets when the partner joined.</summary>
    public Optional<DateOnly?> JoinedOn { get; init; }
}
