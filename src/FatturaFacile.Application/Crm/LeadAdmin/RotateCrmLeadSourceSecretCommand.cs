// <copyright file="RotateCrmLeadSourceSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Replaces the credentials of a lead source.</summary>
public sealed record RotateCrmLeadSourceSecretCommand : ICommand<CrmLeadSourceDetailDto>
{
    /// <summary>Gets the source.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the credential replaced: "both" (default), "webhook_secret" or "api_key".</summary>
    public string? Rotate { get; init; }
}
