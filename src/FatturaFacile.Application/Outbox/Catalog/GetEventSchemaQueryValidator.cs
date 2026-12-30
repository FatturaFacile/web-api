// <copyright file="GetEventSchemaQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using FluentValidation;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>Validates <see cref="GetEventSchemaQuery"/>.</summary>
public sealed class GetEventSchemaQueryValidator : AbstractValidator<GetEventSchemaQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetEventSchemaQueryValidator"/> class.</summary>
    /// <param name="translator">The translator of the messages.</param>
    public GetEventSchemaQueryValidator(ITranslator translator)
    {
        _ = RuleFor(q => q).CustomAsync(async (query, context, cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(query.EventType) || query.EventType.Length > DomainEventInvariants.MaxEventTypeLength)
            {
                context.AddFailure("event_type", await translator.MessageAsync(OutboxValidationKeys.EventType, "The event type is not valid.", cancellationToken).ConfigureAwait(false));
            }

            if (query.Version <= 0)
            {
                context.AddFailure("version", await translator.MessageAsync(OutboxValidationKeys.Version, "The version must be positive.", cancellationToken).ConfigureAwait(false));
            }
        });
    }
}
