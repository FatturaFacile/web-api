// <copyright file="ListConversationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ListConversationsQuery"/>.</summary>
public sealed class ListConversationsQueryValidator : AbstractValidator<ListConversationsQuery>
{
    /// <summary>The value of the member filter that selects the unassigned conversations.</summary>
    public const string Unassigned = "none";

    /// <summary>Initializes a new instance of the <see cref="ListConversationsQueryValidator"/> class.</summary>
    public ListConversationsQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || ConversationStatuses.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("status").WithMessage("Unsupported status.");
        _ = RuleFor(q => q.Channel).Must(v => string.IsNullOrEmpty(v) || CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(q => q.AssignedTo).Must(v => string.IsNullOrEmpty(v) || string.Equals(v, Unassigned, StringComparison.Ordinal) || Guid.TryParse(v, out _))
            .OverridePropertyName("assigned_to").WithMessage("Send a user id or none.");
        _ = RuleFor(q => q.Unread).Must(v => string.IsNullOrEmpty(v) || string.Equals(v, "0", StringComparison.Ordinal) || string.Equals(v, "1", StringComparison.Ordinal) || bool.TryParse(v, out _))
            .OverridePropertyName("unread").WithMessage("Send true or false.");
    }

    /// <summary>Reads a flag.</summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for "1" and "true".</returns>
    public static bool IsTrue(string? value) => string.Equals(value, "1", StringComparison.Ordinal) || (bool.TryParse(value, out var flag) && flag);
}
