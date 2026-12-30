// <copyright file="ReplyMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CertifiedMail.Mime;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="ReplyMessageCommand"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="accounts">The mailboxes.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="connector">The mail connector.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="files">The envelope store.</param>
/// <param name="acknowledger">The taking in charge.</param>
/// <param name="views">The views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one reply, injected.")]
public sealed class ReplyMessageCommandHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<CertifiedMailAccount> accounts,
    IRepository<CertifiedMessageAttachment> attachments,
    ICertifiedMailConnector connector,
    ISecretProtector secrets,
    ICertifiedMailFileStore files,
    MessageAcknowledger acknowledger,
    CertifiedMailViews views,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReplyMessageCommand, MessageDetailDto>
{
    /// <inheritdoc/>
    public Task<MessageDetailDto> Handle(ReplyMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Hash(ReadOnlySpan<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content));

    private static List<string> Recipients(IReadOnlyList<string> requested, string? sender)
    {
        var source = requested.Count > 0 ? requested : [sender ?? string.Empty];
#pragma warning disable CA1308 // Addresses are compared lower case.
        var recipients = source.Select(a => a.Trim().ToLowerInvariant())
#pragma warning restore CA1308
            .Where(a => ReplyMessageCommandValidator.Address.IsMatch(a))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        return recipients.Count > 0 ? recipients : throw CertifiedMailErrors.ReplyWithoutRecipient();
    }

    private async Task<MessageDetailDto> HandleCoreAsync(ReplyMessageCommand request, CancellationToken cancellationToken)
    {
        var original = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        var account = await accounts.GetByIdAsync(original.AccountId, cancellationToken).ConfigureAwait(false);
        if (account is not { IsActive: true })
        {
            throw CertifiedMailErrors.AccountInactive();
        }

        var now = clock.UtcNow;
        var recipients = Recipients(request.ToAddresses, original.FromAddress);
        var domain = account.Address[(account.Address.IndexOf('@', StringComparison.Ordinal) + 1)..];
        var messageId = $"{Guid.CreateVersion7()}@{(domain.Length > 0 ? domain : "fatturafacile.local")}";
        var source = MimeMessageWriter.Write(
            messageId,
            account.Address,
            recipients,
            request.Subject!,
            request.Body!,
            request.Attachments,
            original.ThreadId ?? original.MessageId,
            now);
        var mail = new OutboundMail(messageId, account.Address, recipients, request.Subject!, request.Body!, request.Attachments, source);
        await SendAsync(account, mail, cancellationToken).ConfigureAwait(false);

        // Nothing is stored for a message that was not handed over.
        var sent = new CertifiedMessage
        {
            AccountId = account.Id,
            MessageId = messageId,
            ThreadId = messageId,
            Direction = CertifiedMailVocabulary.Outbound,
            ProviderType = account.ProviderType,
            Subject = request.Subject,
            FromAddress = account.Address,
            ToAddresses = CertifiedMailJson.Write(recipients),
            SentAt = now,
            ReceivedAt = now,
            BodyText = request.Body,
            Language = original.Language,
            CaseReference = original.CaseReference,
            IssuingAuthority = original.IssuingAuthority,
            CustomerId = original.CustomerId,
            SupplierId = original.SupplierId,
            EmployeeId = original.EmployeeId,
            LegalCaseId = original.LegalCaseId,
            ProjectId = original.ProjectId,
            LinkMethod = original.LinkMethod,
            TriageStatus = CertifiedMailVocabulary.Archived,
            AssignedUserId = currentUser.UserId,
            PreservationState = account.AutoArchive ? CertifiedMailVocabulary.PreservationPending : CertifiedMailVocabulary.PreservationNone,
        };
        await StoreAsync(sent, original.TenantId!.Value, source, request.Attachments, cancellationToken).ConfigureAwait(false);
        await messages.AddAsync(sent, cancellationToken).ConfigureAwait(false);
        if (CertifiedMailVocabulary.OpenTriage.Contains(original.TriageStatus, StringComparer.Ordinal))
        {
            original.TriageStatus = CertifiedMailVocabulary.Replied;
        }

        // Answering an act is taking charge of it: the escalation stops.
        _ = await acknowledger.AcknowledgeAsync(original, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(sent.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task SendAsync(CertifiedMailAccount account, OutboundMail mail, CancellationToken cancellationToken)
    {
        try
        {
            await connector.SendAsync(MailboxSettingsFactory.Create(account, secrets), mail, cancellationToken).ConfigureAwait(false);
        }
        catch (CertifiedMailConnectionException)
        {
            throw CertifiedMailErrors.SendFailed();
        }
    }

    private async Task StoreAsync(CertifiedMessage sent, Guid tenantId, byte[] source, IReadOnlyList<OutboundAttachment> parts, CancellationToken cancellationToken)
    {
        var folder = $"certified-mail/{tenantId:N}/{sent.Id:N}/";
        sent.EmlPath = folder + "message.eml";
        sent.EmlSha256 = Hash(source);
        await files.SaveAsync(sent.EmlPath, source, cancellationToken).ConfigureAwait(false);
        foreach (var part in parts)
        {
            // The stored name is generated: the file name of the request is only shown.
            var path = $"{folder}{Guid.CreateVersion7():N}";
            await files.SaveAsync(path, part.Content, cancellationToken).ConfigureAwait(false);
            await attachments.AddAsync(
                new CertifiedMessageAttachment
                {
                    MessageId = sent.Id,
                    FileName = part.Name.Length > 255 ? part.Name[..255] : part.Name,
                    MimeType = part.MimeType.Length > 120 ? part.MimeType[..120] : part.MimeType,
                    SizeBytes = part.Content.Length,
                    Sha256 = Hash(part.Content.Span),
                    StoragePath = path,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
