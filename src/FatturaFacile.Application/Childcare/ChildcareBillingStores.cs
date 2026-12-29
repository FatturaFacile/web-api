// <copyright file="ChildcareBillingStores.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>The childcare records the monthly billing reads and writes.</summary>
/// <param name="Bills">The monthly bills.</param>
/// <param name="ChildFees">The fee assignments.</param>
/// <param name="FeePlans">The fee plans.</param>
/// <param name="Attendances">The attendances.</param>
/// <param name="WeeklyPlans">The weekly plans.</param>
/// <param name="Activities">The activities.</param>
/// <param name="Enrolments">The activity enrolments.</param>
/// <param name="SubsidyRules">The subsidy rules.</param>
public sealed record ChildcareBillingStores(
    IRepository<ChildcareMonthlyBill> Bills,
    IRepository<ChildcareChildFee> ChildFees,
    IRepository<ChildcareFeePlan> FeePlans,
    IRepository<ChildcareAttendance> Attendances,
    IRepository<ChildcareWeeklyPlan> WeeklyPlans,
    IRepository<ChildcareActivity> Activities,
    IRepository<ChildcareActivityEnrolment> Enrolments,
    IRepository<ChildcareSubsidyRule> SubsidyRules);
