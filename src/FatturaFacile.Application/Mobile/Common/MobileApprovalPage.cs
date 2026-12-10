// <copyright file="MobileApprovalPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// A page of the approval inbox.
/// </summary>
/// <param name="Items">The steps of the page.</param>
/// <param name="Total">The number of pending steps.</param>
public sealed record MobileApprovalPage(IReadOnlyList<MobileApprovalStepDto> Items, int Total);
