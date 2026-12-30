// <copyright file="CancelFeeAssignmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Cancels a fee and its open instalments.</summary>
/// <param name="Id">The assignment.</param>
public sealed record CancelFeeAssignmentCommand(
    Guid Id) : IRequest<FeeAssignmentDto>;
