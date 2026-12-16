// <copyright file="CreditManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.CreditManagement.LimitRequests;
using FatturaFacile.Application.CreditManagement.Scorecard;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Messaging;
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

    /// <summary>Reads a new insurance policy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateInsurancePolicyCommand> PolicyAsync(JsonElement body, IValidator<CreateInsurancePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInsurancePolicyCommand
        {
            Insurer = reader.ReadString(body, "insurer"),
            PolicyNumber = reader.ReadString(body, "policy_number"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            Currency = reader.ReadString(body, "currency"),
            CoveragePercentage = reader.ReadDecimal(body, "coverage_percentage"),
            MaxTotalCover = reader.ReadDecimal(body, "max_total_cover"),
            Status = reader.ReadString(body, "status"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an insurance policy.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateInsurancePolicyCommand> PolicyChangeAsync(Guid id, JsonElement body, IValidator<UpdateInsurancePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateInsurancePolicyCommand
        {
            Id = id,
            Insurer = reader.ReadString(body, "insurer"),
            PolicyNumber = reader.ReadString(body, "policy_number"),
            StartsOn = reader.ReadDateOnly(body, "starts_on"),
            EndsOn = reader.ReadDateOnly(body, "ends_on"),
            Currency = reader.ReadString(body, "currency"),
            CoveragePercentage = reader.ReadDecimal(body, "coverage_percentage"),
            MaxTotalCover = reader.ReadDecimal(body, "max_total_cover"),
            Status = reader.ReadString(body, "status"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new insurance cover.</summary>
    /// <param name="policyId">The policy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateInsuranceCoverCommand> CoverAsync(Guid policyId, JsonElement body, IValidator<CreateInsuranceCoverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInsuranceCoverCommand
        {
            PolicyId = policyId,
            CustomerId = reader.ReadGuid(body, "customer_id"),
            InsuredLimit = reader.ReadDecimal(body, "insured_limit"),
            Status = reader.ReadString(body, "status"),
            GrantedOn = reader.ReadDateOnly(body, "granted_on"),
            ExpiresOn = reader.ReadDateOnly(body, "expires_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an insurance cover.</summary>
    /// <param name="id">The cover.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateInsuranceCoverCommand> CoverChangeAsync(Guid id, JsonElement body, IValidator<UpdateInsuranceCoverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateInsuranceCoverCommand
        {
            Id = id,
            CustomerId = reader.ReadGuid(body, "customer_id"),
            InsuredLimit = reader.ReadDecimal(body, "insured_limit"),
            Status = reader.ReadString(body, "status"),
            GrantedOn = reader.ReadDateOnly(body, "granted_on"),
            ExpiresOn = reader.ReadDateOnly(body, "expires_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new dunning strategy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateDunningStrategyCommand> StrategyAsync(JsonElement body, IValidator<CreateDunningStrategyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDunningStrategyCommand
        {
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Steps = ReadSteps(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a dunning strategy.</summary>
    /// <param name="id">The strategy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateDunningStrategyCommand> StrategyChangeAsync(Guid id, JsonElement body, IValidator<UpdateDunningStrategyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDunningStrategyCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Steps = ReadSteps(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<DunningStepInput>?> ReadSteps(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "steps").Select((step, index) =>
        {
            var key = "steps." + index.ToString(CultureInfo.InvariantCulture) + ".";
            return new DunningStepInput(
                reader.ReadString(step, "name", key + "name").Value,
                reader.ReadInt(step, "days_after_due", key + "days_after_due").Value,
                reader.ReadString(step, "channel", key + "channel").Value,
                reader.ReadString(step, "template_key", key + "template_key").Value,
                reader.ReadDecimal(step, "fee_amount", key + "fee_amount").Value,
                reader.ReadBoolean(step, "escalates", key + "escalates").Value);
        });
}
