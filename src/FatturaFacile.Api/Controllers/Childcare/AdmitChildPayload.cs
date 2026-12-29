// <copyright file="AdmitChildPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>The body of an admission.</summary>
/// <param name="GroupId">The group; the child's own by default.</param>
/// <param name="EnrolledOn">The date; today by default.</param>
public sealed record AdmitChildPayload(Guid? GroupId, DateOnly? EnrolledOn);
