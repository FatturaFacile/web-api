// <copyright file="RemoveOrderAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer stops sharing a file.</summary>
/// <param name="Id">The shared file.</param>
public sealed record RemoveOrderAttachmentCommand(Guid Id) : IRequest<bool>;
