// <copyright file="RequestValidationBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FluentValidation;
using FluentValidation.Results;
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

    private static Dictionary<string, IReadOnlyList<string>> ByField(Dictionary<string, List<ValidationFailure>> fields, Func<ValidationFailure, string> value) =>
        fields.ToDictionary(f => f.Key, f => (IReadOnlyList<string>)[.. f.Value.Select(value)], StringComparer.Ordinal);

    private async Task<TResponse> HandleCoreAsync(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var all = validators.ToList();
        if (all.Count == 0)
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(all.Select(v => v.ValidateAsync(context, cancellationToken))).ConfigureAwait(false);
        var failures = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();
        var fields = failures
            .GroupBy(f => FieldNames.ToSnakeCase(f.PropertyName), StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.DistinctBy(f => f.ErrorMessage, StringComparer.Ordinal).ToList(), StringComparer.Ordinal);
        var errors = ByField(fields, f => f.ErrorMessage);

        if (errors.Count == 0)
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        BehaviorLog.ValidationFailed(logger, typeof(TRequest).Name, errors.Count);
        // A field names its keys only when every message has one, so the two lists match position by position.
        var keyed = fields.Where(f => f.Value.TrueForAll(failure => failure.CustomState is ValidationMessageKey)).ToDictionary(StringComparer.Ordinal);
        throw new RequestValidationException(errors)
        {
            MessageKeys = ByField(keyed, f => ((ValidationMessageKey)f.CustomState).Key),
        };
    }
}
