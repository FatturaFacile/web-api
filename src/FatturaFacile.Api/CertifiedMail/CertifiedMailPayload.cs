// <copyright file="CertifiedMailPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CertifiedMail;
using FluentValidation;

namespace FatturaFacile.Api.CertifiedMail;

/// <summary>
/// Reads the request bodies of the certified mail module.
/// </summary>
public static class CertifiedMailPayload
{
    /// <summary>Reads a mailbox.</summary>
    /// <param name="id">The mailbox to change; null to add.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAccountCommand> AccountAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveAccountCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAccountCommand(
            id,
            reader.ReadString(body, "name"),
            reader.ReadString(body, "provider_type"),
            reader.ReadString(body, "preset"),
            reader.ReadString(body, "address"),
            reader.ReadString(body, "imap_host"),
            reader.ReadInt(body, "imap_port"),
            reader.ReadString(body, "imap_encryption"),
            reader.ReadString(body, "smtp_host"),
            reader.ReadInt(body, "smtp_port"),
            reader.ReadString(body, "smtp_encryption"),
            reader.ReadString(body, "username"),
            reader.ReadString(body, "password"),
            reader.ReadString(body, "api_base_url"),
            reader.ReadString(body, "api_key"),
            reader.ReadString(body, "organization_certificate"),
            reader.ReadBooleanMap(body, "compliance_flags"),
            reader.ReadInt(body, "polling_interval_minutes"),
            reader.ReadGuid(body, "default_assignee_user_id"),
            reader.ReadString(body, "default_assignee_role"),
            reader.ReadBoolean(body, "auto_archive"),
            reader.ReadBoolean(body, "is_active"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the resolution of a deadline.</summary>
    /// <param name="id">The deadline.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ResolveDeadlineCommand> ResolveAsync(
        Guid id,
        JsonElement body,
        IValidator<ResolveDeadlineCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolveDeadlineCommand(id, reader.ReadString(body, "resolution_note").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
