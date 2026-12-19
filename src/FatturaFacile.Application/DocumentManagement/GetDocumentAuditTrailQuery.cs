// <copyright file="GetDocumentAuditTrailQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Gets the audit trail of a document, newest first.</summary>
/// <param name="Id">The document.</param>
public sealed record GetDocumentAuditTrailQuery(Guid Id) : IRequest<IReadOnlyList<ResourceHistoryItemDto>>;
