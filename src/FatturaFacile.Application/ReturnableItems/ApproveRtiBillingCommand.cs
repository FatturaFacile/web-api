// <copyright file="ApproveRtiBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Approves a draft billing.</summary>
/// <param name="Id">The identifier.</param>
public sealed record ApproveRtiBillingCommand(Guid Id) : ICommand<RtiBillingDto>, ITransactionalRequest;
