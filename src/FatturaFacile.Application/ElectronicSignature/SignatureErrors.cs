// <copyright file="SignatureErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The business errors of the electronic signature module.</summary>
public static class SignatureErrors
{
    /// <summary>Creates the error of a signing link that is unknown.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException LinkInvalid() => new("signature_link_invalid", "The signing link is not valid.", parameters: null);

    /// <summary>Creates the error of an envelope that does not exist or belongs to another company.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EnvelopeNotFound() => new("signature_envelope_not_found", "Signature envelope not found.", parameters: null);

    /// <summary>Creates the error of a recipient that is not in the envelope.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException RecipientNotFound() => new("signature_recipient_not_found", "Recipient not found.", parameters: null);

    /// <summary>Creates the error of a document that is gone from the storage or of a kind that cannot be downloaded.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DocumentNotFound() => new("signature_document_not_found", "The document was not found.", parameters: null);

    /// <summary>Creates the error of a link that no longer works because the envelope expired.</summary>
    /// <returns>The error.</returns>
    public static GoneException EnvelopeExpired() => new("signature_envelope_expired", "The signature request has expired.");

    /// <summary>Creates the error of a link whose envelope is over.</summary>
    /// <returns>The error.</returns>
    public static GoneException LinkClosed() => new("signature_envelope_closed", "The signature request is closed.");

    /// <summary>Creates the error of a recipient who has already signed.</summary>
    /// <returns>The error.</returns>
    public static ConflictException AlreadySigned() => new("signature_already_signed", "You have already signed this document.");

    /// <summary>Creates the error of a recipient whose turn has not come.</summary>
    /// <returns>The error.</returns>
    public static ConflictException NotYourTurn() => new("signature_not_your_turn", "It is not your turn to sign yet.");

    /// <summary>Creates the error of an envelope that is not a draft.</summary>
    /// <returns>The error.</returns>
    public static ConflictException EnvelopeNotDraft() => new("signature_envelope_not_draft", "Only a draft envelope can be sent.");

    /// <summary>Creates the error of an envelope that is closed.</summary>
    /// <returns>The error.</returns>
    public static ConflictException EnvelopeClosed() => new("signature_envelope_closed", "The envelope is closed.");

    /// <summary>Creates the error of an envelope with nobody to remind.</summary>
    /// <returns>The error.</returns>
    public static ConflictException NothingToRemind() => new("signature_nothing_to_remind", "There is no recipient to remind.");

    /// <summary>Creates the error of a document that already has an envelope out for signature.</summary>
    /// <returns>The error.</returns>
    public static ConflictException EnvelopeAlreadyOpen() => new("signature_envelope_already_open", "The document already has an open signature envelope.");

    /// <summary>Creates the error of an upload that has no file.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException FileRequired() => new("signature_file_required", "file", "The file field is required.");

    /// <summary>Creates the error of a document kind whose source is not available.</summary>
    /// <param name="type">The kind of document.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SourceUnavailable(string type) => new(
        "signature_source_unavailable",
        "signable_type",
        $"Documents of type {type} cannot be sent for signature yet.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type });

    /// <summary>Creates the error of a tier below what the compliance policy requires.</summary>
    /// <param name="required">The tier the policy requires.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LevelBelowPolicy(string required) => new(
        "signature_level_below_policy",
        "required_level",
        $"The policy requires at least a {required} signature for this document.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["required"] = required });

    /// <summary>Creates the error of a tier the built-in engine cannot issue.</summary>
    /// <param name="level">The tier.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LevelNotSupported(string level) => new(
        "signature_level_not_supported",
        "required_level",
        $"No signature provider is available for the {level} tier.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["level"] = level });

    /// <summary>Creates the error of a provider configuration that does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProviderNotFound() => new("signature_provider_not_found", "provider_config_id", "The signature provider configuration was not found.");

    /// <summary>Creates the error of a template that does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TemplateNotFound() => new("signature_template_not_found", "template_id", "The signature template was not found.");

    /// <summary>Creates the error of a document that is too large.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DocumentTooLarge() => new("signature_document_too_large", "file", "The document is too large.");

    /// <summary>Creates the error of an expiry that is not in the future.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ExpiryInPast() => new("signature_expiry_in_past", "expires_at", "The expiry is in the past.");

    /// <summary>Creates the error of the same address twice.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DuplicateRecipient() => new("signature_duplicate_recipient", "recipients", "Every recipient needs a different e-mail address.");

