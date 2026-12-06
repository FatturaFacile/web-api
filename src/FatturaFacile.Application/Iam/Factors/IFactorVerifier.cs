// <copyright file="IFactorVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Verifies the answer of one second factor method.
/// </summary>
public interface IFactorVerifier
{
    /// <summary>
    /// Gets the method this verifier answers for (see <see cref="FactorMethods"/>).
    /// </summary>
    public string Method { get; }

    /// <summary>
    /// Verifies an answer.
    /// </summary>
    /// <param name="userId">The account identifier.</param>
    /// <param name="secret">The code, recovery code or push request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the answer is valid.</returns>
    public Task<bool> VerifyAsync(Guid userId, string secret, CancellationToken cancellationToken);
}
