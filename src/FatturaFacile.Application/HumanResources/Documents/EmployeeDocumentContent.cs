// <copyright file="EmployeeDocumentContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>A downloaded file.</summary>
/// <param name="FileName">The download name.</param>
/// <param name="ContentType">The content type.</param>
/// <param name="Content">The content.</param>
public sealed record EmployeeDocumentContent(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
