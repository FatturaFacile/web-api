// <copyright file="SignatureMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A message of the signature workflow, handed to <see cref="ISignatureNotifier"/>.</summary>
/// <param name="Kind">The kind: request, reminder, completed or declined.</param>
/// <param name="ToEmail">The address of the recipient, or <see langword="null"/> for the message to the sender of the envelope.</param>
/// <param name="ToName">The name of the recipient.</param>
/// <param name="OwnerUserId">The user who created the envelope, for the messages to the sender.</param>
/// <param name="Locale">The language of the message.</param>
/// <param name="Title">The title of the envelope.</param>
/// <param name="Subject">The subject chosen by the sender, if any.</param>
/// <param name="Message">The message of the sender, if any.</param>
/// <param name="Token">The secret of the signing link, for the request and the reminder; never log it.</param>
/// <param name="VerificationCode">The public verification code of the envelope.</param>
/// <param name="ExpiresAt">When the signing link expires (UTC).</param>
/// <param name="Reason">Why the recipient declined, for the declined message.</param>
public sealed record SignatureMail(
    string Kind,
    string? ToEmail,
    string ToName,
    Guid? OwnerUserId,
    string Locale,
    string Title,
    string? Subject,
    string? Message,
    string? Token,
    string VerificationCode,
    DateTime? ExpiresAt,
    string? Reason);
