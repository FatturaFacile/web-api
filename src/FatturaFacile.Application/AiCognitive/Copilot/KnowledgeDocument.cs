// <copyright file="KnowledgeDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// A document of the knowledge index: an ERP record or a fiscal rule written as plain text.
/// </summary>
/// <param name="Type">The kind of source ("contact", "invoice", "quote", "fiscal_rule").</param>
/// <param name="Id">The identifier of the source record, or the key of a rule.</param>
/// <param name="Text">The text that is chunked and embedded.</param>
/// <param name="Route">The route of the record in the application, shown as the link of a citation.</param>
public sealed record KnowledgeDocument(string Type, string Id, string Text, string? Route);
