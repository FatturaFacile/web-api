// <copyright file="ContractRegisterPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.ContractRegister;

public sealed class ContractRegisterPresenterTests
{
    private static readonly DateOnly Due = new(2027, 6, 10);

    [Fact]
    public void AnObligation_IsPresentedWithItsOverdueFlag()
    {
        var item = new ContractObligation("supplier", Guid.NewGuid(), ContractObligationTypes.Milestone, "Pay", Due);
        item.Describe(new ContractObligationDetails("Half", ContractObligationTypes.CounterpartyParty, Guid.NewGuid(), 10m, "EUR", 3));

        var late = ContractRegisterPresenter.PresentObligation(item, Due.AddDays(1));
        var inTime = ContractRegisterPresenter.PresentObligation(item, Due);

        Assert.Equal(("supplier", "milestone", "Pay", "counterparty", 10m, "EUR", "open", 3, true), (late.ContractKind, late.Type, late.Title, late.ResponsibleParty, late.Amount, late.Currency, late.Status, late.RemindDaysBefore, late.IsOverdue));
        Assert.False(inTime.IsOverdue);
        Assert.Equal((item.Id, item.ContractId, Due), (late.Id, late.ContractId, late.DueDate));
        _ = Assert.Throws<ArgumentNullException>(() => ContractRegisterPresenter.PresentObligation(null!, Due));
    }

    [Fact]
    public void AnAlert_IsPresentedWithItsContractLabelsWhenTheyAreKnown()
    {
        var contract = Guid.NewGuid();
        var alert = new ContractAlert("supplier", contract, "end_date", Due);
        var labels = new Dictionary<Guid, (string Number, string Title)> { [contract] = ("C-1", "Master agreement") };

        var known = ContractRegisterPresenter.PresentAlert(alert, labels);
        var unknown = ContractRegisterPresenter.PresentAlert(alert, new Dictionary<Guid, (string Number, string Title)>());

        Assert.Equal(("C-1", "Master agreement", "end_date", false), (known.ContractNumber, known.ContractTitle, known.AlertType, known.IsAcknowledged));
        Assert.Equal((null, null), (unknown.ContractNumber, unknown.ContractTitle));
        _ = Assert.Throws<ArgumentNullException>(() => ContractRegisterPresenter.PresentAlert(null!, labels));
        _ = Assert.Throws<ArgumentNullException>(() => ContractRegisterPresenter.PresentAlert(alert, null!));
        _ = Assert.Throws<ArgumentNullException>(() => ContractRegisterPresenter.PresentAlert(null!, "n", "t"));
    }

    [Fact]
    public void TheErrors_CarryTheirCodesAndKinds()
    {
        Assert.Equal(ContractRegisterErrors.ObligationNotFoundCode, ContractRegisterErrors.ObligationNotFound().Code);
        Assert.Equal(ContractRegisterErrors.AlertNotFoundCode, ContractRegisterErrors.AlertNotFound().Code);
        var locked = ContractRegisterErrors.ObligationLocked("completed");
        Assert.Equal(ContractRegisterErrors.ObligationLockedCode, locked.Code);
        Assert.Equal("completed", locked.Parameters["status"]);
        Assert.Equal(ContractRegisterErrors.ObligationClosedCode, ContractRegisterErrors.ObligationClosed().Code);
        var already = ContractRegisterErrors.ObligationAlready("waived");
        Assert.Equal(ContractRegisterErrors.ObligationAlreadyCode, already.Code);
        Assert.Equal("waived", already.Parameters["status"]);
        Assert.Equal(ContractRegisterErrors.ContractEndedCode, ContractRegisterErrors.ContractEnded().Code);
        Assert.IsType<FieldRuleViolationException>(ContractRegisterErrors.OwnerInvalid());
        Assert.Equal(ContractAuthoringErrors.SigningLinkInvalidCode, ContractAuthoringErrors.SigningLinkInvalid().Code);
    }
}
