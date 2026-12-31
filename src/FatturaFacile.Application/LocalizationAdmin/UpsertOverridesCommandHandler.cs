// <copyright file="UpsertOverridesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="UpsertOverridesCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="engine">The override engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertOverridesCommandHandler(LocalizationAccess access, OverrideEngine engine, IUnitOfWork unitOfWork) : IRequestHandler<UpsertOverridesCommand, OverrideSaveDto>
{
    /// <inheritdoc/>
    public Task<OverrideSaveDto> Handle(UpsertOverridesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OverrideSaveDto> HandleCoreAsync(UpsertOverridesCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        var verdicts = await engine.ValidateAsync(request.Overrides!, request.AcknowledgeFiscalWarning, cancellationToken).ConfigureAwait(false);
        var rejected = verdicts.Where(v => !v.WillApply).ToList();
        if (rejected.Count > 0)
        {
            throw OverrideEngine.Refusal(rejected);
        }

        var (saved, reset) = await engine.ApplyAsync(verdicts, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var touched = saved.Concat(reset).ToList();
        var locales = touched.Select(t => t.Locale).Distinct(StringComparer.Ordinal).ToList();
        var keys = touched.Select(t => t.Key).Distinct(StringComparer.Ordinal).ToList();
        var bundles = await engine.PublishAsync(locales, keys, cancellationToken).ConfigureAwait(false);
        return new OverrideSaveDto(saved.Count, reset.Count, locales, keys, bundles);
    }
}
