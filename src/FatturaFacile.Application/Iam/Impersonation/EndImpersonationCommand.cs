// <copyright file="EndImpersonationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>Ends the impersonations the caller opened on a member.</summary>
/// <param name="UserId">The member.</param>
public sealed record EndImpersonationCommand(Guid UserId) : IRequest<int>;
