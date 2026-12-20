// <copyright file="RemovePreservationItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Removes a document from an open package.</summary>
/// <param name="PackageId">The package.</param>
/// <param name="ItemId">The document of the package.</param>
public sealed record RemovePreservationItemCommand(Guid PackageId, Guid ItemId) : ICommand<Unit>, ITransactionalRequest;
