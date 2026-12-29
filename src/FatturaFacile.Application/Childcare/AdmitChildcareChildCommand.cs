// <copyright file="AdmitChildcareChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Admits a waiting child.</summary>
/// <param name="Id">The child.</param>
/// <param name="GroupId">The group; its own by default.</param>
/// <param name="EnrolledOn">The date; today by default.</param>
public sealed record AdmitChildcareChildCommand(Guid Id, Guid? GroupId, DateOnly? EnrolledOn) : IRequest<ChildcareChildDto>;
