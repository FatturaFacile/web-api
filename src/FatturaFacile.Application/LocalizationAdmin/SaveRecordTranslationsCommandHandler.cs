// <copyright file="SaveRecordTranslationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="SaveRecordTranslationsCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="store">The store.</param>
/// <param name="translations">The translations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRecordTranslationsCommandHandler(LocalizationAccess access, RecordTranslationStore store, IRepository<RecordTranslation> translations, IUnitOfWork unitOfWork) : IRequestHandler<SaveRecordTranslationsCommand, RecordTranslationsDto>
{
    /// <inheritdoc/>
    public Task<RecordTranslationsDto> Handle(SaveRecordTranslationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecordTranslationsDto> HandleCoreAsync(SaveRecordTranslationsCommand request, CancellationToken cancellationToken)
    {
        await access.RequireWriterAsync(cancellationToken).ConfigureAwait(false);
        if (await store.RequireAsync(request.Resource, request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException("read_only_record", "A record shared by every company cannot be translated.");
        }

        var tenantId = access.GetTenantId();
        var stored = await store.ListAsync(request.Resource, request.Id, cancellationToken).ConfigureAwait(false);
        foreach (var (locale, values) in request.Translations!)
        {
            foreach (var (field, value) in values)
            {
                var existing = stored.FirstOrDefault(t => string.Equals(t.Locale, locale, StringComparison.Ordinal) && string.Equals(t.Field, field, StringComparison.Ordinal));
                if (string.IsNullOrWhiteSpace(value))
                {
                    if (existing is not null)
                    {
                        translations.Remove(existing);
                    }
                }
                else if (existing is not null)
                {
                    existing.ChangeValue(value);
                    translations.Update(existing);
                }
                else
                {
                    var created = new RecordTranslation(request.Resource, request.Id, locale, field, value);
                    created.AssignTenant(tenantId);
                    await translations.AddAsync(created, cancellationToken).ConfigureAwait(false);
                }
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(request.Resource, request.Id, cancellationToken).ConfigureAwait(false);
    }
}
