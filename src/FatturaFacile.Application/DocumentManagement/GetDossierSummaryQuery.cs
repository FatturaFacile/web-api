// <copyright file="GetDossierSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Counts what the dossier of a record holds.</summary>
/// <param name="Type">The type of the record.</param>
/// <param name="Id">The record.</param>
public sealed record GetDossierSummaryQuery(string Type, Guid Id) : IRequest<DmsDossierSummaryDto>;
