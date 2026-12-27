// <copyright file="DispatchOmniMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>
/// Handles <see cref="DispatchOmniMessageCommand"/>: resolves record, recipient and values, checks the telecom rules, then sends once. A
/// transactional message the provider refuses falls back to SMS.
/// </summary>
/// <param name="templates">The templates.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="threads">The conversations.</param>
/// <param name="entities">The linked records.</param>
/// <param name="conversations">The conversation rules.</param>
/// <param name="compliance">The compliance rules.</param>
/// <param name="paymentLinks">The payment links.</param>
/// <param name="attachments">The documents.</param>
/// <param name="requests">The provider requests.</param>
/// <param name="outbox">The outgoing messages.</param>
/// <param name="fallback">The SMS fallback.</param>
/// <param name="media">The download tokens.</param>
/// <param name="country">The company country.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DispatchOmniMessageCommandHandler(
    OmniTemplates templates,
    IRepository<OmniMessagingAccount> accounts,
    IRepository<OmniConversationThread> threads,
    OmniEntities entities,
    OmniConversations conversations,
    OmniCompliance compliance,
    OmniPaymentLinks paymentLinks,
    OmniAttachments attachments,
    OmniSendRequests requests,
    OmniOutbox outbox,
    OmniFallback fallback,
    OmniMediaToken media,
    OmniTenantCountry country,
    IMapper mapper) : IRequestHandler<DispatchOmniMessageCommand, OmniMessageDto>
{
    private const string PaymentLinkSource = "entity.payment_link";
    private const string LiteralSource = "literal:";
    private static readonly TimeSpan DocumentLifetime = TimeSpan.FromDays(1);

    /// <inheritdoc/>
    public Task<OmniMessageDto> Handle(DispatchOmniMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input!, request.PublicBase, cancellationToken);
    }

    private static IReadOnlyList<string> Values(OmniMessageTemplate template, DispatchOmniMessageInput input, OmniEntity entity, string? link)
    {
        var schema = OmniTemplateText.Read<OmniPlaceholder>(template.PlaceholdersJson).GroupBy(p => p.Index).ToDictionary(g => g.Key, g => g.First());
        List<string> values = [];
        foreach (var number in OmniTemplateText.Placeholders(template.BodyText))
        {
            var value = input.Variables?.GetValueOrDefault(number.ToString(CultureInfo.InvariantCulture));
            if (string.IsNullOrWhiteSpace(value))
            {
                value = Resolve(schema.GetValueOrDefault(number)?.Source, entity, link);
            }

            values.Add(string.IsNullOrWhiteSpace(value) ? throw OmniErrors.MissingVariables() : value);
        }

        return values;
    }

    private static void EnsureSendable(OmniMessageTemplate template, OmniMessagingAccount? own, OmniMessagingAccount? account)
    {
        var approved = template.IsActive && string.Equals(template.ApprovalStatus, OmniApprovalStatuses.Approved, StringComparison.Ordinal);
        if (!approved || own is null || account is not { IsActive: true, IsDeleted: false })
        {
            throw OmniErrors.TemplateUnusable();
        }

        if (!string.Equals(own.ChannelType, account.ChannelType, StringComparison.Ordinal))
        {
            throw OmniErrors.ChannelMismatch();
        }
    }

    private static string? Resolve(string? source, OmniEntity entity, string? link) => source switch
    {
        null => null,
        PaymentLinkSource => link,
        _ when source.StartsWith(LiteralSource, StringComparison.Ordinal) => source[LiteralSource.Length..],
        _ => entity.Values.GetValueOrDefault(source),
    };

    private static string Payload(OmniMessageTemplate template, IReadOnlyList<string> values, IReadOnlyList<OmniButton> buttons) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["template_code"] = template.TemplateCode,
            ["external_template_name"] = template.ExternalTemplateName,
            ["language"] = Language(template.LocaleCode),
            ["template_parameters"] = values,
            ["buttons"] = buttons.Select(b => new Dictionary<string, string?>(StringComparer.Ordinal) { ["id"] = b.Id, ["type"] = b.Type, ["label"] = b.Label, ["url"] = b.Url }),
        });

    private static string Language(string locale) => locale.Split(['-', '_'])[0];

    private async Task<OmniMessageDto> HandleCoreAsync(DispatchOmniMessageInput input, Uri publicBase, CancellationToken cancellationToken)
    {
        var (template, account) = await ResolveAsync(input, cancellationToken).ConfigureAwait(false);
        var entity = await entities.FindAsync(input.EntityType!, input.EntityId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw OmniErrors.EntityNotFound();
        var recipient = await RecipientAsync(account, entity, input.RecipientPhone, cancellationToken).ConfigureAwait(false);

        var transactional = !string.Equals(template.Category, OmniMessageCategories.Marketing, StringComparison.Ordinal);
        var probe = new OmniConversationThread { ContactId = recipient.ContactId, RecipientPhoneE164 = recipient.Phone, RecipientTelegramChatId = recipient.ChatId };
        var report = await compliance.CheckAsync(probe, account, transactional, hasRelationship: true, cancellationToken).ConfigureAwait(false);
        if (report.Decision.Reason is { } reason)
        {
            throw OmniErrors.Blocked(reason);
        }

        var document = input.AttachPdf || string.Equals(template.HeaderMediaType, OmniHeaderMediaTypes.DocumentPdf, StringComparison.Ordinal);
        if (document && !OmniAttachments.Supports(entity.Type))
        {
            throw OmniErrors.DocumentUnavailable();
        }

        string? link = null;
        if (input.IncludePaymentLink)
        {
            link = await paymentLinks.LinkAsync(entity, publicBase, cancellationToken).ConfigureAwait(false) ?? throw OmniErrors.PaymentLinkUnavailable();
        }

        var values = Values(template, input, entity, link);
        var byNumber = OmniTemplateText.Placeholders(template.BodyText)
            .Zip(values)
            .ToDictionary(p => p.First.ToString(CultureInfo.InvariantCulture), p => (string?)p.Second, StringComparer.Ordinal);
        var body = OmniTemplateText.Render(template.BodyText, byNumber);
        if (link is not null && !body.Contains(link, StringComparison.Ordinal))
        {
            body += "\n" + link;
        }

        (string Path, string Type)? file = null;
        if (document)
        {
            file = await attachments.StoreAsync(entity, cancellationToken).ConfigureAwait(false) ?? throw OmniErrors.DocumentUnavailable();
        }

        var buttons = OmniTemplateText.Read<OmniButton>(template.ButtonsJson);
        var thread = await conversations.FindOrCreateAsync(account, recipient, cancellationToken).ConfigureAwait(false);
        var draft = new OmniMessage
        {
            TemplateId = template.Id,
            Body = body,
            Category = template.Category,
            AttachmentDocumentType = file?.Type,
            AttachmentStoragePath = file?.Path,
            PaymentLinkUrl = link,
            InteractivePayloadJson = Payload(template, values, buttons),
        };
        var (send, from) = requests.Create(thread, account, body, report.Decision.SenderOverride, publicBase);
        send = send with
        {
            TemplateName = template.ExternalTemplateName ?? template.TemplateCode,
            LanguageCode = Language(template.LocaleCode),
            TemplateParameters = values,
            Buttons = buttons,
            DocumentUrl = file is null ? null : media.Address(publicBase, draft.Id, DocumentLifetime),
            DocumentFilename = file is { } stored ? Path.GetFileName(stored.Path) : null,
        };
        var message = await outbox.SendAsync(thread, draft, account, send, from, cancellationToken).ConfigureAwait(false);
        if (string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.Failed, StringComparison.Ordinal))
        {
            _ = await fallback.EvaluateAsync(message.Id, publicBase, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<OmniMessageDto>(message);
    }

    private async Task<(OmniMessageTemplate Template, OmniMessagingAccount Account)> ResolveAsync(DispatchOmniMessageInput input, CancellationToken cancellationToken)
    {
        OmniMessageTemplate template;
        try
        {
            template = await templates.RequireAsync(input.TemplateId!.Value, cancellationToken).ConfigureAwait(false);
        }
        catch (Domain.Exceptions.EntityNotFoundException)
        {
            throw OmniErrors.TemplateUnusable();
        }

        var own = await accounts.GetByIdAsync(template.AccountId, cancellationToken).ConfigureAwait(false);
        var account = input.AccountId is { } id && id != template.AccountId
            ? await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw OmniErrors.UnknownAccount()
            : own;
        EnsureSendable(template, own, account);
        return (template, account!);
    }

    private async Task<OmniRecipient> RecipientAsync(OmniMessagingAccount account, OmniEntity entity, string? phone, CancellationToken cancellationToken)
    {
        var recipient = new OmniRecipient(Phone: null, ChatId: null, entity.ContactId, entity.Type, entity.Id);
        if (OmniChannelTypes.IsTelegram(account.ChannelType))
        {
            var contact = entity.ContactId;
            var known = contact is null
                ? []
                : await threads.ListAsync(t => t.ContactId == contact && t.RecipientTelegramChatId != null, cancellationToken).ConfigureAwait(false);
            var chat = known.OrderByDescending(t => t.LastMessageAt).FirstOrDefault()?.RecipientTelegramChatId
                ?? throw OmniErrors.TelegramChatUnknown();
            return recipient with { ChatId = chat };
        }

        var company = await country.GetAsync(cancellationToken).ConfigureAwait(false);
        var number = OmniPhoneNumbers.Normalize(string.IsNullOrWhiteSpace(phone) ? entity.Phone : phone, company)
            ?? throw new Domain.Exceptions.FieldRuleViolationException("omnichannel_invalid_phone", "recipient_phone", "The phone number is not valid.");
        return recipient with { Phone = number };
    }
}
