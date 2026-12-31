// <copyright file="AssignConversationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The member a conversation goes to.</summary>
public sealed class AssignConversationInput
{
    /// <summary>Gets the member; null unassigns. The member must be sent.</summary>
    public Guid? UserId
    {
        get;
        init
        {
            field = value;
            HasUserId = true;
        }
    }

    /// <summary>Gets a value indicating whether the member was sent.</summary>
    internal bool HasUserId { get; private set; }
}
