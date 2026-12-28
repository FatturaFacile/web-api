// <copyright file="ResetOverridesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="ResetOverridesCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="engine">The override engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResetOverridesCommandHandler(LocalizationAccess access, OverrideEngine engine, IUnitOfWork unitOfWork) : IRequestHandler<ResetOverridesCommand, OverrideResetDto>
{
    /// <inheritdoc/>
    public Task<OverrideResetDto> Handle(ResetOverridesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OverrideResetDto> HandleCoreAsync(ResetOverridesCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var rows = (await engine.TenantRowsAsync(cancellationToken).ConfigureAwait(false)).AsEnumerable();
        if (request.LocaleCodes is { Count: > 0 } codes)
        {
            var locales = codes.Select(c => CustomizerLocales.Find(c)!.Value).ToHashSet(StringComparer.Ordinal);
            rows = rows.Where(r => locales.Contains(r.Locale));
        }

        if (!request.All)
        {
            var keys = request.Keys?.ToHashSet(StringComparer.Ordinal);
            rows = rows.Where(r => keys?.Contains(r.QualifiedKey) != false
                && (string.IsNullOrWhiteSpace(request.ModuleScope) || string.Equals(r.Group, request.ModuleScope, StringComparison.OrdinalIgnoreCase)));
        }

        var removed = rows.ToList();
        engine.Remove(removed);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var changedLocales = removed.Select(r => r.Locale).Distinct(StringComparer.Ordinal).ToList();
        var changedKeys = removed.Select(r => r.QualifiedKey).Distinct(StringComparer.Ordinal).ToList();
        var bundles = await engine.PublishAsync(changedLocales, changedKeys, cancellationToken).ConfigureAwait(false);
        return new OverrideResetDto(removed.Count, changedLocales, changedKeys, bundles);
    }
}
