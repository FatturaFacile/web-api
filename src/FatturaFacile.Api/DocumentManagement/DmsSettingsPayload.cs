// <copyright file="DmsSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Api.DocumentManagement;

/// <summary>Reads the bodies of the tag, retention policy and storage requests of the document manager.</summary>
public static class DmsSettingsPayload
{
    /// <summary>Reads the body of <see cref="CreateTagCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTagCommand> CreateTagAsync(JsonElement body, IValidator<CreateTagCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTagCommand(reader.ReadString(body, "name").Value, reader.ReadString(body, "color").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateRetentionPolicyCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRetentionPolicyCommand> CreatePolicyAsync(JsonElement body, IValidator<CreateRetentionPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRetentionPolicyCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadInt(body, "retention_months").Value,
            reader.ReadString(body, "action").Value,
            reader.ReadBoolean(body, "is_active").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateRetentionPolicyCommand"/>.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRetentionPolicyCommand> UpdatePolicyAsync(Guid id, JsonElement body, IValidator<UpdateRetentionPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRetentionPolicyCommand(
            id,
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadInt(body, "retention_months").Value,
            reader.ReadString(body, "action").Value,
            reader.ReadBoolean(body, "is_active").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateStorageQuotaCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateStorageQuotaCommand> StorageQuotaAsync(JsonElement body, IValidator<UpdateStorageQuotaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateStorageQuotaCommand(reader.ReadDecimal(body, "quota_bytes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
