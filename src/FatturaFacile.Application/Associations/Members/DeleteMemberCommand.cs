// <copyright file="DeleteMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Removes a person from the registry. The contact stays.</summary>
/// <param name="Id">The person.</param>
public sealed record DeleteMemberCommand(Guid Id) : IRequest;
