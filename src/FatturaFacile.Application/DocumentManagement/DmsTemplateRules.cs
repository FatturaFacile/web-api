// <copyright file="DmsTemplateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The rules the fields of an approval template share when it is created and when it is edited.</summary>
public static class DmsTemplateRules
{
    /// <summary>The longest name of a template or of a step.</summary>
    public const int MaxName = 160;

    /// <summary>The longest type of document.</summary>
    public const int MaxDocumentType = 60;

    /// <summary>The longest role.</summary>
    public const int MaxRole = 60;

    /// <summary>The most steps of a route.</summary>
    public const int MaxSteps = 10;

    /// <summary>Checks the fields that were sent.</summary>
    /// <typeparam name="T">The type of the request.</typeparam>
    /// <param name="name">The name, when sent.</param>
    /// <param name="documentType">The type of document, when sent.</param>
    /// <param name="steps">The steps, when sent.</param>
    /// <param name="creating">True when every field is required.</param>
    /// <param name="context">The validation context that receives the failures.</param>
    public static void Check<T>(string? name, string? documentType, IReadOnlyList<DmsApprovalStepInput>? steps, bool creating, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (creating && string.IsNullOrWhiteSpace(name))
        {
            context.AddFailure("name", "The name field is required.");
        }

        if (name is { Length: > MaxName })
        {
            context.AddFailure("name", "The name field must not be greater than 160 characters.");
        }

        if (documentType is { Length: > MaxDocumentType })
        {
            context.AddFailure("document_type", "The document type field must not be greater than 60 characters.");
        }

        if (steps is null)
        {
            if (creating)
            {
                context.AddFailure("steps", "The steps field is required.");
            }

            return;
        }

        if (steps.Count == 0)
        {
            context.AddFailure("steps", "The steps field must have at least 1 items.");
        }

        if (steps.Count > MaxSteps)
        {
            context.AddFailure("steps", "The steps field must not have more than 10 items.");
        }

        for (var index = 0; index < steps.Count; index++)
        {
            CheckStep(steps[index], index, context);
        }
    }

    private static void CheckStep<T>(DmsApprovalStepInput step, int index, ValidationContext<T> context)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"steps.{index}");
        if (string.IsNullOrWhiteSpace(step.Name))
        {
            context.AddFailure($"{path}.name", $"The {path}.name field is required.");
        }
        else if (step.Name.Length > MaxName)
        {
            context.AddFailure($"{path}.name", $"The {path}.name field must not be greater than 160 characters.");
        }

        if (string.IsNullOrWhiteSpace(step.ApproverType))
        {
            context.AddFailure($"{path}.approver_type", $"The {path}.approver_type field is required.");
            return;
        }

        if (!DmsApproverTypes.All.Contains(step.ApproverType, StringComparer.Ordinal))
        {
            context.AddFailure($"{path}.approver_type", $"The selected {path}.approver_type is invalid.");
            return;
        }

        if (string.Equals(step.ApproverType, DmsApproverTypes.User, StringComparison.Ordinal))
        {
            if (step.ApproverUserId is null)
            {
                context.AddFailure($"{path}.approver_user_id", $"The {path}.approver_user_id field is required when {path}.approver_type is user.");
            }
            else if (step.ApproverUserId == Guid.Empty)
            {
                context.AddFailure($"{path}.approver_user_id", $"The {path}.approver_user_id field must be a valid UUID.");
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(step.ApproverRole))
        {
            context.AddFailure($"{path}.approver_role", $"The {path}.approver_role field is required when {path}.approver_type is role.");
        }
        else if (step.ApproverRole.Length > MaxRole)
        {
            context.AddFailure($"{path}.approver_role", $"The {path}.approver_role field must not be greater than 60 characters.");
        }
    }
}
