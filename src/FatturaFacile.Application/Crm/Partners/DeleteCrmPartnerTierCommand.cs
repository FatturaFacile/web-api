// <copyright file="DeleteCrmPartnerTierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Deletes a tier; its partners lose it.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteCrmPartnerTierCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
