// <copyright file="QualityComplaintPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Complaints;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the complaint requests.</summary>
public static class QualityComplaintPayload
{
    /// <summary>Reads the body of a registration.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateComplaintCommand> CreationAsync(JsonElement body, IValidator<CreateComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateComplaintCommand
        {
            CustomerName = reader.ReadString(body, "customer_name"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            ReceivedAt = reader.ReadDateOnly(body, "received_at"),
            Channel = reader.ReadString(body, "channel"),
            Reference = reader.ReadString(body, "reference"),
            ProductDescription = reader.ReadString(body, "product_description"),
            Description = reader.ReadString(body, "description"),
            Severity = reader.ReadString(body, "severity"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateComplaintCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateComplaintCommand
        {
            Id = id,
            CustomerName = reader.ReadString(body, "customer_name"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            ReceivedAt = reader.ReadDateOnly(body, "received_at"),
            Channel = reader.ReadString(body, "channel"),
            Reference = reader.ReadString(body, "reference"),
            ProductDescription = reader.ReadString(body, "product_description"),
            Description = reader.ReadString(body, "description"),
            Severity = reader.ReadString(body, "severity"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the start of an investigation.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<InvestigateComplaintCommand> InvestigationAsync(Guid id, JsonElement body, IValidator<InvestigateComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new InvestigateComplaintCommand { Id = id, OwnerId = reader.ReadGuid(body, "owner_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a root cause.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordComplaintRootCauseCommand> RootCauseAsync(Guid id, JsonElement body, IValidator<RecordComplaintRootCauseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordComplaintRootCauseCommand { Id = id, RootCause = reader.ReadString(body, "root_cause") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a link.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LinkComplaintCommand> LinkAsync(Guid id, JsonElement body, IValidator<LinkComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LinkComplaintCommand
        {
            Id = id,
            NonconformityId = reader.ReadGuid(body, "nonconformity_id"),
            CapaActionId = reader.ReadGuid(body, "capa_action_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a reply.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReplyComplaintCommand> ReplyAsync(Guid id, JsonElement body, IValidator<ReplyComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReplyComplaintCommand { Id = id, ReplyText = reader.ReadString(body, "reply_text") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a rejection.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectComplaintCommand> RejectionAsync(Guid id, JsonElement body, IValidator<RejectComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectComplaintCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a closure.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseComplaintCommand> ClosureAsync(Guid id, JsonElement body, IValidator<CloseComplaintCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseComplaintCommand { Id = id, ClosureNotes = reader.ReadString(body, "closure_notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
