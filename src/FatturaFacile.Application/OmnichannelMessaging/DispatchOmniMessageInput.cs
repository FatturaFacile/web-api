// <copyright file="DispatchOmniMessageInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The template message to send about a record.</summary>
public sealed record DispatchOmniMessageInput
{
    /// <summary>Gets the approved template.</summary>
    public Guid? TemplateId { get; init; }

    /// <summary>Gets the type of the record.</summary>
    public string? EntityType { get; init; }

    /// <summary>Gets the record.</summary>
    public Guid? EntityId { get; init; }

    /// <summary>Gets the number to send to, instead of the one of the contact.</summary>
    public string? RecipientPhone { get; init; }

    /// <summary>Gets the sending account, instead of the one of the template.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the values by placeholder number.</summary>
    public IReadOnlyDictionary<string, string?>? Variables { get; init; }

    /// <summary>Gets or initializes a value indicating whether the PDF of the record is attached.</summary>
    public bool AttachPdf { get; init; }

    /// <summary>Gets or initializes a value indicating whether an online payment link is added.</summary>
    public bool IncludePaymentLink { get; init; }

    /// <summary>Keeps the recipient out of logs.</summary>
    /// <returns>The type name.</returns>
    public override string ToString() => nameof(DispatchOmniMessageInput);
}
