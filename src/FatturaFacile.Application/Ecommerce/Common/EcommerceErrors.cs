// <copyright file="EcommerceErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The failures of the e-commerce integration and the codes their translated texts are keyed by ("problems.{code}").
/// </summary>
public static class EcommerceErrors
{
    /// <summary>The channel does not exist.</summary>
    public const string ChannelNotFound = "ecommerce_channel_not_found";

    /// <summary>The name of the channel is used.</summary>
    public const string ChannelNameTaken = "ecommerce_channel_name_taken";

    /// <summary>The channel is not active.</summary>
    public const string ChannelInactive = "ecommerce_channel_inactive";

    /// <summary>The webhook addresses an unknown or inactive channel.</summary>
    public const string UnknownChannel = "ecommerce_unknown_channel";

    /// <summary>The webhook signature does not match.</summary>
    public const string InvalidSignature = "ecommerce_invalid_signature";

    /// <summary>The webhook delivery is too old.</summary>
    public const string WebhookExpired = "ecommerce_webhook_expired";

    /// <summary>Creates the failure of a channel that does not exist or belongs to another company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Channel() => new(ChannelNotFound, "E-commerce channel not found.", parameters: null);

    /// <summary>Creates the failure of a name that is already used.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChannelName() => new(ChannelNameTaken, "name", "The name has already been taken.");

    /// <summary>Creates the failure of an inactive channel.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Inactive() => new(ChannelInactive, "channel", "This channel is not active.");

    /// <summary>Creates the failure of a webhook for a channel that does not exist or is not active.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Unknown() => new(UnknownChannel, "The channel does not exist or is not active.", parameters: null);

    /// <summary>Creates the failure of a webhook whose signature is wrong.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException BadSignature() => new(InvalidSignature, "The webhook signature is invalid.");

    /// <summary>Creates the failure of a webhook that is too old.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException Expired() => new(WebhookExpired, "The webhook delivery is too old to be accepted.");

    /// <summary>Creates a validation failure for a set of fields.</summary>
    /// <param name="errors">The messages by field.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException Invalid(IReadOnlyDictionary<string, IReadOnlyList<string>> errors) => new(errors);
}
