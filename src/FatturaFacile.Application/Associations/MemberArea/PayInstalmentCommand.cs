// <copyright file="PayInstalmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Creates an online payment link for an association fee instalment.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="InstalmentId">The fee instalment identifier.</param>
public sealed record PayInstalmentCommand(string? AreaToken, Guid InstalmentId) : IRequest<PayInstalmentResultDto>;
