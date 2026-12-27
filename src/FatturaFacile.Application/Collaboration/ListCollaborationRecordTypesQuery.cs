// <copyright file="ListCollaborationRecordTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Collaboration;

/// <summary>The record types the member may search and comment.</summary>
public sealed record ListCollaborationRecordTypesQuery : IRequest<IReadOnlyList<CollaborationRecordTypeDto>>;
