// <copyright file="ListApprovalRequestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="ListApprovalRequestsQuery"/>.</summary>
public sealed class ListApprovalRequestsQueryValidator : AbstractValidator<ListApprovalRequestsQuery>
{
    private static readonly string[] Flags = ["1", "0", "true", "false"];

    /// <summary>Initializes a new instance of the <see cref="ListApprovalRequestsQueryValidator"/> class.</summary>
    public ListApprovalRequestsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Status is { } status && !DmsApprovalStatuses.All.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.DocumentId == Guid.Empty)
            {
                context.AddFailure("document_id", "The document id field must be a valid UUID.");
            }

            if (query.AwaitingMe is { } flag && !Flags.Contains(flag, StringComparer.OrdinalIgnoreCase))
            {
                context.AddFailure("awaiting_me", "The awaiting me field must be true or false.");
            }
        });
    }
}
