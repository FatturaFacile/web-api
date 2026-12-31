// <copyright file="DeliveryLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>One delivery attempt.</summary>
public sealed class DeliveryLogDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the driver.</summary>
    public string Driver { get; init; } = string.Empty;

    /// <summary>Gets the type of the sent document.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets the sent document.</summary>
    public Guid? DocumentId { get; init; }

    /// <summary>Gets the recipient.</summary>
    public string Recipient { get; init; } = string.Empty;

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the reference of the provider.</summary>
    public string? ProviderReference { get; init; }

    /// <summary>Gets why it failed.</summary>
    public string? Error { get; init; }

    /// <summary>Gets the sender.</summary>
    public Guid? SentBy { get; init; }

    /// <summary>Gets the kind of message.</summary>
    public string MessageType { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the template code.</summary>
    public string? TemplateCode { get; init; }

    /// <summary>Gets the language of the template.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets when it was attempted.</summary>
    public DateTime? CreatedAt { get; init; }
}
