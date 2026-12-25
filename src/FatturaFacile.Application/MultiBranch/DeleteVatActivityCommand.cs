// <copyright file="DeleteVatActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Deletes a separate VAT activity that is not in use.</summary>
/// <param name="Id">The activity.</param>
public sealed record DeleteVatActivityCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
