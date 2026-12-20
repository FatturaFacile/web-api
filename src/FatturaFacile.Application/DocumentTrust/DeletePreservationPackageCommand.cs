// <copyright file="DeletePreservationPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Deletes an open preservation package with its documents.</summary>
/// <param name="Id">The package.</param>
public sealed record DeletePreservationPackageCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
