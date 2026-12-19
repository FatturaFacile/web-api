// <copyright file="SignatureAuditEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The events of the audit trail of a signature envelope.</summary>
public static class SignatureAuditEvents
{
    /// <summary>The envelope was created.</summary>
    public const string EnvelopeCreated = "envelope_created";

    /// <summary>The envelope was sent.</summary>
    public const string EnvelopeSent = "envelope_sent";

    /// <summary>A recipient opened the document.</summary>
    public const string DocumentViewed = "document_viewed";

    /// <summary>An identity check was started.</summary>
    public const string ChallengeSent = "challenge_sent";

    /// <summary>An identity check failed.</summary>
    public const string ChallengeFailed = "challenge_failed";

    /// <summary>A recipient gave the consents.</summary>
    public const string ConsentGiven = "consent_given";

    /// <summary>A recipient was identified.</summary>
    public const string IdentityVerified = "identity_verified";

    /// <summary>A recipient signed.</summary>
    public const string RecipientSigned = "recipient_signed";

    /// <summary>A recipient declined.</summary>
    public const string RecipientDeclined = "recipient_declined";

    /// <summary>A reminder was sent.</summary>
    public const string ReminderSent = "reminder_sent";

    /// <summary>A provider called back.</summary>
    public const string ProviderCallback = "provider_callback";

    /// <summary>A trusted time stamp was applied.</summary>
    public const string TimestampApplied = "timestamp_applied";

    /// <summary>A graphometric signature was captured.</summary>
    public const string GraphometricCaptured = "graphometric_captured";

    /// <summary>No trusted time stamp was available.</summary>
    public const string TimestampUnavailable = "timestamp_unavailable";

    /// <summary>The signed document was sealed.</summary>
    public const string EnvelopeSealed = "envelope_sealed";

    /// <summary>Everyone has signed.</summary>
    public const string EnvelopeCompleted = "envelope_completed";

    /// <summary>The envelope was declined.</summary>
    public const string EnvelopeDeclined = "envelope_declined";

    /// <summary>The envelope expired.</summary>
    public const string EnvelopeExpired = "envelope_expired";

    /// <summary>The envelope was voided.</summary>
    public const string EnvelopeCancelled = "envelope_cancelled";

    /// <summary>A document was downloaded.</summary>
    public const string DocumentDownloaded = "document_downloaded";

    /// <summary>The signed document was archived.</summary>
    public const string DocumentArchived = "document_archived";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [EnvelopeCreated, EnvelopeSent, DocumentViewed, ChallengeSent, ChallengeFailed, ConsentGiven, IdentityVerified, RecipientSigned, RecipientDeclined, ReminderSent, ProviderCallback, TimestampApplied, GraphometricCaptured, TimestampUnavailable, EnvelopeSealed, EnvelopeCompleted, EnvelopeDeclined, EnvelopeExpired, EnvelopeCancelled, DocumentDownloaded, DocumentArchived];
}
