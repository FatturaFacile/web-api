// <copyright file="WebhookBlockedAddressException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Integrations;

/// <summary>The host of a webhook resolves to an address that may not be called.</summary>
public sealed class WebhookBlockedAddressException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="WebhookBlockedAddressException"/> class.</summary>
    public WebhookBlockedAddressException()
        : base("The host does not resolve to public addresses only.")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="WebhookBlockedAddressException"/> class.</summary>
    /// <param name="message">The message.</param>
    public WebhookBlockedAddressException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="WebhookBlockedAddressException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public WebhookBlockedAddressException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
