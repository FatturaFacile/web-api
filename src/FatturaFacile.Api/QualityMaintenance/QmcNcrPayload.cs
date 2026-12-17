// <copyright file="QmcNcrPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.QualityMaintenance.Ncrs;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the non-conformity requests.</summary>
public static class QmcNcrPayload
{
    /// <summary>Reads a new non-conformity.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateQmcNcrCommand> CreationAsync(JsonElement body, IValidator<CreateQmcNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Fields(reader, body, new CreateQmcNcrCommand()) with
        {
            Source = reader.ReadString(body, "source"),
            DetectedAt = reader.ReadDateOnly(body, "detected_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of the details.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateQmcNcrDetailsCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateQmcNcrDetailsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Fields(reader, body, new UpdateQmcNcrDetailsCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a containment.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<ContainQmcNcrCommand> ContainmentAsync(Guid id, JsonElement body, IValidator<ContainQmcNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ContainQmcNcrCommand
        {
            Id = id,
            Disposition = reader.ReadString(body, "disposition"),
            Action = reader.ReadString(body, "action"),
            QuantityAffected = reader.ReadDecimal(body, "quantity_affected"),
            QuantityDefective = reader.ReadDecimal(body, "quantity_defective"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an escalation to 8D.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<EscalateNcrToEightDCommand> EscalationAsync(Guid id, JsonElement body, IValidator<EscalateNcrToEightDCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = QmcEightDPayload.Header(reader, body, new EscalateNcrToEightDCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T Fields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : NcrFields => command with
        {
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Severity = reader.ReadString(body, "severity"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            RootCause = reader.ReadString(body, "root_cause"),
            ContainmentAction = reader.ReadString(body, "containment_action"),
            ExtendedStatus = reader.ReadString(body, "extended_status"),
            ProductId = reader.ReadGuid(body, "product_id"),
            LotNumber = reader.ReadString(body, "lot_number"),
            QuantityAffected = reader.ReadDecimal(body, "quantity_affected"),
            QuantityDefective = reader.ReadDecimal(body, "quantity_defective"),
            DefectCode = reader.ReadString(body, "defect_code"),
            ContainmentDisposition = reader.ReadString(body, "containment_disposition"),
            EstimatedCost = reader.ReadDecimal(body, "estimated_cost"),
            ActualCost = reader.ReadDecimal(body, "actual_cost"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
        };
}
