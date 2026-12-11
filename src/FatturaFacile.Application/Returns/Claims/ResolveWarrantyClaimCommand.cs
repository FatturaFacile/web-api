// <copyright file="ResolveWarrantyClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Settles an accepted claim ("POST /api/v1/returns/claims/{id}/resolve").
/// </summary>
/// <param name="Id">The claim.</param>
public sealed record ResolveWarrantyClaimCommand(Guid Id) : ICommand<WarrantyClaimDto>, ITransactionalRequest;
