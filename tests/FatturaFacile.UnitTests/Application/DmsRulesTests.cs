// <copyright file="DmsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.DocumentManagement;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The access and approval rules of the document manager.</summary>
public sealed class DmsRulesTests
{
    /// <summary>The current step is the one at the position of the request; a request without template has none.</summary>
    [Fact]
    public void CurrentStep_IsFoundByPosition()
    {
        var template = Guid.NewGuid();
        var steps = new[]
        {
            new DmsApprovalTemplateStep { TemplateId = template, Position = 1, Name = "One" },
            new DmsApprovalTemplateStep { TemplateId = template, Position = 2, Name = "Two" },
        };

        Assert.Equal("Two", DmsApprovalRules.CurrentStep(new DmsApprovalRequest { TemplateId = template, CurrentStep = 2 }, steps)!.Name);
        Assert.Null(DmsApprovalRules.CurrentStep(new DmsApprovalRequest { TemplateId = template, CurrentStep = 3 }, steps));
        Assert.Null(DmsApprovalRules.CurrentStep(new DmsApprovalRequest { TemplateId = null, CurrentStep = 1 }, steps));
        Assert.Throws<ArgumentNullException>(() => DmsApprovalRules.CurrentStep(null!, steps));
        Assert.Throws<ArgumentNullException>(() => DmsApprovalRules.CurrentStep(new DmsApprovalRequest(), null!));
    }

    /// <summary>A user step is decided by its user, a role step by the members of its role.</summary>
    [Fact]
    public void Approvers_AreTheNamedUserOrRole()
    {
        var user = Guid.NewGuid();
        var viewer = new DmsViewer(user, "hr", IsManager: false, CanSeeConfidential: true);
        var byUser = new DmsApprovalTemplateStep { ApproverType = DmsApproverTypes.User, ApproverUserId = user };
        var byOtherUser = new DmsApprovalTemplateStep { ApproverType = DmsApproverTypes.User, ApproverUserId = Guid.NewGuid() };
        var byRole = new DmsApprovalTemplateStep { ApproverType = DmsApproverTypes.Role, ApproverRole = "hr" };
        var byOtherRole = new DmsApprovalTemplateStep { ApproverType = DmsApproverTypes.Role, ApproverRole = "admin" };
        var byNoRole = new DmsApprovalTemplateStep { ApproverType = DmsApproverTypes.Role, ApproverRole = null };
        var unknown = new DmsApprovalTemplateStep { ApproverType = "robot" };

        Assert.True(DmsApprovalRules.IsApprover(byUser, viewer));
        Assert.False(DmsApprovalRules.IsApprover(byOtherUser, viewer));
        Assert.True(DmsApprovalRules.IsApprover(byRole, viewer));
        Assert.False(DmsApprovalRules.IsApprover(byOtherRole, viewer));
        Assert.False(DmsApprovalRules.IsApprover(byNoRole, viewer));
        Assert.False(DmsApprovalRules.IsApprover(unknown, viewer));
        Assert.Throws<ArgumentNullException>(() => DmsApprovalRules.IsApprover(null!, viewer));
        Assert.Throws<ArgumentNullException>(() => DmsApprovalRules.IsApprover(byUser, null!));
    }

    /// <summary>The lists of roles survive a round trip and a broken value reads as no role.</summary>
    [Fact]
    public void Roles_AreStoredAsJson()
    {
        Assert.Equal("[\"hr\",\"admin\"]", DmsJson.WriteRoles(["hr", "admin", "hr"]));
        Assert.Equal(DmsJson.EmptyList, DmsJson.WriteRoles([]));
        Assert.Equal(["hr", "admin"], DmsJson.ReadRoles("[\"hr\",\"admin\"]"));
        Assert.Empty(DmsJson.ReadRoles(null));
        Assert.Empty(DmsJson.ReadRoles(" "));
        Assert.Empty(DmsJson.ReadRoles("{broken"));
        Assert.Empty(DmsJson.ReadRoles("null"));
        Assert.Equal("\"hr\"", DmsJson.RoleToken("hr"));
        Assert.Throws<ArgumentNullException>(() => DmsJson.WriteRoles(null!));
    }

    /// <summary>The business errors carry stable codes and, for steps, the field of the step.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("dms_forbidden", DmsErrors.Forbidden().Code);
        Assert.Equal("dms_not_approver", DmsErrors.NotApprover().Code);
        Assert.Equal("dms_cannot_cancel", DmsErrors.CannotCancel().Code);
        Assert.Equal("dms_document_not_found", DmsErrors.DocumentNotFound().Code);
        Assert.Equal("dms_approval_request_not_found", DmsErrors.ApprovalRequestNotFound().Code);
        Assert.Equal("dms_approval_template_not_found", DmsErrors.ApprovalTemplateNotFound().Code);
        Assert.Equal("dms_approval_not_pending", DmsErrors.NotPending().Code);
        Assert.Equal("dms_approval_template_in_use", DmsErrors.TemplateInUse().Code);
        var role = DmsErrors.RoleCannotDecide(3);
        var member = DmsErrors.ApproverNotMember(0);
        Assert.Equal("steps.3.approver_role", role.Field);
        Assert.Equal("dms_role_cannot_decide", role.Code);
        Assert.Equal("steps.0.approver_user_id", member.Field);
        Assert.Equal("dms_approver_not_member", member.Code);
    }

    /// <summary>The statuses and approver types are listed.</summary>
    [Fact]
    public void Vocabularies_AreListed()
    {
        Assert.Equal(["pending", "approved", "rejected", "cancelled"], DmsApprovalStatuses.All);
        Assert.Equal(["user", "role"], DmsApproverTypes.All);
    }

    /// <summary>The mapping profile is valid and maps the steps, the decisions, the templates and the requests.</summary>
    [Fact]
    public void MappingProfile_MapsTheApprovalParts()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<DmsMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();
        var user = Guid.NewGuid();

        var step = mapper.Map<DmsApprovalStepDto>(new DmsApprovalTemplateStep { Position = 2, Name = "Two", ApproverType = DmsApproverTypes.User, ApproverUserId = user });
        var decision = mapper.Map<DmsApprovalDecisionDto>(new DmsApprovalDecision { StepPosition = 1, StepName = "One", Decision = DmsDecisions.Rejected, Comment = "No" });
        var template = mapper.Map<DmsApprovalTemplateDto>(new DmsApprovalTemplate { Name = "Route", IsActive = false });
        var request = mapper.Map<DmsApprovalRequestDto>(new DmsApprovalRequest { TemplateName = "Route", CurrentStep = 2, TotalSteps = 3, Status = DmsApprovalStatuses.Approved });

        Assert.Equal((2, "Two", user), (step.Position, step.Name, step.ApproverUserId));
        Assert.Equal(("rejected", "No"), (decision.Decision, decision.Comment));
        Assert.Equal(("Route", false), (template.Name, template.IsActive));
        Assert.Empty(template.Steps);
        Assert.Equal((2, 3, "approved"), (request.CurrentStep, request.TotalSteps, request.Status));
        Assert.Null(request.Decisions);
        Assert.Null(request.CurrentStepDetail);
    }
}
