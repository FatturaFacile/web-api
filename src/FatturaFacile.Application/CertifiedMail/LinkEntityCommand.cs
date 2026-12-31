// <copyright file="LinkEntityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Links a message to the record it is about; a null record removes the link.</summary>
/// <param name="Id">The message.</param>
/// <param name="EntityType">customer, supplier, employee, legal_case or project.</param>
/// <param name="EntityId">The record; must be sent, may be null.</param>
public sealed record LinkEntityCommand(Guid Id, string? EntityType, Optional<Guid?> EntityId) : ICommand<MessageDetailDto>;
