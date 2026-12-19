// <copyright file="RejectTripCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Rejects a submitted trip with the reason the employee reads. Same approvers as approving.</summary>
/// <param name="Id">The trip.</param>
/// <param name="Reason">The reason of the rejection.</param>
public sealed record RejectTripCommand(Guid Id, string? Reason) : ICommand<TravelTripDto>, ITransactionalRequest;
