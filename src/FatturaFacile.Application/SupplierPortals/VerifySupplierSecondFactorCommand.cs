// <copyright file="VerifySupplierSecondFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Finishes a sign-in with the second factor.</summary>
/// <param name="SecondFactorToken">The sign-in token.</param>
/// <param name="Code">The code.</param>
/// <param name="Client">The caller.</param>
public sealed record VerifySupplierSecondFactorCommand(string? SecondFactorToken, string? Code, SupplierPortalClient Client) : IRequest<SupplierPortalSessionDto>;
