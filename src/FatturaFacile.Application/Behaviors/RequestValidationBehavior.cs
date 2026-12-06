// <copyright file="RequestValidationBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// Runs the FluentValidation validators of a request and throws <see cref="RequestValidationException"/> (HTTP 422)
/// with the localized messages grouped by snake_case field. Messages follow the current UI culture.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
/// <param name="validators">The validators of the request.</param>
/// <param name="logger">The logger.</param>
public sealed class RequestValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<RequestValidationBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <inheritdoc/>
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(request, next, cancellationToken);
    }

    private async Task<TResponse> HandleCoreAsync(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var all = validators.ToList();
        if (all.Count == 0)
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(all.Select(v => v.ValidateAsync(context, cancellationToken))).ConfigureAwait(false);
        var errors = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .GroupBy(f => FieldNames.ToSnakeCase(f.PropertyName), StringComparer.Ordinal)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<string>)g.Select(f => f.ErrorMessage).Distinct(StringComparer.Ordinal).ToList().AsReadOnly(),
                StringComparer.Ordinal);

        if (errors.Count == 0)
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        BehaviorLog.ValidationFailed(logger, typeof(TRequest).Name, errors.Count);
        throw new RequestValidationException(errors);
    }
}
