// <copyright file="IssueMagicLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Issues and mails an access link.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="Email">The recipient.</param>
public sealed record IssueMagicLinkCommand(Guid SupplierId, string Purpose, Guid? SubjectId, string? Email) : IRequest<MagicLinkDto>;
