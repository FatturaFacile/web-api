// <copyright file="SubstituteShiftVolunteerPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a substitution.</summary>
/// <param name="VolunteerId">Who takes the place.</param>
public sealed record SubstituteShiftVolunteerPayload(Guid? VolunteerId);
