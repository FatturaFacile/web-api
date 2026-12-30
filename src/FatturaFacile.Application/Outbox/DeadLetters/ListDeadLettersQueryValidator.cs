// <copyright file="ListDeadLettersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using FluentValidation;

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>Validates <see cref="ListDeadLettersQuery"/>.</summary>
public sealed class ListDeadLettersQueryValidator : AbstractValidator<ListDeadLettersQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDeadLettersQueryValidator"/> class.</summary>
    /// <param name="translator">The translator of the messages.</param>
    public ListDeadLettersQueryValidator(ITranslator translator)
    {
        _ = RuleFor(q => q.EventType).CustomAsync(async (eventType, context, cancellationToken) =>
        {
            if (eventType?.Length > DomainEventInvariants.MaxEventTypeLength)
            {
                context.AddFailure("event_type", await translator.MessageAsync(OutboxValidationKeys.EventType, "The event type is too long.", cancellationToken).ConfigureAwait(false));
            }
        });
    }
}
