// <copyright file="ApplyEtimMappingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Gives a category to the promoted products that have none; returns how many changed.</summary>
public sealed record ApplyEtimMappingsCommand : IRequest<int>, ITransactionalRequest;
