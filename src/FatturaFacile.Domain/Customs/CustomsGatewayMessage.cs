// <copyright file="CustomsGatewayMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A message exchanged with a customs channel ("customs_gateway_messages").</summary>
public sealed class CustomsGatewayMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The direction of a message sent to customs.</summary>
    public const string Outbound = "out";

    /// <summary>The direction of an answer of customs.</summary>
    public const string Inbound = "in";

    /// <summary>The type of a declaration message.</summary>
    public const string DeclarationMessage = "declaration";

    /// <summary>The type of the answer to a declaration.</summary>
    public const string DeclarationResponse = "declaration_response";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration.</summary>
    public Guid DeclarationId { get; set; }

    /// <summary>Gets or sets the direction, "out" or "in".</summary>
    public string Direction { get; set; } = Outbound;

    /// <summary>Gets or sets the channel.</summary>
    public string Gateway { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of the message.</summary>
    public string MessageType { get; set; } = DeclarationMessage;

    /// <summary>Gets or sets the content as exchanged.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the content, in hexadecimal.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets "accepted" or "rejected" on an answer.</summary>
    public string? Outcome { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
