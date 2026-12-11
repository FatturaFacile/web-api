// <copyright file="WarrantyClaimPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Returns.Claims;
using FluentValidation;

namespace FatturaFacile.Api.Returns;

/// <summary>
/// Reads the JSON bodies of the warranty claim endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class WarrantyClaimPayload
{
    /// <summary>Reads the body of a new warranty claim.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWarrantyClaimCommand> NewAsync(JsonElement body, IValidator<CreateWarrantyClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWarrantyClaimCommand
        {
            WarrantyId = reader.ReadGuid(body, "warranty_id"),
            RmaId = reader.ReadGuid(body, "rma_id"),
            ClaimDate = reader.ReadDateOnly(body, "claim_date"),
            Description = reader.ReadString(body, "description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the acceptance of a warranty claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AcceptWarrantyClaimCommand> AcceptAsync(Guid id, JsonElement body, IValidator<AcceptWarrantyClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AcceptWarrantyClaimCommand
        {
            Id = id,
            Notes = reader.ReadString(body, "notes"),
            OverrideValidity = reader.ReadBoolean(body, "override_validity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the refusal of a warranty claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectWarrantyClaimCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectWarrantyClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectWarrantyClaimCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
