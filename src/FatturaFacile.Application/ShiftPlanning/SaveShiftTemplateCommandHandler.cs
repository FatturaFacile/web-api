// <copyright file="SaveShiftTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="SaveShiftTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveShiftTemplateCommandHandler(IRepository<RosterShiftTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveShiftTemplateCommand, RosterTemplateDto>
{
    private const string DefaultColor = "#1890FF";

    /// <inheritdoc/>
    public Task<RosterTemplateDto> Handle(SaveShiftTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RosterTemplateDto> HandleCoreAsync(SaveShiftTemplateCommand request, CancellationToken cancellationToken)
    {
        var existing = request.TemplateId is { } id
            ? await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.TemplateNotFound()
            : null;
        var code = request.Code!;
        var ownId = existing?.Id ?? Guid.Empty;
        if (await templates.AnyAsync(x => x.Code == code && x.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            throw RosterErrors.TemplateCodeTaken();
        }

        var template = existing ?? new RosterShiftTemplate();
        template.Code = code;
        template.NameJson = RosterJson.WriteNames(SaveShiftTemplateCommandValidator.Languages.ToDictionary(l => l, l => request.Name![l]!, StringComparer.Ordinal));
        _ = SaveShiftTemplateCommandValidator.TryParseTime(request.StartTime, out var start);
        _ = SaveShiftTemplateCommandValidator.TryParseTime(request.EndTime, out var end);
        template.StartTime = start;
        template.EndTime = end;
        template.BreakMinutes = request.BreakMinutes ?? 0;
        template.ColorHex = string.IsNullOrEmpty(request.ColorHex) ? DefaultColor : request.ColorHex;
        template.NightSurchargeApplicable = request.NightSurchargeApplicable ?? true;
        template.IsOnCall = request.IsOnCall ?? false;
        template.IsActive = request.IsActive ?? true;
        if (existing is null)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            templates.Update(template);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RosterViews.TemplateOf(template);
    }
}