    /// <summary>Creates the error of an advanced signature with only the e-mail link as identity check.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException StrongAuthenticationRequired() => new(
        "signature_strong_authentication_required",
        "recipients",
        "An advanced or qualified signature needs a second factor, not only the e-mail link.");

    /// <summary>Creates the error of a method that the built-in engine cannot run.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AuthMethodNotSupported() => new(
        "signature_auth_method_not_supported",
        "recipients",
        "The identity check is not supported by the built-in signature engine.");

    /// <summary>Creates the error of an SMS code without a phone number.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PhoneRequired() => new("signature_phone_required", "recipients", "A mobile number is required for the SMS code.");

    /// <summary>Creates the error of an envelope with nobody who signs.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoSigner() => new("signature_no_signer", "recipients", "At least one recipient has to sign or approve.");

    /// <summary>Creates the error of an envelope with too many recipients.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TooManyRecipients() => new("signature_too_many_recipients", "recipients", "The envelope has too many recipients.");

    /// <summary>Creates the error of a signature without the consents.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ConsentRequired() => new("signature_consent_required", "consent_terms", "The consents are required.");

    /// <summary>Creates the error of an advanced signature without the identity document.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException IdentityDocumentRequired() => new(
        "signature_identity_document_required",
        "identity",
        "The type and the number of an identity document are required.");

    /// <summary>Creates the error of a one-time code that is missing or expired.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OtpExpired() => new("signature_otp_expired", "otp", "The code has expired, ask for a new one.");

    /// <summary>Creates the error of a one-time code that is wrong.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OtpInvalid() => new("signature_otp_invalid", "otp", "The code is not correct.");

    /// <summary>Creates the error of a one-time code that was tried too often.</summary>
    /// <returns>The error.</returns>
    public static TooManyRequestsException OtpLocked() => new("signature_otp_locked", "Too many wrong codes, ask for a new one.", 600);

    /// <summary>Creates the error of a refusal without reason.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DeclineReasonRequired() => new("signature_decline_reason_required", "reason", "The reason is required.");

    /// <summary>Creates the error of a graphometric capture for a recipient who signs another way.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException GraphometricNotRequired() => new("signature_graphometric_not_required", "The recipient does not sign on a tablet.");

    /// <summary>Creates the error of a capture that is too short to be a signature.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException GraphometricTooShort() => new("signature_graphometric_too_short", "strokes", "The signature is too short.");

    /// <summary>Creates the error of a provider configuration that is not in the company (a missing route resource).</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ProviderConfigNotFound() => new("signature_provider_not_found", "The signature provider configuration was not found.", parameters: null);

    /// <summary>Creates the error of a template that is not in the company (a missing route resource).</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException TemplateRecordNotFound() => new("signature_template_not_found", "The signature template was not found.", parameters: null);

    /// <summary>Creates the error of a provider configuration that is still used by an open envelope.</summary>
    /// <returns>The error.</returns>
    public static ConflictException ProviderInUse() => new("signature_provider_in_use", "The provider configuration is used by an open envelope.");

    /// <summary>Creates the error of a provider configuration that cannot be used because it is switched off.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProviderInactive() => new("signature_provider_inactive", "provider_config_id", "The signature provider configuration is not active.");

    /// <summary>Creates the error of a provider whose adapter does not exist in this platform.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProviderNotSupported(string provider) => new(
        "signature_provider_not_supported",
        "provider_config_id",
        $"The {provider} provider cannot run signatures on this platform yet.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["provider"] = provider });

    /// <summary>Creates the error of a provider configuration made for another legal framework.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProviderJurisdictionMismatch() => new(
        "signature_provider_jurisdiction_mismatch",
        "provider_config_id",
        "The provider configuration does not cover the legal framework of the envelope.");

    /// <summary>Creates the error of a default configuration that is not active.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DefaultProviderInactive() => new("signature_default_provider_inactive", "is_default", "An inactive configuration cannot be the default.");

    /// <summary>Creates the error of a PKCS#12 file that cannot be opened with the password.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CertificateUnreadable() => new("signature_certificate_unreadable", "certificate", "The PKCS#12 certificate cannot be read: check the file and the password.");

    /// <summary>Creates the error of a callback for a provider that has no adapter on this platform (a missing route resource).</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException WebhookProviderUnknown() => new("signature_webhook_provider_unknown", "The provider is not known.", parameters: null);

    /// <summary>Creates the error of a callback whose signature does not match.</summary>
    /// <returns>The error.</returns>
    public static UnauthenticatedException WebhookUnauthorized() => new("signature_webhook_unauthorized", "The signature of the callback is not valid.");

    /// <summary>Creates the error of a callback that is not a JSON object with the identifier of the envelope.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WebhookPayloadInvalid() => new("signature_webhook_payload_invalid", "body", "The callback must be a JSON object that names the envelope.");

    /// <summary>Creates the error of a template for another kind of document.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TemplateTypeMismatch() => new("signature_template_type_mismatch", "template_id", "The template is for another kind of document.");

    /// <summary>Creates the error of a template that is switched off.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TemplateInactive() => new("signature_template_inactive", "template_id", "The signature template is not active.");
}
