// <copyright file="TelemetryRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// Writes the telemetry row of every outcome, the stopped calls included (Laravel "TelemetryRecorder"). The row is saved at once:
/// a call that ends with an error keeps its row. It carries no prompt and no answer.
/// </summary>
/// <param name="telemetry">The telemetry repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The caller.</param>
public sealed class TelemetryRecorder(IRepository<AiInvocationTelemetry> telemetry, IUnitOfWork unitOfWork, ICurrentUserService currentUser)
{
    /// <summary>Writes a row.</summary>
    /// <param name="record">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the row is saved.</returns>
    public Task RecordAsync(InvocationRecord record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return SaveAsync(record, cancellationToken);
    }

    private async Task SaveAsync(InvocationRecord record, CancellationToken cancellationToken)
    {
        var row = new AiInvocationTelemetry(record.Capability, record.Provider, record.Model, record.Status)
        {
            UserId = currentUser.UserId,
            IsFallback = record.Fallback,
            InputTokens = record.InputTokens,
            OutputTokens = record.OutputTokens,
            EstimatedCost = record.Cost,
            Currency = record.Currency,
            LatencyMs = record.LatencyMs,
            PiiRedactedCount = record.PiiRedacted,
            ErrorCode = record.ErrorCode,
        };
        await telemetry.AddAsync(row, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
