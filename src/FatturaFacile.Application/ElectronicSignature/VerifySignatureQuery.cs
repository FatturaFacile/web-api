// <copyright file="VerifySignatureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Verifies a signed document by its code, by its SHA-256 or by the file itself; the first one present is used (file, hash, code).</summary>
/// <param name="Code">The verification code printed on the document.</param>
/// <param name="Sha256">The SHA-256 of the document.</param>
/// <param name="File">The document.</param>
public sealed record VerifySignatureQuery(string? Code, string? Sha256, ReadOnlyMemory<byte>? File) : IRequest<SignatureVerificationDto>;
