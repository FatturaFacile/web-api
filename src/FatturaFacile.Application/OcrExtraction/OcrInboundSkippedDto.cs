// <copyright file="OcrInboundSkippedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An attachment of an inbound e-mail that was not turned into a job.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Reason">Why: invalid_base64, too_large, unsupported_type, duplicate or storage_failed.</param>
public sealed record OcrInboundSkippedDto(string FileName, string Reason);
