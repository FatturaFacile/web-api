// <copyright file="DeleteCrmSegmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Deletes a segment; members already added to campaigns stay.</summary>
/// <param name="Id">The segment.</param>
public sealed record DeleteCrmSegmentCommand(Guid Id) : ICommand<Unit>;
