// <copyright file="IdempotentEventExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// Runs the effect of a consumer at most once per event: the inbox row and the effect are committed in one transaction,
/// and the unique key (event, consumer) refuses a concurrent duplicate.
/// </summary>
/// <param name="inbox">The inbox.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class IdempotentEventExecutor(IRepository<InboxMessage> inbox, IUnitOfWork unitOfWork, TimeProvider time)
{
    /// <summary>Applies an effect unless this consumer already processed the event.</summary>
    /// <param name="eventId">The event.</param>
    /// <param name="tenantId">The tenant of the event.</param>
    /// <param name="consumerName">The stable name of the consumer.</param>
    /// <param name="effect">The effect; its changes are saved with the inbox row.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the effect ran, <see langword="false"/> for a duplicate.</returns>
    public Task<bool> ExecuteOnceAsync(Guid eventId, Guid tenantId, string consumerName, Func<CancellationToken, Task> effect, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(consumerName);
        ArgumentNullException.ThrowIfNull(effect);
        var record = new InboxMessage
        {
            Id = Guid.CreateVersion7(),
            EventId = eventId,
            TenantId = tenantId,
            ConsumerName = consumerName,
            ProcessedAt = time.GetUtcNow().UtcDateTime,
        };
        return ExecuteCoreAsync(record, effect, cancellationToken);
    }

    private async Task<bool> ExecuteCoreAsync(InboxMessage record, Func<CancellationToken, Task> effect, CancellationToken cancellationToken)
    {
        if (await inbox.AnyAsync(m => m.EventId == record.EventId && m.ConsumerName == record.ConsumerName, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        if (unitOfWork.HasActiveTransaction)
        {
            await inbox.AddAsync(record, cancellationToken).ConfigureAwait(false);
            await effect(cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await inbox.AddAsync(record, cancellationToken).ConfigureAwait(false);
            try
            {
                // Written before the effect: a concurrent delivery of the same event loses here, without side effects.
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (UniqueConstraintViolationException)
            {
                return false;
            }

            await effect(cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
    }
}
