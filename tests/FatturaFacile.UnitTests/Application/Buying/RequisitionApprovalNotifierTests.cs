// <copyright file="RequisitionApprovalNotifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionApprovalNotifierTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Notify_SendsTheApproverOneClickLinksByMailAndPushAndSkipsTheExcluded()
    {
        var approver = Approver("owner@x.test");
        var submitter = Approver("submitter@x.test");
        var device = new MobileDeviceSession { UserId = approver, DeviceId = "phone", PushToken = "push-token" };
        _harness.Repository<MobileDeviceSession>().Items.Add(device);
        var mails = new List<RequisitionApprovalMail>();
        _harness.ApprovalMailer
            .Setup(m => m.SendAsync(It.IsAny<RequisitionApprovalMail>(), It.IsAny<CancellationToken>()))
            .Callback((RequisitionApprovalMail mail, CancellationToken _) => mails.Add(mail))
            .Returns(Task.CompletedTask);
        MobilePushMessage? pushed = null;
        _harness.PushGateway
            .Setup(g => g.SendAsync(It.IsAny<string>(), "push-token", It.IsAny<MobilePushMessage>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, MobilePushMessage message, CancellationToken _) => pushed = message)
            .ReturnsAsync(true);
        var requisition = _harness.AddRequisition();
        _ = _harness.AddRequisitionLine(requisition);
        _harness.StartApproval(requisition);
        var tier = RequisitionApprovalChain.Resolve(requisition.TotalEstimatedAmount)[0];

        await _harness.Service<RequisitionApprovalNotifier>().NotifyAsync(requisition, tier, [submitter], CancellationToken.None);

        var mail = Assert.Single(mails);
        Assert.Equal("owner@x.test", mail.Recipient);
        Assert.StartsWith("https://app.test/procurement/purchase-requisitions/one-click-action?action=approve&token=", mail.ApproveUrl, StringComparison.Ordinal);
        Assert.Contains("?action=reject&token=", mail.RejectUrl, StringComparison.Ordinal);
        Assert.Equal(_harness.Now.AddHours(48), mail.ExpiresAt);
        var tokens = _harness.Service<RequisitionOneClickTokens>();
        var approve = tokens.Read(Uri.UnescapeDataString(mail.ApproveUrl[(mail.ApproveUrl.IndexOf("&token=", StringComparison.Ordinal) + 7)..]));
        Assert.Equal((approver, requisition.Id, 1, "approve", RequisitionOneClickPayload.EmailChannel), (approve!.ApproverId, approve.RequisitionId, approve.Level, approve.Action, approve.Channel));
        Assert.NotNull(pushed);
        var reject = tokens.Read(pushed.Data["reject_token"]);
        Assert.Equal(("reject", RequisitionOneClickPayload.PushChannel), (reject!.Action, reject.Channel));
    }

    private Guid Approver(string email)
    {
        var id = Guid.NewGuid();
        _ = _harness.AddMemberWithRole(id, TenantRoles.Owner);
        _harness.Users
            .Setup(u => u.FindAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserInfo { Id = id, Name = email, Email = email, Locale = "en", IsActive = true });
        return id;
    }
}
