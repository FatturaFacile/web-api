// <copyright file="UpsertTranslationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="UpsertTranslationCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="dictionary">The dictionary.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertTranslationCommandHandler(LocalizationAccess access, ITranslationDictionaryReader dictionary, TranslationOverrides overrides, IUnitOfWork unitOfWork) : IRequestHandler<UpsertTranslationCommand, TranslationRowDto>
{
    /// <inheritdoc/>
    public Task<TranslationRowDto> Handle(UpsertTranslationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TranslationRowDto> HandleCoreAsync(UpsertTranslationCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var locale = LocaleCodes.Get(request.Locale!);
        var rows = await dictionary.ReadAsync(locale, cancellationToken).ConfigureAwait(false);
        var current = rows.FirstOrDefault(r => string.Equals(r.Key, request.Key, StringComparison.Ordinal));
        if (current?.IsLocked == true)
        {
            throw TranslationErrors.Locked(request.Key);
        }

        await overrides.SetAsync(locale, new Dictionary<string, string>(StringComparer.Ordinal) { [request.Key] = request.Value! }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new TranslationRowDto(
            request.Key,
            request.Key[..request.Key.IndexOf('.', StringComparison.Ordinal)],
            request.Value!,
            "tenant",
            IsMissing: false,
            IsOverridden: true,
            IsLocked: false,
            current?.IsDeprecated ?? false);
    }
}
