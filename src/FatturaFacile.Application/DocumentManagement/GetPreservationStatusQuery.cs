// <copyright file="GetPreservationStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Gets the state of the preservation chain.</summary>
public sealed record GetPreservationStatusQuery : IRequest<DmsPreservationStatusDto>;
