// <copyright file="ReplayDeadLettersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using FluentValidation;

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>Validates <see cref="ReplayDeadLettersCommand"/>.</summary>
public sealed class ReplayDeadLettersCommandValidator : AbstractValidator<ReplayDeadLettersCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReplayDeadLettersCommandValidator"/> class.</summary>
    /// <param name="translator">The translator of the messages.</param>
    public ReplayDeadLettersCommandValidator(ITranslator translator)
    {
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var selective = command.MessageIds is { Count: > 0 } || !string.IsNullOrWhiteSpace(command.EventType) || command.AggregateId is not null;
            if (!selective && !command.All)
            {
                context.AddFailure("message_ids", await translator.MessageAsync(OutboxValidationKeys.SelectionRequired, "Select the messages to replay, or all of them.", cancellationToken).ConfigureAwait(false));
            }

            if (command.MessageIds?.Count > ReplayDeadLettersCommand.MaxMessages)
            {
                context.AddFailure("message_ids", await translator.MessageAsync(OutboxValidationKeys.TooManyMessages, "Too many messages are selected.", cancellationToken).ConfigureAwait(false));
            }

            if (command.EventType?.Length > DomainEventInvariants.MaxEventTypeLength)
            {
                context.AddFailure("event_type", await translator.MessageAsync(OutboxValidationKeys.EventType, "The event type is too long.", cancellationToken).ConfigureAwait(false));
            }
        });
    }
}
