// <copyright file="ValidateSignatureFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates the signatures of a file (PDF, p7m, p7s, p7 or XML) that is handed in.</summary>
/// <param name="FileName">The name of the file; its extension tells the format.</param>
/// <param name="File">The bytes of the file.</param>
public sealed record ValidateSignatureFileQuery(string? FileName, ReadOnlyMemory<byte>? File) : IRequest<SignatureValidationDto>;
