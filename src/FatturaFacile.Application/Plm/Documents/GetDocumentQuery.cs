// <copyright file="GetDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Reads a document with its versions and audit trail.</summary>
/// <param name="Id">The document.</param>
public sealed record GetDocumentQuery(Guid Id) : IQuery<DocumentDto>;
