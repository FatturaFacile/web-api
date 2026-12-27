// <copyright file="OmniAssignInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The operator of a conversation; "user_id" must be sent, null releases the conversation.</summary>
public sealed class OmniAssignInput
{
    /// <summary>Gets the operator.</summary>
    public Guid? UserId
    {
        get;
        init => (field, HasUserId) = (value, true);
    }

    /// <summary>Gets a value indicating whether the operator was sent.</summary>
    internal bool HasUserId { get; private init; }
}
