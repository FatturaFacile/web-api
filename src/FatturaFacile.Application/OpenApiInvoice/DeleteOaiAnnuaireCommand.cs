// <copyright file="DeleteOaiAnnuaireCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Removes a French company from the directory.</summary>
/// <param name="Id">The configuration.</param>
public sealed record DeleteOaiAnnuaireCommand(Guid Id) : IRequest<bool>;
