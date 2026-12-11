// <copyright file="ContractDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// A document of the document library attached to a contract.
/// </summary>
/// <param name="Id">The document.</param>
/// <param name="Name">The name of the document.</param>
/// <param name="MimeType">The type of the file.</param>
/// <param name="SizeBytes">The size of the file in bytes.</param>
/// <param name="CreatedAt">When the document was added to the library.</param>
public sealed record ContractDocumentDto(Guid Id, string Name, string? MimeType, long? SizeBytes, DateTime? CreatedAt);
