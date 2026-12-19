// <copyright file="DmsViewer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Who is looking at the documents.</summary>
/// <param name="UserId">The current user.</param>
/// <param name="Role">The role of the user in the company; empty without a membership.</param>
/// <param name="IsManager">True for owners and administrators.</param>
/// <param name="CanSeeConfidential">True for managers and the roles that see confidential documents.</param>
public sealed record DmsViewer(Guid UserId, string Role, bool IsManager, bool CanSeeConfidential);
