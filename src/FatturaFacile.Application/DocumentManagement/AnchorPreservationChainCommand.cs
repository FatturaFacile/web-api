// <copyright file="AnchorPreservationChainCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Anchors the closed preservation packages that are not in the chain yet (owners and administrators).</summary>
public sealed record AnchorPreservationChainCommand : ICommand<IReadOnlyList<DmsPreservationLinkDto>>, ITransactionalRequest;
