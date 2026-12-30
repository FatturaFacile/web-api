// <copyright file="SaveCustomFieldRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="SaveCustomFieldRecordCommand"/>.</summary>
/// <param name="records">The records.</param>
/// <param name="store">The values.</param>
/// <param name="layouts">The active definitions.</param>
/// <param name="references">The referenced records.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="texts">The texts.</param>
/// <param name="currentUser">The user of the request.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One collaborator per step of the save.")]
public sealed class SaveCustomFieldRecordCommandHandler(
    CustomFieldRecords records,
    CustomFieldValueStore store,
    CustomFieldLayouts layouts,
    CustomFieldReferences references,
    CustomFieldPresenter presenter,
    CustomFieldTexts texts,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveCustomFieldRecordCommand, CustomFieldRecordDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldRecordDto> Handle(SaveCustomFieldRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomFieldRecordDto> HandleCoreAsync(SaveCustomFieldRecordCommand request, CancellationToken cancellationToken)
    {
        var record = await records.GetAsync(request.Entity, request.Id, cancellationToken).ConfigureAwait(false);
        if (record.IsGlobal && !currentUser.IsPlatformAdmin)
        {
            throw new ForbiddenAccessException("global_record_read_only", "Global records are read-only.");
        }

        if (record.IsLocked)
        {
            throw new ConflictException("custom_field_record_locked", "An issued document cannot be changed.");
        }

        var definitions = await layouts.ActiveAsync(request.Entity, cancellationToken).ConfigureAwait(false);
        var stored = (await store.LoadAsync(request.Entity, [record.Id], cancellationToken).ConfigureAwait(false))(record.Id);
        var submitted = (request.CustomFields ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
            .ToDictionary(p => p.Key, p => CustomFieldScalars.FromJson(p.Value), StringComparer.Ordinal);
        var labels = await references.LabelsAsync(definitions, [submitted], cancellationToken).ConfigureAwait(false);
        var errors = CustomFieldValueProcessor.Check(
            definitions,
            record.Standard,
            stored,
            submitted,
            (target, value) => labels.ContainsKey((target, value)));
        if (errors.Count > 0)
        {
            throw await RejectionAsync(errors, cancellationToken).ConfigureAwait(false);
        }

        var values = CustomFieldValueProcessor.Apply(definitions, record.Standard, stored, submitted);
        await store.ReplaceAsync(request.Entity, record.Id, values, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(definitions, values, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RequestValidationException> RejectionAsync(IReadOnlyList<CustomFieldValueError> errors, CancellationToken cancellationToken)
    {
        var messages = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var group in errors.GroupBy(e => e.Field, StringComparer.Ordinal))
        {
            var list = new List<string>();
            foreach (var error in group)
            {
                list.Add(error.IsRule
                    ? await texts.RuleAsync(error.Code, error.Name ?? error.Field, cancellationToken).ConfigureAwait(false)
                    : await texts.ErrorAsync(new CustomFieldProblem(error.Field, error.Code, error.Name), cancellationToken).ConfigureAwait(false));
            }

            messages[group.Key] = list;
        }

        return new RequestValidationException(messages);
    }
}
