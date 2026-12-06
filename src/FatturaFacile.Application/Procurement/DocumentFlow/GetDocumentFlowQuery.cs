// <copyright file="GetDocumentFlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// Reads the chain of documents around one document ("GET /procurement/document-flow/{type}/{id}").
/// </summary>
/// <param name="Type">The type of the document (see <see cref="DocumentFlowTypes.Entry"/>).</param>
/// <param name="Id">The document.</param>
public sealed record GetDocumentFlowQuery(string Type, Guid Id) : IQuery<DocumentFlowDto>;
