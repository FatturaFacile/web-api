// <copyright file="ListProcedureDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the versions of the procedure dossier, the newest first.</summary>
public sealed record ListProcedureDossiersQuery : IRequest<IReadOnlyList<ProcedureDossierDto>>;
