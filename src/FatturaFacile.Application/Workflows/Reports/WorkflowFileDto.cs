// <copyright file="WorkflowFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>A generated file.</summary>
/// <param name="FileName">The name.</param>
/// <param name="ContentType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record WorkflowFileDto(string FileName, string ContentType, ReadOnlyMemory<byte> Content);
