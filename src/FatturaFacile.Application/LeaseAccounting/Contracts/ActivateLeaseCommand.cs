// <copyright file="ActivateLeaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Activates a draft lease: measures it, writes version 1 and posts the recognition journal unless told otherwise.</summary>
/// <param name="Id">The lease.</param>
/// <param name="PostRecognition">Whether to post the recognition journal; true when not sent.</param>
public sealed record ActivateLeaseCommand(Guid Id, Optional<bool?> PostRecognition) : ICommand<LeaseContractDto>, ITransactionalRequest;
