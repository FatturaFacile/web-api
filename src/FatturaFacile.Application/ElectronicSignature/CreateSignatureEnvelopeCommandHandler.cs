// <copyright file="CreateSignatureEnvelopeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="CreateSignatureEnvelopeCommand"/>. The compliance rules are enforced here, not in the UI: a document cannot be
/// sent for a tier lower than its policy requires, and the built-in engine refuses the qualified tier.
/// </summary>
/// <param name="envelopes">The envelopes.</param>
/// <param name="recipients">The recipients.</param>
/// <param name="documents">The sources of the business documents.</param>
/// <param name="factory">The recipient rules.</param>
/// <param name="storage">The document storage.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="policy">The policy resolver.</param>
/// <param name="providers">The provider resolver.</param>
/// <param name="sender">The sender of envelopes.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateSignatureEnvelopeCommandHandler(
    IRepository<SignatureEnvelope> envelopes,
    IRepository<SignatureRecipient> recipients,
    SignableDocumentRegistry documents,
    SignatureRecipientFactory factory,
    SignatureStorage storage,
    SignatureAuditTrail audit,
    SignaturePolicyResolver policy,
    SignatureProviderResolver providers,
    SignatureEnvelopeSender sender,
    SignaturePresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<CreateSignatureEnvelopeCommand, SignatureEnvelopeDto>
{
    /// <inheritdoc/>
    public Task<SignatureEnvelopeDto> Handle(CreateSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string DefaultLocale(string? requested) =>
        (LocaleCode.ResolveBestMatch(requested) ?? LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default).Value;

    private static IReadOnlyList<int> ReminderDaysOf(CreateSignatureEnvelopeCommand request, SignatureTemplate? template)
    {
        if (request.ReminderDays is { Count: > 0 } requested)
        {
            return [.. requested];
        }

        var fromTemplate = SignatureJson.ReadNumbers(template?.ReminderDaysJson);
        return fromTemplate.Count > 0 ? fromTemplate : SignatureDefaults.DefaultReminderDays;
    }

    private async Task<SignatureEnvelopeDto> HandleCoreAsync(CreateSignatureEnvelopeCommand request, CancellationToken cancellationToken)
    {
        var type = request.SignableType!;
        var level = request.RequiredLevel!;
        var template = request.TemplateId is { } templateId ? await policy.RequireAsync(templateId, type, cancellationToken).ConfigureAwait(false) : null;
        var routing = string.IsNullOrEmpty(request.RoutingMode) ? template?.RoutingMode ?? SignatureRoutingModes.Sequential : request.RoutingMode;
        var locale = DefaultLocale(request.Locale);
        var config = await providers.ResolveAsync(request.ProviderConfigId ?? template?.ProviderConfigId, request.Jurisdiction!, cancellationToken).ConfigureAwait(false);
        var document = await ResolveDocumentAsync(request, type, locale, cancellationToken).ConfigureAwait(false);
        await EnsureNoOpenEnvelopeAsync(type, request.SignableId, cancellationToken).ConfigureAwait(false);
        var minimum = SignaturePolicyResolver.Stronger((await policy.ResolveAsync(type, document.Amount, cancellationToken).ConfigureAwait(false)).MinimumLevel, template?.RequiredLevel);
        if (!SignatureLevels.Satisfies(level, minimum))
        {
            throw SignatureErrors.LevelBelowPolicy(minimum);
        }

        if (string.Equals(level, SignatureLevels.Feq, StringComparison.Ordinal))
        {
            throw SignatureErrors.LevelNotSupported(level);
        }

        if (document.Content.Length > SignatureDefaults.MaxDocumentBytes)
        {
            throw SignatureErrors.DocumentTooLarge();
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var days = Math.Clamp(request.ExpirationDays ?? template?.ExpirationDays ?? SignatureDefaults.DefaultExpirationDays, 1, SignatureDefaults.MaxExpirationDays);
        var envelope = new SignatureEnvelope
        {
            SignableType = type,
            SignableId = request.SignableId,
            VerificationCode = await NewCodeAsync(cancellationToken).ConfigureAwait(false),
            Title = (request.Title ?? document.Title).Trim(),
            Subject = request.Subject,
            Message = request.Message,
            RequiredLevel = level,
            Jurisdiction = request.Jurisdiction!,
            RoutingMode = routing,
            Status = SignatureEnvelopeStatuses.Draft,
            ProviderConfigId = config?.Id,
            Provider = SignatureProviders.Native,
            Locale = locale,
            DocumentFormat = document.Format,
            FileName = document.FileName,
            OriginalSha256 = SignatureDocuments.Sha256(document.Content.Span),
            ExpiresAt = request.ExpiresAt ?? now.AddDays(days),
        };
        var parts = factory.Build(envelope.Id, request.Recipients!, level, routing, document.Format);
        envelope.MetadataJson = SignatureJson.Write(new SignatureEnvelopeMetadata
        {
            ReminderDays = ReminderDaysOf(request, template),
            Amount = document.Amount,
            Currency = document.Currency,
            TemplateId = template?.Id,
            Sandbox = config?.IsSandbox ?? false,
        });
        envelope.OriginalPath = storage.DirectoryOf(envelope.Id) + "/original." + SignatureDocuments.OriginalExtension(document.Format);
        await storage.PutAsync(envelope.OriginalPath, document.Content, cancellationToken).ConfigureAwait(false);
        try
        {
            await envelopes.AddAsync(envelope, cancellationToken).ConfigureAwait(false);
            foreach (var recipient in parts)
            {
                await recipients.AddAsync(recipient, cancellationToken).ConfigureAwait(false);
            }

            _ = await audit.RecordAsync(
                envelope.Id,
                SignatureAuditEvents.EnvelopeCreated,
                SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent),
                recipientId: null,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["level"] = level,
                    ["jurisdiction"] = envelope.Jurisdiction,
                    ["provider"] = envelope.Provider,
                    ["routing"] = routing,
                    ["recipients"] = parts.Count,
                },
                envelope.OriginalSha256,
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (request.Send)
            {
                await sender.SendAsync(envelope, SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent), cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch
        {
            await storage.DeleteAsync(envelope.OriginalPath).ConfigureAwait(false);
            throw;
        }

        return await presenter.DetailAsync(envelope, cancellationToken).ConfigureAwait(false);
    }

    private async Task<SignableDocument> ResolveDocumentAsync(CreateSignatureEnvelopeCommand request, string type, string locale, CancellationToken cancellationToken)
    {
        if (string.Equals(type, SignableTypes.Upload, StringComparison.Ordinal))
        {
            var upload = request.File ?? throw SignatureErrors.FileRequired();
            var name = Path.GetFileName(upload.FileName);
            return new SignableDocument(
                upload.Content,
                Path.GetFileNameWithoutExtension(name),
                request.Amount,
                request.Currency,
                SignatureDocuments.FormatOf(name, upload.Content.Span),
                name);
        }

        return await documents.FindAsync(type, request.SignableId!.Value, locale, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureNoOpenEnvelopeAsync(string type, Guid? signableId, CancellationToken cancellationToken)
    {
        if (string.Equals(type, SignableTypes.Upload, StringComparison.Ordinal) || signableId is null)
        {
            return;
        }

        string[] openStatuses = [SignatureEnvelopeStatuses.Draft, SignatureEnvelopeStatuses.Pending, SignatureEnvelopeStatuses.PartiallySigned];
        var open = await envelopes.AnyAsync(e => e.SignableType == type && e.SignableId == signableId && openStatuses.Contains(e.Status), cancellationToken).ConfigureAwait(false);
        if (open)
        {
            throw SignatureErrors.EnvelopeAlreadyOpen();
        }
    }

    private async Task<string> NewCodeAsync(CancellationToken cancellationToken)
    {
        string code;
        do
        {
            code = SignatureDocuments.NewVerificationCode();
        }
        while (await envelopes.AnyAsync(e => e.VerificationCode == code, cancellationToken).ConfigureAwait(false));

        return code;
    }
}
