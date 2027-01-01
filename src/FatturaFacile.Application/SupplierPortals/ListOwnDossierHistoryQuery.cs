// <copyright file="ListOwnDossierHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What the signed-in supplier sent for a requirement.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RequirementId">The requirement.</param>
public sealed record ListOwnDossierHistoryQuery(string? Token, Guid RequirementId) : IRequest<IReadOnlyList<DocumentSubmissionDto>>;
