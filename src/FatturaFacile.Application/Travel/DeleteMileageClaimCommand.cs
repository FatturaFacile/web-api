// <copyright file="DeleteMileageClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Removes a mileage claim of a trip that is being worked on.</summary>
/// <param name="TripId">The trip.</param>
/// <param name="ClaimId">The mileage claim.</param>
public sealed record DeleteMileageClaimCommand(Guid TripId, Guid ClaimId) : ICommand<Unit>, ITransactionalRequest;
