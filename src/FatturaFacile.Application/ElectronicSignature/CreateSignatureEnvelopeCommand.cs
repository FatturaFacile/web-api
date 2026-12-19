// <copyright file="CreateSignatureEnvelopeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Creates a draft envelope for a document and, when asked, sends it.</summary>
/// <param name="SignableType">The kind of document.</param>
/// <param name="SignableId">The business document, unless it is an upload.</param>
/// <param name="File">The uploaded file, for an upload.</param>
/// <param name="Amount">The amount of an uploaded document, which chooses the tier the policy requires.</param>
/// <param name="Currency">The currency of the amount.</param>
/// <param name="Title">The title.</param>
/// <param name="Subject">The subject of the mails.</param>
/// <param name="Message">The message to the recipients.</param>
/// <param name="RequiredLevel">The tier required.</param>
/// <param name="Jurisdiction">The legal framework.</param>
/// <param name="RoutingMode">The routing, sequential by default.</param>
/// <param name="ProviderConfigId">The provider configuration.</param>
/// <param name="TemplateId">The template.</param>
/// <param name="ExpirationDays">The days the links live.</param>
/// <param name="ExpiresAt">When the links expire; wins over the days.</param>
/// <param name="ReminderDays">The days before the expiry on which a reminder is sent.</param>
/// <param name="Locale">The language of the mails.</param>
/// <param name="Send">Whether to send the envelope at once.</param>
/// <param name="Recipients">The recipients.</param>
/// <param name="Ip">The network address of the user.</param>
/// <param name="UserAgent">The browser of the user.</param>
public sealed record CreateSignatureEnvelopeCommand(
    string? SignableType,
    Guid? SignableId,
    SignatureUpload? File,
    decimal? Amount,
    string? Currency,
    string? Title,
    string? Subject,
    string? Message,
    string? RequiredLevel,
    string? Jurisdiction,
    string? RoutingMode,
    Guid? ProviderConfigId,
    Guid? TemplateId,
    int? ExpirationDays,
    DateTime? ExpiresAt,
    IReadOnlyList<int>? ReminderDays,
    string? Locale,
    bool Send,
    IReadOnlyList<SignatureRecipientInput>? Recipients,
    string? Ip,
    string? UserAgent) : ICommand<SignatureEnvelopeDto>, ITransactionalRequest;
