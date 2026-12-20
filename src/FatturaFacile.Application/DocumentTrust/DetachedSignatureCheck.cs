// <copyright file="DetachedSignatureCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The result of checking a detached signature against a content.</summary>
/// <param name="Valid">Whether the signature belongs to the content and was not changed.</param>
/// <param name="Signer">The subject of the signer, when it could be read.</param>
public sealed record DetachedSignatureCheck(bool Valid, string? Signer);
