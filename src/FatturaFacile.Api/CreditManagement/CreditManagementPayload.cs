// <copyright file="CreditManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CreditManagement.Scorecard;
using FatturaFacile.Application.CreditManagement.Scoring;
using FluentValidation;

namespace FatturaFacile.Api.CreditManagement;

/// <summary>Reads the JSON bodies of the credit management forms, reporting values of the wrong type with the validation errors.</summary>
public static class CreditManagementPayload
{
    /// <summary>Reads a new scorecard factor.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateScorecardFactorCommand> FactorAsync(JsonElement body, IValidator<CreateScorecardFactorCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateScorecardFactorCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Source = reader.ReadString(body, "source"),
            Weight = reader.ReadDecimal(body, "weight"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SortOrder = reader.ReadInt(body, "sort_order"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a scorecard factor.</summary>
    /// <param name="id">The factor.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateScorecardFactorCommand> FactorChangeAsync(Guid id, JsonElement body, IValidator<UpdateScorecardFactorCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateScorecardFactorCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Source = reader.ReadString(body, "source"),
            Weight = reader.ReadDecimal(body, "weight"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SortOrder = reader.ReadInt(body, "sort_order"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new rating band.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateRatingBandCommand> BandAsync(JsonElement body, IValidator<CreateRatingBandCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRatingBandCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            MinScore = reader.ReadDecimal(body, "min_score"),
            MaxScore = reader.ReadDecimal(body, "max_score"),
            RiskLevel = reader.ReadString(body, "risk_level"),
            LimitMultiplier = reader.ReadDecimal(body, "limit_multiplier"),
            LimitCeiling = reader.ReadDecimal(body, "limit_ceiling"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a rating band.</summary>
    /// <param name="id">The band.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateRatingBandCommand> BandChangeAsync(Guid id, JsonElement body, IValidator<UpdateRatingBandCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRatingBandCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            MinScore = reader.ReadDecimal(body, "min_score"),
            MaxScore = reader.ReadDecimal(body, "max_score"),
            RiskLevel = reader.ReadString(body, "risk_level"),
            LimitMultiplier = reader.ReadDecimal(body, "limit_multiplier"),
            LimitCeiling = reader.ReadDecimal(body, "limit_ceiling"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a scoring request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateScoreCommand> ScoreAsync(JsonElement body, IValidator<CreateScoreCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateScoreCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ManualInputs = reader.ReadDecimalMap(body, "manual_inputs"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
