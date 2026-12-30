// <copyright file="DmsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.DocumentManagement;

/// <summary>Reads the bodies of the document manager endpoints.</summary>
public static class DmsPayload
{
    /// <summary>Reads the body of <see cref="UpdateAiSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateAiSettingsCommand> AiSettingsAsync(JsonElement body, IValidator<UpdateAiSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateAiSettingsCommand(reader.ReadBoolean(body, "external_providers_enabled").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="DecideApprovalCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="approve">True to approve, false to reject.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DecideApprovalCommand> DecideAsync(Guid id, bool approve, JsonElement body, IValidator<DecideApprovalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideApprovalCommand(id, approve, reader.ReadString(body, "comment").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateApprovalTemplateCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateApprovalTemplateCommand> CreateTemplateAsync(JsonElement body, IValidator<CreateApprovalTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateApprovalTemplateCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "document_type").Value,
            reader.ReadBoolean(body, "is_active").Value,
            ReadSteps(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateApprovalTemplateCommand"/>.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateApprovalTemplateCommand> UpdateTemplateAsync(Guid id, JsonElement body, IValidator<UpdateApprovalTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var name = reader.ReadString(body, "name");

        // The reader turns a blank text into null, which would keep the stored name: a blank one is refused instead
        if (name is { HasValue: true, Value: null } && body.GetProperty("name").ValueKind == JsonValueKind.String)
        {
            name = new Optional<string?>(string.Empty);
        }

        var command = new UpdateApprovalTemplateCommand(
            id,
            name,
            reader.ReadString(body, "document_type"),
            reader.ReadBoolean(body, "is_active").Value,
            ReadSteps(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RestoreDocumentVersionCommand"/>.</summary>
    /// <param name="id">The document.</param>
    /// <param name="versionId">The version to restore.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RestoreDocumentVersionCommand> RestoreVersionAsync(Guid id, Guid versionId, JsonElement body, IValidator<RestoreDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RestoreDocumentVersionCommand(id, versionId, reader.ReadString(body, "comment").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ConfirmExtractionCommand"/>.</summary>
    /// <param name="id">The extraction.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmExtractionCommand> ConfirmExtractionAsync(Guid id, JsonElement body, IValidator<ConfirmExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmExtractionCommand(id, reader.ReadStringMap(body, "fields").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateFolderCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateFolderCommand> CreateFolderAsync(JsonElement body, IValidator<CreateFolderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateFolderCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadGuid(body, "parent_id").Value,
            reader.ReadStringList(body, "access_roles").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateFolderCommand"/>.</summary>
    /// <param name="id">The folder.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateFolderCommand> UpdateFolderAsync(Guid id, JsonElement body, IValidator<UpdateFolderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateFolderCommand(
            id,
            reader.ReadString(body, "name").Value,
            reader.ReadGuid(body, "parent_id"),
            reader.ReadStringList(body, "access_roles"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<DmsApprovalStepInput>? ReadSteps(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "steps").Value?.Select((item, index) =>
        {
            var path = $"steps.{index.ToString(CultureInfo.InvariantCulture)}";
            return new DmsApprovalStepInput(
                reader.ReadString(item, "name", $"{path}.name").Value,
                reader.ReadString(item, "approver_type", $"{path}.approver_type").Value,
                reader.ReadGuid(item, "approver_user_id", $"{path}.approver_user_id").Value,
                reader.ReadString(item, "approver_role", $"{path}.approver_role").Value);
        }).ToList();
}
