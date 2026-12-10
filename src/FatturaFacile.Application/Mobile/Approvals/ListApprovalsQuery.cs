// <copyright file="ListApprovalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Mobile.Common;

namespace FatturaFacile.Application.Mobile.Approvals;

/// <summary>
/// The manager inbox: the pending steps assigned to the user or to one of their roles, ordered by due date (Laravel
/// "MobileApprovalController@inbox").
/// </summary>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, 25 by default and 200 at most.</param>
public sealed record ListApprovalsQuery(int Page = 1, int PerPage = 25) : IQuery<MobileApprovalPage>;
