// <copyright file="PrivacyDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Composes the data protection documents from the data of the company, in the language of the request.</summary>
/// <param name="activities">The processing activities.</param>
/// <param name="subjects">The appointed subjects.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="protector">The field protection.</param>
/// <param name="translator">The translator.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class PrivacyDocuments(
    IRepository<AssociationProcessingActivity> activities,
    IRepository<AssociationPrivacySubject> subjects,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ISecretProtector protector,
    ITranslator translator,
    TimeProvider timeProvider)
{
    private const string Group = "association_privacy.";

    private static readonly string[] Columns =
        ["name", "version", "purposes", "legal_bases", "data_subjects", "data_categories", "special_categories", "recipients", "transfers_outside_eu", "retention", "security_measures", "finalized_at"];

    /// <summary>Builds the register of the versions in force.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register.</returns>
    public async Task<ProcessingRegisterDto> RegisterAsync(CancellationToken cancellationToken)
    {
        var current = (await activities.ListAsync(a => a.Status == AssociationProcessingActivity.FinalStatus, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.Name, StringComparer.Ordinal)
            .ThenBy(a => a.Id)
            .ToList();
        var yes = await TextAsync("yes", "yes", cancellationToken).ConfigureAwait(false);
        var no = await TextAsync("no", "no", cancellationToken).ConfigureAwait(false);
        var bases = await LegalBasesAsync(cancellationToken).ConfigureAwait(false);
        List<string> headers = [];
        foreach (var column in Columns)
        {
            headers.Add(await TextAsync("register_columns." + column, column, cancellationToken).ConfigureAwait(false));
        }

        List<IReadOnlyList<string>> rows = [.. current.Select(a => Row(a, bases, yes, no))];
        var controller = await ControllerAsync(cancellationToken).ConfigureAwait(false);
        var dpo = await SubjectAsync("dpo", cancellationToken).ConfigureAwait(false);
        return new ProcessingRegisterDto(
            await TextAsync("register_title", "Register of processing activities", cancellationToken).ConfigureAwait(false),
            controller,
            dpo,
            headers,
            rows,
            await WarningAsync(cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Composes the privacy notice of an activity.</summary>
    /// <param name="activity">The activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice.</returns>
    public Task<GeneratedPrivacyDocumentDto> NoticeAsync(AssociationProcessingActivity activity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(activity);
        return NoticeCoreAsync(activity, cancellationToken);
    }

    /// <summary>Composes the letter of appointment of a processor, a data protection officer or an authorized person.</summary>
    /// <param name="subject">The appointed subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The letter.</returns>
    public Task<GeneratedPrivacyDocumentDto> AppointmentAsync(AssociationPrivacySubject subject, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subject);
        return AppointmentCoreAsync(subject, cancellationToken);
    }

    private static string Join(IEnumerable<string>? values) => values is null ? string.Empty : string.Join("; ", values);

    private static IReadOnlyList<string> Row(AssociationProcessingActivity activity, Dictionary<string, string> bases, string yes, string no) =>
    [
        activity.Name,
        activity.Version.ToString(CultureInfo.InvariantCulture),
        Join(activity.Purposes),
        Join(activity.LegalBases?.Select(b => bases.GetValueOrDefault(b, b))),
        Join(activity.DataSubjects),
        Join(activity.DataCategories),
        activity.SpecialCategories ? yes : no,
        Join(activity.Recipients),
        activity.TransfersOutsideEu ?? string.Empty,
        activity.Retention,
        activity.SecurityMeasures ?? string.Empty,
        activity.FinalizedAt?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty,
    ];

    private static string Card(params string?[] parts) => string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));

    private async Task<GeneratedPrivacyDocumentDto> NoticeCoreAsync(AssociationProcessingActivity activity, CancellationToken cancellationToken)
    {
        var controller = await ControllerAsync(cancellationToken).ConfigureAwait(false);
        var dpo = await SubjectAsync("dpo", cancellationToken).ConfigureAwait(false);
        var bases = await LegalBasesAsync(cancellationToken).ConfigureAwait(false);
        List<PrivacyDocumentSectionDto> sections = [];

        async Task AddAsync(string key, string fallback, string text) =>
            sections.Add(new PrivacyDocumentSectionDto(await TextAsync("notice." + key, fallback, cancellationToken).ConfigureAwait(false), text));

        await AddAsync("controller", "Controller", Card(controller.Name, controller.Address, controller.Email)).ConfigureAwait(false);
        if (dpo is not null)
        {
            await AddAsync("dpo", "Data protection officer", Card(dpo.Name, dpo.Email)).ConfigureAwait(false);
        }

        await AddAsync("purposes", "Purposes", string.Join('\n', (activity.Purposes ?? []).Select(p => "- " + p))).ConfigureAwait(false);
        await AddAsync("legal_bases", "Legal bases", string.Join('\n', (activity.LegalBases ?? []).Select(b => "- " + bases.GetValueOrDefault(b, b)))).ConfigureAwait(false);
        await AddAsync("data", "Data", string.Join(", ", activity.DataCategories ?? [])).ConfigureAwait(false);
        var recipients = activity.Recipients is { Count: > 0 } named
            ? string.Join(", ", named)
            : await TextAsync("notice.no_recipients", "The data are not disclosed to third parties.", cancellationToken).ConfigureAwait(false);
        await AddAsync("recipients", "Recipients", recipients).ConfigureAwait(false);
        var transfers = string.IsNullOrWhiteSpace(activity.TransfersOutsideEu)
            ? await TextAsync("notice.no_transfers", "The data are not transferred outside the European Union.", cancellationToken).ConfigureAwait(false)
            : activity.TransfersOutsideEu;
        await AddAsync("transfers", "Transfers outside the European Union", transfers).ConfigureAwait(false);
        await AddAsync("retention", "Retention", activity.Retention).ConfigureAwait(false);
        var rights = await TextAsync("notice.rights_text", "You can ask the controller for access, rectification, erasure, restriction, portability and object to the processing, and complain to the supervisory authority.", cancellationToken).ConfigureAwait(false);
        await AddAsync("rights", "Your rights", rights).ConfigureAwait(false);
        if (activity.LegalBases?.Contains("consent", StringComparer.Ordinal) == true)
        {
            var withdrawal = await TextAsync("notice.withdrawal_text", "You can withdraw your consent at any time.", cancellationToken).ConfigureAwait(false);
            await AddAsync("withdrawal", "Withdrawal of consent", withdrawal).ConfigureAwait(false);
        }

        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = activity.Name };
        var title = await translator.TranslateAsync(Group + "notice.title", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? ("Privacy notice: " + activity.Name);
        return new GeneratedPrivacyDocumentDto(title, sections, await WarningAsync(cancellationToken).ConfigureAwait(false));
    }

    private async Task<GeneratedPrivacyDocumentDto> AppointmentCoreAsync(AssociationPrivacySubject subject, CancellationToken cancellationToken)
    {
        var controller = await ControllerAsync(cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["controller"] = controller.Name,
            ["name"] = protector.Reveal(subject.NameProtected),
        };
        var parties = await translator.TranslateAsync(Group + "appointment.parties_text", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? (controller.Name + " appoints " + protector.Reveal(subject.NameProtected) + ".");
        var date = (subject.AppointedOn ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        List<PrivacyDocumentSectionDto> sections =
        [
            new(await TextAsync("appointment.parties", "Parties", cancellationToken).ConfigureAwait(false), parties),
            new(await TextAsync("appointment.scope", "Scope", cancellationToken).ConfigureAwait(false), string.IsNullOrWhiteSpace(subject.Scope) ? "-" : subject.Scope),
            new(
                await TextAsync("appointment.duties", "Duties", cancellationToken).ConfigureAwait(false),
                await TextAsync("appointment.duties_" + subject.Role, "The appointee processes personal data only on the documented instructions of the controller and keeps them confidential.", cancellationToken).ConfigureAwait(false)),
            new(await TextAsync("appointment.date", "Date of appointment", cancellationToken).ConfigureAwait(false), date),
        ];
        return new GeneratedPrivacyDocumentDto(
            await TextAsync("appointment.title_" + subject.Role, "Letter of appointment", cancellationToken).ConfigureAwait(false),
            sections,
            await WarningAsync(cancellationToken).ConfigureAwait(false));
    }

    private Task<string> WarningAsync(CancellationToken cancellationToken) =>
        TextAsync("template_warning", "Template generated from the data of the association: it is not legal advice and must be reviewed and approved by a professional before use.", cancellationToken);

    private async Task<Dictionary<string, string>> LegalBasesAsync(CancellationToken cancellationToken)
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var basis in AssociationProcessingActivity.AllowedLegalBases)
        {
            names[basis] = await TextAsync("legal_basis." + basis, basis, cancellationToken).ConfigureAwait(false);
        }

        return names;
    }

    private async Task<PrivacyControllerIdentityDto> ControllerAsync(CancellationToken cancellationToken)
    {
        if (await SubjectAsync("controller", cancellationToken).ConfigureAwait(false) is { } appointed)
        {
            return appointed;
        }

        var tenantId = tenantProvider.TenantId ?? throw AssociationErrors.CapabilityForbidden();
        var company = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return new PrivacyControllerIdentityDto(company?.LegalName ?? string.Empty, Address: null, Email: null);
    }

    private async Task<PrivacyControllerIdentityDto?> SubjectAsync(string role, CancellationToken cancellationToken)
    {
        var appointed = (await subjects.ListAsync(s => s.Role == role && s.EndedOn == null, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.Id)
            .FirstOrDefault();
        return appointed is null
            ? null
            : new PrivacyControllerIdentityDto(
                protector.Reveal(appointed.NameProtected) ?? string.Empty,
                protector.Reveal(appointed.AddressProtected),
                protector.Reveal(appointed.EmailProtected));
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(Group + key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;
}
