// <copyright file="CreditManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CreditManagement.LimitRequests;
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

    /// <summary>Reads a credit limit request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateLimitRequestCommand> LimitRequestAsync(JsonElement body, IValidator<CreateLimitRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLimitRequestCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            RequestedLimit = reader.ReadDecimal(body, "requested_limit"),
            Currency = reader.ReadString(body, "currency"),
            Reason = reader.ReadString(body, "reason"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the approval of a credit limit request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ApproveLimitRequestCommand> ApprovalAsync(Guid id, JsonElement body, IValidator<ApproveLimitRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveLimitRequestCommand
        {
            Id = id,
            ApprovedLimit = reader.ReadDecimal(body, "approved_limit"),
            DecisionNote = reader.ReadString(body, "decision_note"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the rejection of a credit limit request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RejectLimitRequestCommand> RejectionAsync(Guid id, JsonElement body, IValidator<RejectLimitRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectLimitRequestCommand { Id = id, DecisionNote = reader.ReadString(body, "decision_note") };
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
