// <copyright file="AssociationsSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The identifiers of a seeded association.</summary>
/// <param name="World">The tenants and users.</param>
/// <param name="AreaToken">The area token of the adult.</param>
/// <param name="AdultId">The adult member.</param>
/// <param name="MinorId">The minor in the adult's care.</param>
/// <param name="AuthorizationId">A pending authorization of the minor.</param>
/// <param name="DocumentId">A document visible to the adult.</param>
/// <param name="HiddenDocumentId">A document of the adult that the area does not see.</param>
/// <param name="InstalmentId">An open instalment of the adult.</param>
/// <param name="AreaId">An access area with one person inside.</param>
/// <param name="FormToken">The token of an open form approved automatically.</param>
/// <param name="BoardFormToken">The token of a form approved by the board.</param>
/// <param name="ClosedFormToken">The token of an unpublished form.</param>
/// <param name="RequiredDocumentId">The required document of the open form.</param>
/// <param name="TemplateDocumentId">The download-only document of the open form.</param>
public sealed record AssociationsSeed(
    CatalogWorld World,
    string AreaToken,
    Guid AdultId,
    Guid MinorId,
    Guid AuthorizationId,
    Guid DocumentId,
    Guid HiddenDocumentId,
    Guid InstalmentId,
    Guid AreaId,
    string FormToken,
    string BoardFormToken,
    string ClosedFormToken,
    Guid RequiredDocumentId,
    Guid TemplateDocumentId);
