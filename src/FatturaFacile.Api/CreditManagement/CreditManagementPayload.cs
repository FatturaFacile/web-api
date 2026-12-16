// <copyright file="CreditManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CreditManagement.Cases;
using FatturaFacile.Application.CreditManagement.Disputes;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.CreditManagement.LimitRequests;
using FatturaFacile.Application.CreditManagement.Promises;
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

    /// <summary>Reads a new collection case.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCaseCommand> CaseAsync(JsonElement body, IValidator<CreateCaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCaseCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            InvoiceIds = reader.ReadStringList(body, "invoice_ids"),
            StrategyId = reader.ReadGuid(body, "strategy_id"),
            CollectorId = reader.ReadGuid(body, "collector_id"),
            Priority = reader.ReadString(body, "priority"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a collection case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCaseCommand> CaseChangeAsync(Guid id, JsonElement body, IValidator<UpdateCaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCaseCommand
        {
            Id = id,
            Priority = reader.ReadString(body, "priority"),
            Notes = reader.ReadString(body, "notes"),
            CollectorId = reader.ReadGuid(body, "collector_id"),
            NextActionOn = reader.ReadDateOnly(body, "next_action_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the assignment of a collection case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AssignCaseCommand> CaseAssignmentAsync(Guid id, JsonElement body, IValidator<AssignCaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignCaseCommand { Id = id, CollectorId = reader.ReadGuid(body, "collector_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the next step of a collection case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AdvanceCaseCommand> CaseAdvanceAsync(Guid id, JsonElement body, IValidator<AdvanceCaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdvanceCaseCommand { Id = id, Outcome = reader.ReadString(body, "outcome") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an action done on a collection case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AddCaseActionCommand> CaseActionAsync(Guid id, JsonElement body, IValidator<AddCaseActionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddCaseActionCommand
        {
            Id = id,
            ActionType = reader.ReadString(body, "action_type"),
            Channel = reader.ReadString(body, "channel"),
            PerformedOn = reader.ReadDateOnly(body, "performed_on"),
            Outcome = reader.ReadString(body, "outcome"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closing of a collection case.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CloseCaseCommand> CaseClosingAsync(Guid id, JsonElement body, IValidator<CloseCaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseCaseCommand { Id = id, Outcome = reader.ReadString(body, "outcome"), Note = reader.ReadString(body, "note") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a promise to pay.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePromiseCommand> PromiseAsync(JsonElement body, IValidator<CreatePromiseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePromiseCommand
        {
            CaseId = reader.ReadGuid(body, "case_id"),
            PromisedAmount = reader.ReadDecimal(body, "promised_amount"),
            PromisedOn = reader.ReadDateOnly(body, "promised_on"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the closing of a promise to pay.</summary>
    /// <param name="id">The promise.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ResolvePromiseCommand> PromiseResolutionAsync(Guid id, JsonElement body, IValidator<ResolvePromiseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolvePromiseCommand
        {
            Id = id,
            Outcome = reader.ReadString(body, "outcome"),
            PaidAmount = reader.ReadDecimal(body, "paid_amount"),
            ResolvedOn = reader.ReadDateOnly(body, "resolved_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a dispute.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateDisputeCommand> DisputeAsync(JsonElement body, IValidator<CreateDisputeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDisputeCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            CaseId = reader.ReadGuid(body, "case_id"),
            DisputedAmount = reader.ReadDecimal(body, "disputed_amount"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            Description = reader.ReadString(body, "description"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the decision of a dispute.</summary>
    /// <param name="id">The dispute.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ResolveDisputeCommand> DisputeResolutionAsync(Guid id, JsonElement body, IValidator<ResolveDisputeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolveDisputeCommand
        {
            Id = id,
            Outcome = reader.ReadString(body, "outcome"),
            CreditedAmount = reader.ReadDecimal(body, "credited_amount"),
            ResolutionNote = reader.ReadString(body, "resolution_note"),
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
