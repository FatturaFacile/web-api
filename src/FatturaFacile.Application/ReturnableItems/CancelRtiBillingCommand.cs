// <copyright file="CancelRtiBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Cancels an open billing.</summary>
/// <param name="Id">The identifier.</param>
public sealed record CancelRtiBillingCommand(Guid Id) : ICommand<RtiBillingDto>, ITransactionalRequest;
