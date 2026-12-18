// <copyright file="LeaveManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Api.LeaveManagement;

/// <summary>Reads the bodies of the leave management endpoints.</summary>
public static class LeaveManagementPayload
{
    /// <summary>Reads the body of <see cref="SaveApprovalChainCommand"/>.</summary>
    /// <param name="id">The chain to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveApprovalChainCommand> ChainAsync(Guid? id, JsonElement body, IValidator<SaveApprovalChainCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveApprovalChainCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name").Value,
            LeaveType = reader.ReadString(body, "leave_type").Value,
            Country = reader.ReadString(body, "country").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
            Steps = reader.ReadArray(body, "steps").Value?.Select((item, index) => Step(reader, item, index)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateDelegationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDelegationCommand> DelegationAsync(JsonElement body, IValidator<CreateDelegationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDelegationCommand
        {
            DelegatorUserId = reader.ReadGuid(body, "delegator_user_id").Value,
            DelegateUserId = reader.ReadGuid(body, "delegate_user_id").Value,
            ValidFrom = reader.ReadDateOnly(body, "valid_from").Value,
            ValidTo = reader.ReadDateOnly(body, "valid_to").Value,
            Reason = reader.ReadString(body, "reason").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static LmChainStepInput Step(JsonFieldReader reader, JsonElement item, int index)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"steps.{index}");
        return new LmChainStepInput
        {
            ApproverKind = reader.ReadString(item, "approver_kind", path + ".approver_kind").Value,
            ApproverRole = reader.ReadString(item, "approver_role", path + ".approver_role").Value,
            ApproverUserId = reader.ReadGuid(item, "approver_user_id", path + ".approver_user_id").Value,
            Label = reader.ReadString(item, "label", path + ".label").Value,
        };
    }
}
