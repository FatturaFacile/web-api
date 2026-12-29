// <copyright file="AddChildcareReferencePersonCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Adds a reference person.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="FullName">Name.</param>
/// <param name="Phone">Phone.</param>
/// <param name="Email">Email.</param>
/// <param name="Relationship">Relationship.</param>
/// <param name="IsGuardian">Guardian.</param>
/// <param name="CanPickUp">May pick up.</param>
/// <param name="PortalContactId">Portal contact.</param>
public sealed record AddChildcareReferencePersonCommand(Guid ChildId, string? FullName, string? Phone, string? Email, string? Relationship, bool? IsGuardian, bool? CanPickUp, Guid? PortalContactId) : IRequest<ChildcareReferencePersonDto>;
