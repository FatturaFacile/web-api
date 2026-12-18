// <copyright file="SaveApprovalChainCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="SaveApprovalChainCommand"/>.</summary>
public sealed class SaveApprovalChainCommandValidator : AbstractValidator<SaveApprovalChainCommand>
{
    private const int MaxSteps = 3;

    /// <summary>Initializes a new instance of the <see cref="SaveApprovalChainCommandValidator"/> class.</summary>
    public SaveApprovalChainCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            Text(context, "name", command.Name, 160, required: true);
            OneOf(context, "leave_type", command.LeaveType, LmLeaveTypeCodes.All, required: true);
            OneOf(context, "country", command.Country, LmCountries.All, required: false);
            if (command.Steps is not { } steps)
            {
                context.AddFailure("steps", "The steps field is required.");
                return;
            }

            if (steps.Count < 1)
            {
                context.AddFailure("steps", "The steps field must have at least 1 items.");
            }
            else if (steps.Count > MaxSteps)
            {
                context.AddFailure("steps", "The steps field must not have more than 3 items.");
            }

            for (var index = 0; index < steps.Count; index++)
            {
                CheckStep(context, steps[index], string.Create(CultureInfo.InvariantCulture, $"steps.{index}"));
            }
        });
    }

    private static void CheckStep(ValidationContext<SaveApprovalChainCommand> context, LmChainStepInput step, string path)
    {
        OneOf(context, path + ".approver_kind", step.ApproverKind, LmApproverKinds.All, required: true);
        var isRole = string.Equals(step.ApproverKind, LmApproverKinds.Role, StringComparison.Ordinal);
        if (isRole && string.IsNullOrEmpty(step.ApproverRole))
        {
            context.AddFailure(path + ".approver_role", $"The {Label(path + ".approver_role")} field is required when {Label(path + ".approver_kind")} is role.");
        }
        else
        {
            OneOf(context, path + ".approver_role", step.ApproverRole, LmApproverRoles.All, required: false);
        }

        if (string.Equals(step.ApproverKind, LmApproverKinds.User, StringComparison.Ordinal) && step.ApproverUserId is null)
        {
            context.AddFailure(path + ".approver_user_id", $"The {Label(path + ".approver_user_id")} field is required when {Label(path + ".approver_kind")} is user.");
        }

        Text(context, path + ".label", step.Label, 120, required: false);
    }

    private static void Text(ValidationContext<SaveApprovalChainCommand> context, string field, string? value, int max, bool required)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }
        }
        else if (value.Length > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max} characters."));
        }
    }

    private static void OneOf(ValidationContext<SaveApprovalChainCommand> context, string field, string? value, IReadOnlyList<string> allowed, bool required)
    {
        if (string.IsNullOrEmpty(value))
        {
            if (required)
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
