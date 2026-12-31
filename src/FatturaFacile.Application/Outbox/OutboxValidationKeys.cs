// <copyright file="OutboxValidationKeys.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>The translation keys of the validation messages of the event platform.</summary>
public static class OutboxValidationKeys
{
    /// <summary>The event type is not valid.</summary>
    public const string EventType = "outbox.validation.eventType";

    /// <summary>A replay needs a selection.</summary>
    public const string SelectionRequired = "outbox.validation.selectionRequired";

    /// <summary>Too many messages are selected.</summary>
    public const string TooManyMessages = "outbox.validation.tooManyMessages";

    /// <summary>A value of the request cannot be read.</summary>
    public const string Value = "outbox.validation.value";

    /// <summary>The schema version is not positive.</summary>
    public const string Version = "outbox.validation.version";
}
