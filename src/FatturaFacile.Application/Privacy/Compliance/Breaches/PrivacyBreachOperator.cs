// <copyright file="PrivacyBreachOperator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Applies a workflow step to a breach of the tenant: a step the state does not allow is a 422 on "status".
/// </summary>
/// <param name="breaches">The breach repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
public sealed class PrivacyBreachOperator(IRepository<PrivacyDataBreach> breaches, IUnitOfWork unitOfWork, PrivacyBreachAssembler assembler, IDateTimeProvider clock)
{
    /// <summary>
    /// The error key of a step that the state does not allow.
    /// </summary>
    public const string StatusField = "status";

    /// <summary>
    /// Loads a breach, applies a step and saves it.
    /// </summary>
    /// <param name="id">The breach identifier.</param>
    /// <param name="step">The step, called with the breach and the current time.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated breach.</returns>
    /// <exception cref="EntityNotFoundException">The breach does not exist.</exception>
    /// <exception cref="RequestValidationException">The state of the breach does not allow the step.</exception>
    public Task<PrivacyDataBreachDto> ApplyAsync(Guid id, Action<PrivacyDataBreach, DateTime> step, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(step);
        return ApplyCoreAsync(id, step, cancellationToken);
    }

    private async Task<PrivacyDataBreachDto> ApplyCoreAsync(Guid id, Action<PrivacyDataBreach, DateTime> step, CancellationToken cancellationToken)
    {
        var breach = await breaches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PrivacyDataBreach), id);
        try
        {
            step(breach, clock.UtcNow);
        }
        catch (PrivacyWorkflowException exception)
        {
            throw RequestValidationException.ForField(StatusField, exception.Message);
        }

        breaches.Update(breach);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.ToDto(breach);
    }
}
