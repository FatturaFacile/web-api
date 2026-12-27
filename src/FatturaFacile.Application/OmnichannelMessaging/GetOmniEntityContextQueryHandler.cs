// <copyright file="GetOmniEntityContextQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniEntityContextQuery"/>.</summary>
/// <param name="entities">The linked records.</param>
/// <param name="threads">The conversations.</param>
/// <param name="messages">The messages.</param>
/// <param name="templates">The templates.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="presenter">The conversation views.</param>
/// <param name="templateViews">The template views.</param>
/// <param name="paymentLinks">The payment links.</param>
/// <param name="country">The company country.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOmniEntityContextQueryHandler(
    OmniEntities entities,
    IRepository<OmniConversationThread> threads,
    IRepository<OmniMessage> messages,
    IRepository<OmniMessageTemplate> templates,
    IRepository<OmniMessagingAccount> accounts,
    OmniThreads presenter,
    OmniTemplates templateViews,
    OmniPaymentLinks paymentLinks,
    OmniTenantCountry country,
    IMapper mapper) : IRequestHandler<GetOmniEntityContextQuery, OmniEntityContextDto>
{
    private const int MessageCount = 100;

    /// <inheritdoc/>
    public Task<OmniEntityContextDto> Handle(GetOmniEntityContextQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, string> Suggested(OmniSuggestedSource source)
    {
        Dictionary<string, string> values = [with(StringComparer.Ordinal)];
        foreach (var placeholder in source.Schema)
        {
            var value = placeholder.Source is { } key ? source.Entity.Values.GetValueOrDefault(key) : null;
            if (!string.IsNullOrWhiteSpace(value))
            {
                values[placeholder.Index.ToString(CultureInfo.InvariantCulture)] = value;
            }
        }

        return values;
    }

    private async Task<OmniEntityContextDto> HandleCoreAsync(GetOmniEntityContextQuery request, CancellationToken cancellationToken)
    {
        var entity = await entities.FindAsync(request.EntityType, request.EntityId, cancellationToken).ConfigureAwait(false)
            ?? throw OmniErrors.EntityNotFound();
        var thread = await ThreadAsync(entity, cancellationToken).ConfigureAwait(false);
        var history = thread is null ? [] : await messages.ListAsync(m => m.ThreadId == thread.Id, cancellationToken).ConfigureAwait(false);
        var usable = await TemplatesAsync(entity, cancellationToken).ConfigureAwait(false);
        var company = await country.GetAsync(cancellationToken).ConfigureAwait(false);
        return new OmniEntityContextDto
        {
            Thread = thread is null ? null : (await presenter.PresentAsync([thread], cancellationToken).ConfigureAwait(false))[0],
            Messages = [.. history.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).Take(MessageCount).Reverse().Select(mapper.Map<OmniMessageDto>)],
            RecipientPhone = OmniPhoneNumbers.Normalize(entity.Phone, company),
            ContactName = entity.ContactName,
            DocumentAvailable = OmniAttachments.Supports(entity.Type),
            PaymentLinkAvailable = await paymentLinks.AvailableAsync(entity, cancellationToken).ConfigureAwait(false),
            Variables = usable.Count > 0 ? usable[0].SuggestedVariables : new Dictionary<string, string>(StringComparer.Ordinal),
            Templates = usable,
        };
    }

    private async Task<OmniConversationThread?> ThreadAsync(OmniEntity entity, CancellationToken cancellationToken)
    {
        var (type, id, contact) = (entity.Type, entity.Id, entity.ContactId);
        var rows = await threads.ListAsync(
            t => (t.LinkedEntityType == type && t.LinkedEntityId == id) || (contact != null && t.ContactId == contact),
            cancellationToken).ConfigureAwait(false);
        return rows
            .OrderByDescending(t => t.LinkedEntityId == id)
            .ThenByDescending(t => t.LastMessageAt)
            .FirstOrDefault();
    }

    private async Task<IReadOnlyList<OmniSuggestedTemplateDto>> TemplatesAsync(OmniEntity entity, CancellationToken cancellationToken)
    {
        var active = (await accounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToArray();
        var rows = (await templates.ListAsync(t => t.IsActive && t.ApprovalStatus == OmniApprovalStatuses.Approved && active.Contains(t.AccountId), cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.TemplateCode, StringComparer.Ordinal)
            .ThenBy(t => t.LocaleCode, StringComparer.Ordinal)
            .ToList();
        var views = await templateViews.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
        return [.. views.Select(v => new OmniSuggestedTemplateDto(v, Suggested(new OmniSuggestedSource(v.BodyPlaceholdersSchema, entity))))];
    }
}
