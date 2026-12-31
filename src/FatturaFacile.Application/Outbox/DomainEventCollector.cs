// <copyright file="DomainEventCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;
using FluentValidation;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// The scoped <see cref="IDomainEventCollector"/>.
/// </summary>
/// <param name="services">The services, used to find the validator of each payload contract.</param>
public sealed class DomainEventCollector(IServiceProvider services) : IDomainEventCollector
{
    private readonly List<IDomainEvent> _pending = [];

    /// <inheritdoc/>
    public IReadOnlyList<IDomainEvent> Pending => _pending;

    /// <inheritdoc/>
    public void Collect(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        var violations = DomainEventInvariants.FindViolations(domainEvent);
        if (violations.Count > 0)
        {
            throw OutboxErrors.InvalidEvent(domainEvent.EventType, violations);
        }

        if (services.GetService(typeof(IValidator<>).MakeGenericType(domainEvent.GetType())) is IValidator validator)
        {
            var result = validator.Validate(new ValidationContext<object>(domainEvent));
            if (!result.IsValid)
            {
                throw OutboxErrors.InvalidEvent(domainEvent.EventType, [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)]);
            }
        }

        _pending.Add(domainEvent);
    }

    /// <inheritdoc/>
    public void DiscardSince(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        if (count < _pending.Count)
        {
            _pending.RemoveRange(count, _pending.Count - count);
        }
    }
}
