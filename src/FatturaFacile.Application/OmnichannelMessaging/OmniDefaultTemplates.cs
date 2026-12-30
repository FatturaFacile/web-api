// <copyright file="OmniDefaultTemplates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Gives a new account the standard utility templates in every supported language, from the seeded translations.</summary>
/// <param name="templates">The templates.</param>
/// <param name="translator">The translator.</param>
public sealed class OmniDefaultTemplates(IRepository<OmniMessageTemplate> templates, ITranslator translator)
{
    private static readonly (string Code, string Category, string Header, (string Key, string Source)[] Placeholders, (string Id, string Label)[] Buttons)[] Catalog =
    [
        ("invoice_qr_bill_dispatch", OmniMessageCategories.Utility, OmniHeaderMediaTypes.DocumentPdf,
            [("customer", "contact.first_name"), ("number", "entity.number"), ("amount", "entity.total"), ("due_date", "entity.due_date"), ("company", "tenant.name")],
            [("PAY_NOW_TWINT_STRIPE", "pay_now")]),
        ("appointment_reminder", OmniMessageCategories.Utility, OmniHeaderMediaTypes.None,
            [("customer", "contact.first_name"), ("title", "entity.title"), ("date", "entity.date"), ("time", "entity.time")],
            [("CONFIRM_APPOINTMENT", "confirm"), ("RESCHEDULE_APPOINTMENT", "reschedule")]),
        ("order_ready_pickup", OmniMessageCategories.Utility, OmniHeaderMediaTypes.None,
            [("customer", "contact.first_name"), ("number", "entity.number"), ("company", "tenant.name")],
            [("CONFIRM_ORDER", "confirm")]),
        ("otp_verification", OmniMessageCategories.Authentication, OmniHeaderMediaTypes.None,
            [("code", "otp.code"), ("company", "tenant.name")],
            []),
    ];

    /// <summary>Adds the templates of a new account (saved with the unit of work).</summary>
    /// <param name="accountId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ProvisionAsync(Guid accountId, CancellationToken cancellationToken)
    {
        foreach (var (code, category, header, fields, actions) in Catalog)
        {
            foreach (var locale in LocaleCode.Supported)
            {
                List<OmniPlaceholder> placeholders = [];
                foreach (var (key, source) in fields)
                {
                    var label = await TextAsync("placeholders." + key, locale, cancellationToken).ConfigureAwait(false);
                    placeholders.Add(new OmniPlaceholder(placeholders.Count + 1, key, label, source));
                }

                List<OmniButton> buttons = [];
                foreach (var (id, key) in actions)
                {
                    var label = await TextAsync("buttons." + key, locale, cancellationToken).ConfigureAwait(false);
                    buttons.Add(new OmniButton(id, "quick_reply", label, Url: null));
                }

                var template = new OmniMessageTemplate
                {
                    AccountId = accountId,
                    TemplateCode = code,
                    ExternalTemplateName = "ff_" + code + "_" + locale.Value.Replace('-', '_').ToLowerInvariant(),
                    Category = category,
                    LocaleCode = locale.Value,
                    HeaderMediaType = header,
                    BodyText = await TextAsync(code + ".body", locale, cancellationToken).ConfigureAwait(false),
                    PlaceholdersJson = OmniTemplateText.Store(placeholders),
                    ButtonsJson = OmniTemplateText.Store(buttons),
                    ApprovalStatus = OmniApprovalStatuses.Approved,
                };
                await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task<string> TextAsync(string key, LocaleCode locale, CancellationToken cancellationToken)
    {
        var qualified = "omnichannel.templates." + key;
        return await translator.TranslateAsync(qualified, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? qualified;
    }
}
