// <copyright file="ListDossierTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the types of record that have a dossier of documents.</summary>
public sealed record ListDossierTypesQuery : IRequest<IReadOnlyList<DmsDossierTypeDto>>;
