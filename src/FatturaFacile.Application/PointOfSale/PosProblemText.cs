// <copyright file="PosProblemText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Translates the problems that are reported inside a successful answer.</summary>
/// <param name="translator">The translator.</param>
public sealed class PosProblemText(ITranslator translator)
{
    /// <summary>Builds a conflict.</summary>
    /// <param name="code">The problem code.</param>
    /// <param name="fallback">The English message.</param>
    /// <param name="parameters">The placeholders.</param>
    /// <param name="productId">The product concerned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conflict.</returns>
    public async Task<PosConflictDto> ConflictAsync(string code, string fallback, IReadOnlyDictionary<string, object?>? parameters, Guid? productId, CancellationToken cancellationToken)
    {
        var message = await translator.TranslateAsync("problems." + code, locale: null, parameters, cancellationToken).ConfigureAwait(false);
        return new PosConflictDto(code, message ?? fallback, productId);
    }

    /// <summary>Builds the conflict of a refused operation.</summary>
    /// <param name="problem">The refusal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conflict.</returns>
    public Task<PosConflictDto> ConflictAsync(DomainException problem, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(problem);
        var fallback = problem is RequestValidationException validation && validation.Errors.Count > 0
            ? validation.Errors.First().Value[0]
            : problem.Message;
        return ConflictAsync(problem.Code, fallback, problem.Parameters, productId: null, cancellationToken);
    }
}
