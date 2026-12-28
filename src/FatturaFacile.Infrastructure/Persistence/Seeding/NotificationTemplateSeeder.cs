// <copyright file="NotificationTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>Adds the default notification e-mails in the five languages; existing rows are left as they are.</summary>
/// <param name="context">The database.</param>
public sealed class NotificationTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string Message = "<p>{{ message }}</p>";

    private static readonly (string EventKey, string Locale, string Subject, string Body)[] Templates =
    [
        ("security.login_alert", "it-CH", "Avviso di sicurezza: nuovo accesso rilevato", "<p>Ciao {{ user_name }},</p><p>È stato rilevato un nuovo accesso al tuo account.</p>"),
        ("security.login_alert", "it-IT", "Avviso di sicurezza: nuovo accesso rilevato", "<p>Ciao {{ user_name }},</p><p>È stato rilevato un nuovo accesso al tuo account.</p>"),
        ("security.login_alert", "de-CH", "Sicherheitswarnung: Neue Anmeldung erkannt", "<p>Hallo {{ user_name }},</p><p>Eine neue Anmeldung bei Ihrem Konto wurde erkannt.</p>"),
        ("security.login_alert", "fr-CH", "Alerte de sécurité : nouvelle connexion détectée", "<p>Bonjour {{ user_name }},</p><p>Une nouvelle connexion à votre compte a été détectée.</p>"),
        ("security.login_alert", "en", "Security alert: new sign-in detected", "<p>Hello {{ user_name }},</p><p>A new sign-in to your account was detected.</p>"),
        ("billing.invoice_issued", "it-CH", "Nuova fattura emessa: {{ title }}", "<p>Ciao {{ user_name }},</p>" + Message),
        ("billing.invoice_issued", "it-IT", "Nuova fattura emessa: {{ title }}", "<p>Ciao {{ user_name }},</p>" + Message),
        ("billing.invoice_issued", "de-CH", "Neue Rechnung ausgestellt: {{ title }}", "<p>Hallo {{ user_name }},</p>" + Message),
        ("billing.invoice_issued", "fr-CH", "Nouvelle facture émise : {{ title }}", "<p>Bonjour {{ user_name }},</p>" + Message),
        ("billing.invoice_issued", "en", "New invoice issued: {{ title }}", "<p>Hello {{ user_name }},</p>" + Message),
        ("workflow.approval_requested", "it-CH", "Richiesta di approvazione: {{ title }}", "<p>Ciao {{ user_name }},</p>" + Message),
        ("workflow.approval_requested", "it-IT", "Richiesta di approvazione: {{ title }}", "<p>Ciao {{ user_name }},</p>" + Message),
        ("workflow.approval_requested", "de-CH", "Genehmigung angefordert: {{ title }}", "<p>Hallo {{ user_name }},</p>" + Message),
        ("workflow.approval_requested", "fr-CH", "Approbation demandée : {{ title }}", "<p>Bonjour {{ user_name }},</p>" + Message),
        ("workflow.approval_requested", "en", "Approval requested: {{ title }}", "<p>Hello {{ user_name }},</p>" + Message),
    ];

    /// <inheritdoc/>
    public int Order => 80;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<NotificationEmailTemplate>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        foreach (var (eventKey, locale, subject, body) in Templates)
        {
            if (!existing.Exists(t => string.Equals(t.EventKey, eventKey, StringComparison.Ordinal) && string.Equals(t.Locale, locale, StringComparison.Ordinal)))
            {
                _ = context.Set<NotificationEmailTemplate>().Add(new NotificationEmailTemplate { EventKey = eventKey, Locale = locale, Subject = subject, BodyHtml = body });
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
