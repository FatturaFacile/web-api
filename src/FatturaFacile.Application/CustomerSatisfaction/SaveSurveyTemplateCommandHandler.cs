// <copyright file="SaveSurveyTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Saves a survey rule.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSurveyTemplateCommandHandler(IRepository<SurveyTemplate> templates, ITenantProvider tenantProvider, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSurveyTemplateCommand, SurveyTemplateDto>
{
    /// <inheritdoc/>
    public Task<SurveyTemplateDto> Handle(SaveSurveyTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SurveyTemplate template, SaveSurveyTemplateCommand request)
    {
        ApplyInstrument(template, request);
        ApplySending(template, request);
        ApplyTexts(template, request);
    }

    private static void ApplyInstrument(SurveyTemplate template, SaveSurveyTemplateCommand request)
    {
        template.Code = request.Code.Value ?? template.Code;
        template.Name = request.Name.Value ?? template.Name;
        template.Description = request.Description.HasValue ? request.Description.Value : template.Description;
        template.SurveyType = request.SurveyType.Value ?? template.SurveyType;
        template.TriggerEvent = request.TriggerEvent.Value ?? template.TriggerEvent;
        template.TriggerFilters = request.TriggerFilters.HasValue ? request.TriggerFilters.Value ?? new() : template.TriggerFilters;
        template.Priority = request.Priority.Value ?? template.Priority;
        template.IsActive = request.IsActive.Value ?? template.IsActive;
    }

    private static void ApplySending(SurveyTemplate template, SaveSurveyTemplateCommand request)
    {
        template.Channels = request.Channels.Value is { } channels ? [.. channels] : template.Channels;
        template.DelayHours = request.DelayHours.Value ?? template.DelayHours;
        template.CooldownDays = request.CooldownDays.Value ?? template.CooldownDays;
        template.DetractorThreshold = request.DetractorThreshold.HasValue ? request.DetractorThreshold.Value : template.DetractorThreshold;
        template.SlaHours = request.SlaHours.Value ?? template.SlaHours;
        template.AllowVoiceComment = request.AllowVoiceComment.Value ?? template.AllowVoiceComment;
    }

    private static void ApplyTexts(SurveyTemplate template, SaveSurveyTemplateCommand request)
    {
        template.Messages = request.Messages.HasValue ? request.Messages.Value ?? [with(StringComparer.Ordinal)] : template.Messages;
        template.FollowUpConfig = request.FollowUpConfig.HasValue ? request.FollowUpConfig.Value ?? [with(StringComparer.Ordinal)] : template.FollowUpConfig;
        template.Dimensions = request.Dimensions.HasValue ? request.Dimensions.Value ?? new() : template.Dimensions;
    }

    private async Task<SurveyTemplateDto> HandleCoreAsync(SaveSurveyTemplateCommand request, CancellationToken cancellationToken)
    {
        SurveyTemplate template;
        if (request.Id is { } id)
        {
            template = await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.TemplateNotFound();
        }
        else
        {
            template = new SurveyTemplate();
            template.AssignTenant(tenantProvider.TenantId);
        }

        if (request.Code.Value is { } code
            && await templates.AnyAsync(t => t.Code == code && t.Id != template.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("code", "The code has already been taken.");
        }

        Apply(template, request);
        if (request.Id is null)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            templates.Update(template);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SurveyViews.Template(template);
    }
}
