// <copyright file="SaveCustomFieldLayoutCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="SaveCustomFieldLayoutCommand"/>.</summary>
/// <param name="layouts">The layouts.</param>
/// <param name="saved">The saved layouts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="texts">The texts.</param>
public sealed class SaveCustomFieldLayoutCommandHandler(CustomFieldLayouts layouts, IRepository<CustomFormLayout> saved, IUnitOfWork unitOfWork, CustomFieldTexts texts) : IRequestHandler<SaveCustomFieldLayoutCommand, CustomFieldLayoutViewDto>
{
    /// <inheritdoc/>
    public Task<CustomFieldLayoutViewDto> Handle(SaveCustomFieldLayoutCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CustomFieldLayoutTabDto ToTab(CustomFieldLayoutTabInput input) =>
        new(input.Key!, input.Label!, [.. input.Sections!.Select(ToSection)]);

    private static CustomFieldLayoutSectionDto ToSection(CustomFieldLayoutSectionInput input) =>
        new(input.Key!, input.Label, input.Collapsible ?? false, input.Collapsed ?? false, input.Columns ?? 2, input.Fields!);

    private async Task<CustomFieldLayoutViewDto> HandleCoreAsync(SaveCustomFieldLayoutCommand request, CancellationToken cancellationToken)
    {
        if (!CustomFieldEntities.IsKnown(request.Entity))
        {
            throw CustomFieldErrors.EntityNotFound();
        }

        var active = await layouts.ActiveAsync(request.Entity, cancellationToken).ConfigureAwait(false);
        var layout = new CustomFieldLayoutDto([.. request.Tabs!.Select(ToTab)]);
        var known = active.Select(d => d.Key).ToHashSet(StringComparer.Ordinal);
        var problems = layout.Tabs.SelectMany(t => t.Sections).SelectMany(s => s.Fields).Where(f => !known.Contains(f))
            .Select(f => new CustomFieldProblem("layout.tabs", "layout_unknown_field", f))
            .ToList();
        if (problems.Count > 0)
        {
            throw await texts.RejectionAsync(problems, cancellationToken).ConfigureAwait(false);
        }

        var rows = await saved.ListAsync(l => l.EntityType == request.Entity, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            rows[0].LayoutJson = CustomFieldLayouts.Write(layout);
            saved.Update(rows[0]);
        }
        else
        {
            await saved.AddAsync(new CustomFormLayout { EntityType = request.Entity, LayoutJson = CustomFieldLayouts.Write(layout) }, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CustomFieldLayoutViewDto(request.Entity, await layouts.LayoutAsync(request.Entity, active, cancellationToken).ConfigureAwait(false));
    }
}
