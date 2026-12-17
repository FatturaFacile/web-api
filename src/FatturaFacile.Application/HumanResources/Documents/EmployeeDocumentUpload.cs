// <copyright file="EmployeeDocumentUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>An uploaded file.</summary>
/// <param name="FileName">The client file name.</param>
/// <param name="Content">The content.</param>
public sealed record EmployeeDocumentUpload(string FileName, ReadOnlyMemory<byte> Content);
