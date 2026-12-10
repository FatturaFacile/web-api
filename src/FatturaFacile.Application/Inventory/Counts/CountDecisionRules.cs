// <copyright file="CountDecisionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Platform.Access;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The validation shared by the decisions on a count.
/// </summary>
public static class CountDecisionRules
{
    /// <summary>
    /// The maximum length of the reason and of the notes.
    /// </summary>
    public const int TextMaxLength = 1000;

    /// <summary>
    /// Validates the reason, the notes and the assignee of a decision.
    /// </summary>
    /// <typeparam name="T">The type of the command.</typeparam>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="users">The users of the tenant.</param>
    /// <param name="reasonRequired">Whether the reason is mandatory.</param>
    public static void Apply<T>(this AbstractValidator<T> validator, IUserDirectory users, bool reasonRequired)
        where T : ICountDecisionRequest
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(users);
        if (reasonRequired)
        {
            _ = validator.RuleFor(c => c.Reason.Value)
                .Must(reason => !string.IsNullOrWhiteSpace(reason))
                .WithMessage("The reason field is required.")
                .OverridePropertyName("reason");
        }

        validator.MaxLength(c => c.Reason.Value, "reason", TextMaxLength);
        validator.MaxLength(c => c.Notes.Value, "notes", TextMaxLength);
        _ = validator.RuleFor(c => c.AssignedTo.Value)
            .MustAsync(async (id, ct) => id is null || await users.FindAsync(id.Value, ct).ConfigureAwait(false) is not null)
            .WithMessage("The selected assigned to is invalid.")
            .OverridePropertyName("assigned_to");
    }
}
