// <copyright file="StartImpersonationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>Starts a time-limited, audited session as a member.</summary>
/// <param name="UserId">The member.</param>
/// <param name="Input">The body.</param>
public sealed record StartImpersonationCommand(Guid UserId, StartImpersonationInput Input) : IRequest<ImpersonationGrantDto>;
