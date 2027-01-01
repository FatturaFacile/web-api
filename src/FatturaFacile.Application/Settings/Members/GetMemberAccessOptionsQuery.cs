// <copyright file="GetMemberAccessOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Reads the choices of the member form.
/// </summary>
public sealed record GetMemberAccessOptionsQuery : IRequest<MemberAccessOptionsDto>;
