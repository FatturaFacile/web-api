// <copyright file="DraftDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Sends the command that creates the record of a draft. The refusals of the owning module (a field rule, a record that does not
/// exist) go back to the reviewer as an incomplete proposal with a readable reason, so the item stays in the queue and can be
/// edited and approved again.
/// </summary>
/// <param name="sender">The mediator.</param>
public sealed class DraftDispatcher(ISender sender)
{
    /// <summary>Creates a record.</summary>
    /// <typeparam name="TResponse">The type of the response of the command.</typeparam>
    /// <param name="command">The command of the owning module.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    /// <exception cref="BusinessRuleViolationException">The owning module refused the draft.</exception>
    public async Task<TResponse> CreateAsync<TResponse>(IRequest<TResponse> command, CancellationToken cancellationToken)
    {
        try
        {
            return await sender.Send(command, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException exception)
        {
            var reasons = exception.Errors.SelectMany(error => error.Value).Distinct(StringComparer.Ordinal);
            throw AiCognitiveErrors.Incomplete(string.Join(' ', reasons));
        }
        catch (Exception exception) when (exception is FieldRuleViolationException or EntityNotFoundException or BusinessRuleViolationException or ConflictException)
        {
            throw AiCognitiveErrors.Incomplete(exception.Message);
        }
    }
}
