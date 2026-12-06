// <copyright file="ValidateResetTokenQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="ValidateResetTokenQuery"/>.
/// </summary>
/// <param name="guard">The reset token guard.</param>
public sealed class ValidateResetTokenQueryHandler(PasswordResetTokenGuard guard) : IRequestHandler<ValidateResetTokenQuery, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ValidateResetTokenQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Token!, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(string token, CancellationToken cancellationToken)
    {
        _ = await guard.RequireUsableAsync(token, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
