// <copyright file="VerifyDocumentVersionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks that the vault file of a version still has the hash recorded when it was stored.</summary>
/// <param name="Id">The document.</param>
/// <param name="VersionId">The version.</param>
public sealed record VerifyDocumentVersionQuery(Guid Id, Guid VersionId) : IRequest<DmsVersionVerificationDto>;
