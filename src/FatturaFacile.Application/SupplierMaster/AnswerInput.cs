// <copyright file="AnswerInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>An answer of the request.</summary>
/// <param name="QuestionId">The question.</param>
/// <param name="Value">The value.</param>
/// <param name="EvidenceAttachmentId">The evidence.</param>
public sealed record AnswerInput(Guid? QuestionId, JsonElement? Value, Guid? EvidenceAttachmentId);
