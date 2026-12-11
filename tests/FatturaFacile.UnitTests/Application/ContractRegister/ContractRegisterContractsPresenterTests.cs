// <copyright file="ContractRegisterContractsPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.ContractRegister;

public sealed class ContractRegisterContractsPresenterTests
{
    private static readonly DateOnly Today = new(2027, 6, 1);

    [Fact]
    public void PresentContract_ShowsTheLifecycle_AndTheDaysLeftToGiveNotice()
    {
        var contract = NewContract("active");
        contract.SetRenewalTerms(autoRenew: true, noticePeriodDays: 30, renewalTermMonths: 12, alertDaysBefore: 30);

        var view = ContractRegisterPresenter.PresentContract(contract, Today);

        Assert.Equal(("supplier", "active", "active", new DateOnly(2027, 6, 30), 29, false), (view.Kind, view.Status, view.LifecycleStatus, view.NoticeDeadline, view.DaysToNoticeDeadline, view.NoticeGivenLate));
        Assert.Equal(["renewal", "expired", "terminated"], view.AllowedTransitions);
        Assert.Null(view.Currency);
    }

    [Fact]
    public void PresentContract_HidesTheDaysLeft_WhenTheContractIsNotInForce_AndFlagsALateNotice()
    {
        var draft = NewContract("draft");
        draft.SetRenewalTerms(autoRenew: false, noticePeriodDays: 30, renewalTermMonths: null, alertDaysBefore: 30);
        var late = NewContract("renewal");
        late.SetRenewalTerms(autoRenew: false, noticePeriodDays: 30, renewalTermMonths: null, alertDaysBefore: 30);
        late.RecordNotice(new DateTime(2027, 7, 15, 0, 0, 0, DateTimeKind.Utc));
        var onTime = NewContract("active");
        onTime.SetRenewalTerms(autoRenew: false, noticePeriodDays: 30, renewalTermMonths: null, alertDaysBefore: 30);
        onTime.RecordNotice(new DateTime(2027, 6, 30, 23, 0, 0, DateTimeKind.Utc));

        Assert.Null(ContractRegisterPresenter.PresentContract(draft, Today).DaysToNoticeDeadline);
        Assert.True(ContractRegisterPresenter.PresentContract(late, Today).NoticeGivenLate);
        Assert.False(ContractRegisterPresenter.PresentContract(onTime, Today).NoticeGivenLate);
    }

    [Fact]
    public void PresentContract_HasNoLifecycle_ForAStatusOutsideIt()
    {
        var view = ContractRegisterPresenter.PresentContract(NewContract("closed"), Today);

        Assert.Null(view.LifecycleStatus);
        Assert.Empty(view.AllowedTransitions);
        Assert.Null(view.DaysToNoticeDeadline);
    }

    [Fact]
    public void PresentChange_CopiesTheEntry()
    {
        var user = Guid.NewGuid();
        var change = new ContractStatusChange("supplier", Guid.NewGuid(), "draft", "active", "Signed", user);

        var view = ContractRegisterPresenter.PresentChange(change);

        Assert.Equal((change.Id, "draft", "active", "Signed", user), (view.Id, view.FromStatus, view.ToStatus, view.Reason, view.ChangedBy));
    }

    [Fact]
    public async Task ThePendingDocumentLibrary_HasNoDocuments()
    {
        var library = new PendingContractDocumentLibrary();
        var contract = Guid.NewGuid();

        Assert.Empty(await library.ListAsync("supplier", contract, CancellationToken.None));
        Assert.Null(await library.AttachAsync("supplier", contract, Guid.NewGuid(), CancellationToken.None));
        Assert.False(await library.DetachAsync("supplier", contract, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public void TheErrors_CarryTheirCodes()
    {
        Assert.Equal(ContractRegisterErrors.LockedByWorkflowCode, ContractRegisterErrors.LockedByWorkflow().Code);
        Assert.Equal(ContractRegisterErrors.StatusOutsideCode, ContractRegisterErrors.StatusOutside("closed").Code);
        Assert.Equal(ContractRegisterErrors.TransitionInvalidCode, ContractRegisterErrors.TransitionInvalid("draft", "renewal").Code);
        Assert.Equal(ContractRegisterErrors.EndDatePassedCode, ContractRegisterErrors.EndDatePassed().Code);
        Assert.Equal(ContractRegisterErrors.RenewStatusCode, ContractRegisterErrors.RenewStatus("draft").Code);
        Assert.Equal(ContractRegisterErrors.RenewNoTermCode, ContractRegisterErrors.RenewNoTerm().Code);
        Assert.Equal(ContractRegisterErrors.RenewEndAfterCode, ContractRegisterErrors.RenewEndAfter().Code);
        Assert.Equal(ContractRegisterErrors.PartyRoleExistsCode, ContractRegisterErrors.PartyRoleExists().Code);
        Assert.Equal(ContractRegisterErrors.PartyNotFoundCode, ContractRegisterErrors.PartyNotFound().Code);
        Assert.Equal(ContractRegisterErrors.DocumentNotFoundCode, ContractRegisterErrors.DocumentNotFound().Code);
        Assert.Equal(ContractRegisterErrors.CustomerPendingCode, ContractRegisterErrors.CustomerPending().Code);
        Assert.Equal(ContractRegisterErrors.TerminateForbiddenCode, ContractRegisterErrors.TerminateForbidden().Code);
        Assert.Equal(ContractRegisterErrors.DocumentInvalidCode, ContractRegisterErrors.DocumentInvalid().Code);
    }

    private static SupplierContract NewContract(string status)
    {
        var contract = new SupplierContract(Guid.NewGuid(), "SC-1", "Agreement", SupplierContractTypes.Framework, new DateOnly(2027, 1, 1), new DateOnly(2027, 7, 30));
        contract.ChangeStatus(status);
        return contract;
    }
}
