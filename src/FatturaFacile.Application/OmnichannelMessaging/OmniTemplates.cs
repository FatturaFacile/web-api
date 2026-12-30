// <copyright file="OmniTemplates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The rules of the message templates.</summary>
/// <param name="templates">The templates.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OmniTemplates(IRepository<OmniMessageTemplate> templates, IRepository<OmniMessagingAccount> accounts, IMapper mapper)
{
    /// <summary>Applies the sent members to a template; the account is not changed.</summary>
    /// <param name="template">The template.</param>
    /// <param name="input">The members.</param>
    public static void Apply(OmniMessageTemplate template, OmniTemplateInput input)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(input);
        template.TemplateCode = input.TemplateCode ?? template.TemplateCode;
        template.ExternalTemplateName = input.HasExternalTemplateName ? input.ExternalTemplateName : template.ExternalTemplateName;
        template.Category = input.Category ?? template.Category;
        template.LocaleCode = input.LocaleCode ?? template.LocaleCode;
        template.HeaderMediaType = input.HeaderMediaType ?? template.HeaderMediaType;
        template.BodyText = input.BodyText ?? template.BodyText;
        template.PlaceholdersJson = input.HasBodyPlaceholdersSchema ? OmniTemplateText.Store(input.BodyPlaceholdersSchema) : template.PlaceholdersJson;
        template.ButtonsJson = input.HasInteractiveButtons ? OmniTemplateText.Store(input.InteractiveButtons) : template.ButtonsJson;
        template.ApprovalStatus = input.ApprovalStatus ?? template.ApprovalStatus;
        template.IsActive = input.IsActive ?? template.IsActive;
    }

    /// <summary>Gets a tracked template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    /// <exception cref="EntityNotFoundException">The tenant has no such template.</exception>
    public async Task<OmniMessageTemplate> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } ? row : throw OmniErrors.TemplateNotFound();
    }

    /// <summary>Maps templates with the channel of their accounts.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public async Task<IReadOnlyList<OmniTemplateDto>> PresentAsync(IReadOnlyList<OmniMessageTemplate> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(r => r.AccountId).Distinct().ToArray();
        var channels = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id, a => a.ChannelType);
        return [.. rows.Select(r => mapper.Map<OmniTemplateDto>(r) with { ChannelType = channels.GetValueOrDefault(r.AccountId) })];
    }

    /// <summary>Refuses a second template with the same account, code and language.</summary>
    /// <param name="template">The template about to be saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">A template with the same key exists.</exception>
    public Task EnsureUniqueAsync(OmniMessageTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return EnsureUniqueCoreAsync(template, cancellationToken);
    }

    private async Task EnsureUniqueCoreAsync(OmniMessageTemplate template, CancellationToken cancellationToken)
    {
        var (id, account, code, locale) = (template.Id, template.AccountId, template.TemplateCode, template.LocaleCode);
        if (await templates.AnyAsync(t => t.Id != id && t.AccountId == account && t.TemplateCode == code && t.LocaleCode == locale, cancellationToken).ConfigureAwait(false))
        {
            throw OmniErrors.DuplicateTemplate();
        }
    }

}
