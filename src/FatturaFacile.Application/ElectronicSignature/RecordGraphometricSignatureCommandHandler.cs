// <copyright file="RecordGraphometricSignatureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="RecordGraphometricSignatureCommand"/> (Laravel "GraphometricEvidenceService::record"): the pen vectors are
/// sealed and bound to the document, the visual signature signs for the recipient and the hash of the sealed blob goes to the audit trail.
/// </summary>
/// <param name="finder">The envelope finder.</param>
/// <param name="recipients">The recipients.</param>
/// <param name="engine">The signing engine.</param>
/// <param name="vault">The vault of the biometric evidence.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordGraphometricSignatureCommandHandler(
    SignatureEnvelopeFinder finder,
    IRepository<SignatureRecipient> recipients,
    SigningEngine engine,
    SignatureBiometricVault vault,
    SignatureAuditTrail audit,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<RecordGraphometricSignatureCommand, SignatureSignResultDto>
{
    private const int MinPoints = 8;
    private const int MinDurationMs = 150;

    /// <inheritdoc/>
    public Task<SignatureSignResultDto> Handle(RecordGraphometricSignatureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureSignResultDto> HandleCoreAsync(RecordGraphometricSignatureCommand request, CancellationToken cancellationToken)
    {
        var envelope = await finder.RequireAsync(request.EnvelopeId, cancellationToken).ConfigureAwait(false);
        var recipient = await recipients.GetByIdAsync(request.RecipientId, cancellationToken).ConfigureAwait(false);
        if (recipient is null || recipient.EnvelopeId != envelope.Id)
        {
            throw SignatureErrors.RecipientNotFound();
        }

        if (!string.Equals(recipient.AuthMethod, SignatureAuthMethods.GraphometricTablet, StringComparison.Ordinal))
        {
            throw SignatureErrors.GraphometricNotRequired();
        }

        var strokes = request.Strokes!;
        var features = GraphometricAnalyzer.Features(strokes);
        if (features.Points < MinPoints || features.DurationMs < MinDurationMs)
        {
            throw SignatureErrors.GraphometricTooShort();
        }

        var link = new SigningLink(envelope, recipient);
        await engine.EnsureCanActAsync(link, cancellationToken).ConfigureAwait(false);
        var documentHash = envelope.OriginalSha256 ?? string.Empty;
        var sealedBlob = vault.Seal(recipient.Id, documentHash, clock.GetUtcNow().UtcDateTime, request.Canvas!, request.Device, strokes);
        recipient.BiometricPayload = sealedBlob;
        recipient.BiometricDocumentSha256 = documentHash;
        recipient.BiometricCapturedAt = clock.GetUtcNow().UtcDateTime;
        recipients.Update(recipient);
        var identity = request.Identity?
            .Where(pair => !string.IsNullOrEmpty(pair.Value))
            .ToDictionary(pair => pair.Key, pair => pair.Value!, StringComparer.Ordinal);
        var input = new SigningInput(request.ConsentTerms == true, request.ConsentLegal == true, "drawn", request.Image, Otp: null, identity);
        var result = await engine.SignAsync(link, input, request.Ip, request.UserAgent, cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.GraphometricCaptured,
            SignatureAuditActor.User(currentUser.UserId, request.Ip, request.UserAgent),
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["features"] = GraphometricAnalyzer.ToMetadata(features),
                ["sealed_sha256"] = SignatureDocuments.Sha256(System.Text.Encoding.UTF8.GetBytes(sealedBlob)),
                ["cipher"] = "data-protection",
            },
            documentHash,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result with { Features = features };
    }
}
