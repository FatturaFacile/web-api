// <copyright file="ScimRequestContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The token of the SCIM request being processed (scoped per request); the provisioning log refers to it.
/// </summary>
public sealed class ScimRequestContext
{
    /// <summary>
    /// Gets or sets the identifier of the token the request authenticated with.
    /// </summary>
    public Guid? TokenId { get; set; }
}
