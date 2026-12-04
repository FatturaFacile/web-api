<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Module access
|--------------------------------------------------------------------------
|
| Who can read (GET, HEAD) and write (everything else) in each module, by role of the user in the active tenant. The
| * role means every member. A single user can also be granted "<module>.read", "<module>.write" or "*" in the
| permissions of the tenant_user pivot, without changing the role. The optional "grants" key of a module lists further
| permission names that open its read or write access.
|
*/

$anyMember = ['*'];
$finance = ['owner', 'admin', 'accountant'];
$financeReaders = [...$finance, 'accountant_readonly', 'external_fiduciary'];
$managers = ['owner', 'admin'];
$contractManagers = ['owner', 'admin', 'accountant', 'sales_manager', 'procurement_manager', 'service_manager'];

return [
    'modules' => [
        // Task center, paged datasets and plan limits (Mod 264): every member; the module of each dataset decides what is readable or importable.
        'platform_scale' => ['read' => $anyMember, 'write' => $anyMember],
        // Omnichannel messaging (Mod 143): the inbox, template dispatch and consents for the people who talk to customers; channel accounts and template approval for managers only.
        'omnichannel' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'service_manager', 'technician', 'member']],
        // Enterprise RMA engine (Mod 089): every member reads the workbench; customer service, warehouse and sales write; approval, settlement and policies are reserved by the policy to managers.
        'rma_engine' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'warehouse', 'service_manager', 'technician', 'member']],
        'omnichannel_admin' => ['read' => $managers, 'write' => $managers],
        // Teams, Slack and Google Workspace (Mod 120): connecting a workspace and reading the delivery log for managers; linking one's own account and calendar for every member.
        'collaboration_workspace' => ['read' => $managers, 'write' => $managers],
        'collaboration_personal' => ['read' => $anyMember, 'write' => $anyMember],
        // Hands-free voice assistants (Mod 121): every member links and uses their own surfaces (voice-assistant.view / voice-assistant.manage-own); the company wide
        // links and logs are for administrators (voice-assistant.admin); the executive briefing and the pick-by-voice loop have a module of their own, on top of the module they work on.
        'voice_assistant' => [
            'read' => $anyMember,
            'write' => $anyMember,
            'grants' => ['read' => ['voice-assistant.view'], 'write' => ['voice-assistant.manage-own']],
        ],
        'voice_assistant_admin' => [
            'read' => $managers,
            'write' => $managers,
            'grants' => ['read' => ['voice-assistant.admin'], 'write' => ['voice-assistant.admin']],
        ],
        'voice_executive_briefing' => [
            'read' => $finance,
            'write' => $finance,
            'grants' => ['read' => ['voice-assistant.executive-briefing'], 'write' => ['voice-assistant.executive-briefing']],
        ],
        'voice_pick_by_voice' => [
            'read' => ['owner', 'admin', 'warehouse', 'production', 'technician', 'member'],
            'write' => ['owner', 'admin', 'warehouse', 'production', 'technician', 'member'],
            'grants' => ['read' => ['voice-assistant.pick-by-voice'], 'write' => ['voice-assistant.pick-by-voice']],
        ],
        // Tenant sandbox and demo provisioning (Mod 105): inside a sandbox every member may switch persona, read the sink-hole log and reset the data (a persona with a
        // narrow role must be able to switch back); the sandbox endpoints refuse a tenant that is not a sandbox. Cloning the production tenant into a staging sandbox is for managers only.
        'sandbox_demo' => ['read' => $anyMember, 'write' => $anyMember],
        'sandbox_admin' => ['read' => $managers, 'write' => $managers],
        'crm' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager']],
        // Sales managers approve or reject quotes when no approval workflow decides (SalesQuotePolicy::approve).
        'invoicing' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager']],
        // Numbering series (sezionali) of the sales documents: a wrong prefix or number breaks the legal progressive numbering.
        'invoicing_settings' => ['read' => $anyMember, 'write' => $finance],
        'subscriptions' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales']],
        'projects' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'project_manager', 'technician', 'member']],
        'assets' => ['read' => $anyMember, 'write' => $finance],
        'service' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'service_manager', 'technician', 'member']],
        'automotive' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'service_manager', 'technician', 'member']],
        'construction' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'project_manager', 'technician', 'member']],
        'professionals' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'project_manager', 'member']],
        'manufacturing' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'production', 'technician', 'member']],
        // Industrial IoT connector (Mod 163): CNC / PLC gateways, telemetry, Andon board, OEE, energy and Industria 4.0 / EnAW evidence.
        'industrial_iot' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'production', 'technician', 'member']],
        'treasury' => ['read' => $financeReaders, 'write' => $finance],
        // Bi-temporal time travel and audit engine (Mod 354): finance and auditors read the books at any (valid, known) coordinate and the
        // integrity certificate; finance runs the what-if replays and materializes the checkpoints.
        'time_travel' => ['read' => $financeReaders, 'write' => $finance],
        // Multi-currency engine (Mod 003): every member reads the rates and the active currencies (documents need them); finance
        // enters manual and contract rates, triggers the synchronisation and changes the currency settings.
        'currencies' => [
            'read' => $anyMember,
            'write' => $finance,
            'grants' => ['read' => ['currencies.read', 'currencies.write', 'currencies.*'], 'write' => ['currencies.write', 'currencies.*']],
        ],
        // Approval process definitions: every member reads them, owners and admins design them.
        'workflow_design' => ['read' => $anyMember, 'write' => $managers],
        // Backups hold every record of the company, and a restore replaces them.
        'system' => ['read' => ['owner', 'admin'], 'write' => ['owner', 'admin']],
        // The immutable audit trail: owners and administrators, or a member (an auditor) granted audit.* permissions on the
        // membership. Each endpoint then checks its own permission (audit.view, audit.verify, audit.export, audit.worm.manage).
        'audit_trail' => [
            'read' => $managers,
            'write' => $managers,
            'grants' => [
                'read' => ['audit.view', 'audit.verify', 'audit.export', 'audit.worm.manage', 'audit.*'],
                'write' => ['audit.verify', 'audit.worm.manage', 'audit.*'],
            ],
        ],
        // A granular grant opens only the access listed here: the policies of the module do not narrow it further.
        'ledger' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => ['read' => ['gl.*', 'gl.journals.post'], 'write' => ['gl.*']],
        ],
        'fiduciary_portal' => [
            'read' => [...$financeReaders, 'finance_director'],
            'write' => [...$finance, 'external_fiduciary', 'finance_director'],
            'grants' => [
                'read' => ['fiduciary_portal.*', 'gl.*'],
                'write' => ['fiduciary_portal.*', 'gl.*'],
            ],
        ],
        'procurement' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'purchasing', 'procurement_manager', 'department_manager', 'division_director', 'cfo', 'ceo', 'member']],
        // Valuation management and the inventory book export are granted one by one on the membership (see InventoryPermissionChecker), whatever the role.
        'inventory' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'warehouse', 'purchasing', 'technician', 'member'],
            'grants' => ['write' => ['inventory.valuation.manage', 'inventory.valuation.*', 'inventory.book.export', 'inventory.book.*', 'inventory.*']],
        ],
        'customs' => ['read' => ['owner', 'admin', 'accountant', 'customs', 'warehouse', 'sales'], 'write' => ['owner', 'admin', 'accountant', 'customs']],
        // Managers write too: they are named as approvers of document approval steps and must be able to decide them.
        'documents' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'purchasing', 'procurement_manager', 'service_manager', 'hr', 'member']],
        'contracts' => ['read' => $contractManagers, 'write' => $contractManagers],
        'assistant' => ['read' => $anyMember, 'write' => $anyMember],
        // The Copilot answers and stages actions only within the permissions of the caller on each module it touches.
        'copilot' => ['read' => $anyMember, 'write' => $anyMember],
        // The Academy is open to every member: learning content and the own progress; teachers are the members that create cohorts.
        'academy' => ['read' => $anyMember, 'write' => $anyMember],
        'edocument_networks' => ['read' => $finance, 'write' => $finance],
        'workspace' => ['read' => $anyMember, 'write' => $anyMember],
        'hr' => ['read' => ['owner', 'admin', 'hr', 'payroll'], 'write' => ['owner', 'admin', 'hr', 'payroll']],
        // Leave, Permits & Absences Management (Mod 074): every member reads/submits own requests; LeaveManagementPolicy enforces HR/manager approval and admin boundaries.
        'leave_management' => [
            'read' => $anyMember,
            'write' => $anyMember,
            'grants' => [
                'read' => ['leave_management.read', 'leave_management.write', 'leave_management.approve', 'leave_management.*'],
                'write' => ['leave_management.write', 'leave_management.approve', 'leave_management.*'],
            ],
        ],
        // Marketing Automation (Mod 155): promotional outreach is run by sales; everyone with CRM access reads the dashboards.
        'marketing_automation' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'sales', 'sales_manager']],
        // Sales commissions and agent management (Mod 041): commissions are part of someone's pay. Owners, administrators,
        // accountants and sales managers read and maintain conditions; AgentCommissionPolicy reserves the approval and the
        // payment of a statement, the fiscal parameters and the compliance exports to owners, administrators and accountants.
        'agent_commissions' => [
            'read' => ['owner', 'admin', 'accountant', 'accountant_readonly', 'sales_manager'],
            'write' => ['owner', 'admin', 'accountant', 'sales_manager'],
            'grants' => [
                'read' => ['agent_commissions.read', 'agent_commissions.write', 'agent_commissions.settle', 'agent_commissions.*'],
                'write' => ['agent_commissions.write', 'agent_commissions.settle', 'agent_commissions.*'],
            ],
        ],
        // Withholding taxes on commissions, royalties, occasional work and amateur sports (Mod 356): finance and HR read and maintain the
        // registry and the declarations; WithholdingRecipientsPolicy reserves posting, F24 / UniEmens and the annual CU to owners,
        // administrators and accountants.
        // Beekeeping and honey production (Mod 296): owners, administrators, accountants and members (field staff) maintain the apiaries, hives,
        // inspections, the veterinary register and the honey lots; BeekeepingPolicy reserves the agricultural tax profile to owners, administrators and accountants.
        'beekeeping' => [
            'read' => ['owner', 'admin', 'accountant', 'accountant_readonly', 'member'],
            'write' => ['owner', 'admin', 'accountant', 'member'],
            'grants' => [
                'read' => ['beekeeping.read', 'beekeeping.write', 'beekeeping.tax', 'beekeeping.*'],
                'write' => ['beekeeping.write', 'beekeeping.tax', 'beekeeping.*'],
            ],
        ],
        'withholding_recipients' => [
            'read' => ['owner', 'admin', 'accountant', 'accountant_readonly', 'hr_manager', 'hr'],
            'write' => ['owner', 'admin', 'accountant', 'hr_manager', 'hr'],
            'grants' => [
                'read' => ['withholding_recipients.read', 'withholding_recipients.write', 'withholding_recipients.settle', 'withholding_recipients.*'],
                'write' => ['withholding_recipients.write', 'withholding_recipients.settle', 'withholding_recipients.*'],
            ],
        ],
        // Adventure parks, climbing centres and educational farms (Mod 299): the dressing desk (operators) books, equips and takes back
        // the PPE; AdventureParksPolicy reserves the configuration and the PPE register to managers and the school invoice to finance.
        'adventure_parks' => [
            'read' => ['owner', 'admin', 'accountant', 'accountant_readonly', 'manager', 'operator'],
            'write' => ['owner', 'admin', 'accountant', 'manager', 'operator'],
            'grants' => [
                'read' => ['adventure_parks.read', 'adventure_parks.write', 'adventure_parks.*'],
                'write' => ['adventure_parks.write', 'adventure_parks.*'],
            ],
        ],
        // Dairy, cooperative creamery and alpine pasture vertical (Mod 298): production, warehouse and quality staff keep milk collection,
        // laboratory, vat batches and the aging cellar; DairyCheesePolicy reserves settlements and pricing grids to finance and the
        // DBMilch.ch / SIAN declarations and recalls to owners, administrators and quality managers.
        'dairy_cheese' => [
            'read' => ['owner', 'admin', 'accountant', 'accountant_readonly', 'production', 'warehouse', 'quality', 'technician', 'member'],
            'write' => ['owner', 'admin', 'accountant', 'production', 'warehouse', 'quality', 'technician'],
            'grants' => [
                'read' => ['dairy_cheese.read', 'dairy_cheese.write', 'dairy_cheese.settle', 'dairy_cheese.regulatory', 'dairy_cheese.*'],
                'write' => ['dairy_cheese.write', 'dairy_cheese.settle', 'dairy_cheese.regulatory', 'dairy_cheese.*'],
            ],
        ],
        // Dunning and debt collection: read for finance and sales managers, write for owners, administrators and
        // accountants; the legal steps (Betreibung dossier, messa in mora, releasing an exclusion) can also be granted to
        // another member on its own with debt_collection.escalate (DebtCollectionPolicy).
        'debt_collection' => [
            'read' => ['owner', 'admin', 'accountant', 'accountant_readonly', 'sales_manager'],
            'write' => ['owner', 'admin', 'accountant'],
            'grants' => [
                'read' => ['debt_collection.read', 'debt_collection.write', 'debt_collection.escalate', 'debt_collection.*'],
                'write' => ['debt_collection.write', 'debt_collection.escalate', 'debt_collection.*'],
            ],
        ],
        // Pay data of every employee: owners and administrators, or a member granted payroll.* on the membership (the
        // same rule as PayrollPolicy). Employees read their own payslips and certificates on routes without this check.
        'payroll' => [
            'read' => $managers,
            'write' => $managers,
            'grants' => ['read' => ['payroll.read', 'payroll.write', 'payroll.*'], 'write' => ['payroll.write', 'payroll.*']],
        ],
        // Anybody may be an approver, so every member starts, decides and follows approvals; the policies of the
        // workflow (initiator, assignee, owner or administrator) decide each action.
        'workflow' => ['read' => $anyMember, 'write' => $anyMember],
        'fiscal_retail' => ['read' => $financeReaders, 'write' => ['owner', 'admin', 'accountant', 'sales']],
        // Health data with fiscal codes: the read-only accountant role stays out.
        'health_expenses' => ['read' => $finance, 'write' => $finance],
        'exports' => ['read' => $financeReaders, 'write' => $finance],
        'reporting' => ['read' => $financeReaders, 'write' => $finance],
        'analytics' => ['read' => $financeReaders, 'write' => $finance],
        'communication' => ['read' => $financeReaders, 'write' => ['owner', 'admin', 'accountant', 'sales']],
        'document_trust' => ['read' => $financeReaders, 'write' => $finance],
        // Electronic signatures (FES / FEA / FEQ). Every member may follow and start the signature of a document they can
        // already see; ElectronicSignaturePolicy keeps the provider settings and the policies to owners and administrators.
        'electronic_signature' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'purchasing', 'procurement_manager', 'hr', 'member'],
            'grants' => [
                'read' => ['electronic_signature.read', 'electronic_signature.write', 'electronic_signature.*'],
                'write' => ['electronic_signature.write', 'electronic_signature.*'],
            ],
        ],
        // Intercompany mirror postings, reciprocal reconciliation and the consolidation workflow (Mod 021): finance roles only;
        // the ledgers of every member entity are checked again by ConsolidationAccessGuard.
        'intercompany' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => ['read' => ['intercompany.read', 'intercompany.write', 'intercompany.*', 'gl.*'], 'write' => ['intercompany.write', 'intercompany.*', 'gl.*']],
        ],
        'digital_preservation' => ['read' => $financeReaders, 'write' => $finance],
        // AI cash flow and demand forecasting (Mod 094). forecasting.view reads, forecasting.simulate trains and simulates; the
        // one-click apply of reorder thresholds to the warehouse and planning data is its own module (forecasting.apply_wms).
        'forecasting' => [
            'read' => [...$financeReaders, 'warehouse', 'purchasing', 'procurement_manager', 'sales_manager'],
            'write' => $finance,
            'grants' => ['read' => ['forecasting.view', 'forecasting.simulate', 'forecasting.*'], 'write' => ['forecasting.simulate', 'forecasting.*']],
        ],
        // AI Inbox and OCR extraction (Mod 092). ocr_inbox: the finance team reviews and confirms extracted documents;
        // ocr_capture: every member may send a receipt photo from the app; ocr_settings: owners and admins choose the OCR engine.
        'ocr_inbox' => [
            'read' => [...$financeReaders, 'purchasing', 'procurement_manager', 'quality'],
            'write' => $finance,
            'grants' => ['read' => ['ocr_inbox.view', 'ocr_inbox.*'], 'write' => ['ocr_inbox.review', 'ocr_inbox.*']],
        ],
        // Executive DSS (Mod 093, Issue #214). bi.dss.view reads the cockpit; bi.dss.simulate runs what-if scenarios; bi.dss.export
        // generates the board pack; bi.dss.admin reconciles and rebuilds the data mart. A grant of a higher ability opens the lower reads.
        'bi_dss' => [
            'read' => [...$financeReaders, 'sales_manager', 'procurement_manager'],
            'write' => $finance,
            'grants' => ['read' => ['bi.dss.view', 'bi.dss.simulate', 'bi.dss.export', 'bi.dss.admin', 'bi.dss.*'], 'write' => ['bi.dss.admin', 'bi.dss.*']],
        ],
        'bi_dss_simulate' => ['read' => $finance, 'write' => $finance, 'grants' => ['write' => ['bi.dss.simulate', 'bi.dss.*']]],
        'bi_dss_export' => ['read' => $finance, 'write' => $finance, 'grants' => ['write' => ['bi.dss.export', 'bi.dss.*']]],
        'bi_dss_admin' => ['read' => $managers, 'write' => $managers, 'grants' => ['read' => ['bi.dss.admin', 'bi.dss.*'], 'write' => ['bi.dss.admin', 'bi.dss.*']]],
        'ocr_capture' => ['read' => $anyMember, 'write' => $anyMember],
        // Executive KPI dashboards (Mod 090). kpi_dashboards: any member opens the cockpits their role allows and saves their own
        // layouts (KpiAccess narrows each KPI by role, legal entity, cost center and compensation grant); kpi_dashboards_admin:
        // finance and managers configure threshold alerts and refresh the analytical cubes.
        'kpi_dashboards' => ['read' => $anyMember, 'write' => $anyMember],
        // Italian payroll pre-processing (Mod 077): attendance validation, consultant export, payslip import, accounting import and
        // SEPA salaries are pay data of every employee (owners, administrators or payroll.* on the membership, like payroll).
        // italian_payroll_self: employees open their own payslips and CU; the handler matches the signed-in user to the employee.
        'italian_payroll' => [
            'read' => $managers,
            'write' => $managers,
            'grants' => ['read' => ['payroll.read', 'payroll.write', 'payroll.*'], 'write' => ['payroll.write', 'payroll.*']],
        ],
        'italian_payroll_self' => ['read' => $anyMember, 'write' => $anyMember],
        'kpi_dashboards_admin' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => ['read' => ['kpi.*'], 'write' => ['kpi.*']],
        ],
        // Interactive quotes and proposals (Mod 036). cpq_quotes: the sales team builds, issues, revises and converts quotes;
        // cpq_quotes_admin: managers override the margin guardrail (approve-and-issue).
        'cpq_quotes' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager']],
        'cpq_quotes_admin' => ['read' => ['owner', 'admin', 'sales_manager'], 'write' => ['owner', 'admin', 'sales_manager']],
        // Technical-commercial product configurator (Mod 230): every member reads and configures with live pricing; sales staff confirm
        // configurations and print proposals. Models, rules, mappings and formulas are reserved by the policy to owners, administrators,
        // sales managers and members granted cpq_configurator.manage; industrial cost and margin to cpq_configurator.costs.
        'cpq_configurator' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'production']],
        // The definition of models, rules, mappings and formulas of the configurator: the policy asks for owners, administrators, sales managers and cpq_configurator.manage.
        'cpq_configurator_admin' => ['read' => ['owner', 'admin', 'sales_manager'], 'write' => ['owner', 'admin', 'sales_manager']],
        // Data residency, sovereignty and BYOK/HYOK (Mod 381). sovereignty_policy (sovereignty.policy.read / .manage): owners and
        // administrators (DPO, CISO) read the posture and enforce the residency policy; sovereignty_byok (sovereignty.byok.manage):
        // configure and rotate the customer-managed key and read the KMS log; sovereignty_killswitch (sovereignty.byok.killswitch):
        // the emergency suspension and crypto-shredding, owners only (the handler also asks for a step-up MFA code);
        // sovereignty_attestation (sovereignty.attestation.export): issue and download the signed certificate.
        'sovereignty_policy' => ['read' => $managers, 'write' => $managers, 'grants' => ['read' => ['sovereignty.policy.read', 'sovereignty.*'], 'write' => ['sovereignty.policy.manage', 'sovereignty.*']]],
        'sovereignty_byok' => ['read' => $managers, 'write' => $managers, 'grants' => ['read' => ['sovereignty.byok.manage', 'sovereignty.*'], 'write' => ['sovereignty.byok.manage', 'sovereignty.*']]],
        'sovereignty_killswitch' => ['read' => ['owner'], 'write' => ['owner'], 'grants' => ['read' => ['sovereignty.byok.killswitch'], 'write' => ['sovereignty.byok.killswitch']]],
        'sovereignty_attestation' => ['read' => $managers, 'write' => $managers, 'grants' => ['read' => ['sovereignty.attestation.export', 'sovereignty.*'], 'write' => ['sovereignty.attestation.export', 'sovereignty.*']]],
        // Swiss QR-bill, ISO 20022 and country fiscal documents (Issue #83): finance issues and reads them.
        'swiss_fiscal' => ['read' => $financeReaders, 'write' => $finance],
        // Workforce shift planning (Mod 073). shift_planning: HR, production and managers plan, publish and lock rosters, see the
        // labour cost and decide swaps; shift_planning_self: every employee reads the own agenda, claims open shifts and swaps.
        'shift_planning' => [
            'read' => ['owner', 'admin', 'hr', 'production'],
            'write' => ['owner', 'admin', 'hr', 'production'],
            'grants' => ['read' => ['shift_planning.*'], 'write' => ['shift_planning.*']],
        ],
        // Artisanal gelato, chocolaterie and cold pastry (Mod 398): laboratory staff balance recipes, record lots and HACCP logs and
        // publish the showcase; any member reads recipes, the showcase and the allergen book.
        'artisanal_gelato' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'production', 'technician', 'member']],
        'shift_planning_self' => ['read' => $anyMember, 'write' => $anyMember],
        // Attendance and time tracking (Mod 072). attendance: the personnel office (owners, administrators, HR) reads the time of every employee, decides the
        // correction requests, closes the month for payroll, manages the geofence sites, the kiosk tokens and the profiles, and exports the SECO / LUL audit;
        // attendance_self: every employee clocks, reads the own timesheet and time bank and files correction requests.
        'attendance' => [
            'read' => ['owner', 'admin', 'hr'],
            'write' => ['owner', 'admin', 'hr'],
            'grants' => ['read' => ['attendance.*', 'attendance.write'], 'write' => ['attendance.*', 'attendance.write']],
        ],
        'attendance_self' => ['read' => $anyMember, 'write' => $anyMember],
        // Resource planning and capacity saturation (Mod 079): project managers, HR and production book resources, convert tentative
        // bookings, rebalance overloads and manage the skill matrix; every member reads capacity, the skill matrix and utilization.
        'resource_planning' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'hr', 'production', 'project_manager'],
            'grants' => ['read' => ['resource_planning.*'], 'write' => ['resource_planning.*']],
        ],
        // Italian VAT compliance (Mod 029): registers, plafond, LIPE, annual VAT and CU belong to the accounting roles; the read-only
        // accountant reads them.
        'italian_vat' => ['read' => $financeReaders, 'write' => $finance, 'grants' => ['read' => ['italian_vat.*'], 'write' => ['italian_vat.*']]],
        // Accounts payable (Mod 015): the accounting roles keep the supplier ledger and prepare the payment runs; the read-only accountant
        // reads them. The approval of a payment run (CFO) is a separate module: owners and administrators, or a member granted
        // accounts_payable_approval.write.
        'accounts_payable' => ['read' => $financeReaders, 'write' => $finance, 'grants' => ['read' => ['accounts_payable.*'], 'write' => ['accounts_payable.*']]],
        // Liquidity planning (Mod 017): rolling cash forecast, DSCR / capital / PFN crisis indicators, what-if scenarios and alerts.
        'liquidity_planning' => ['read' => $financeReaders, 'write' => $finance, 'grants' => ['read' => ['liquidity_planning.*'], 'write' => ['liquidity_planning.*']]],
        // Corporate crisis monitoring (Mod 357): rolling DSCR, CCII / Art. 2086 c.c. early warning, Art. 725 CO guardrails, Rangrücktritt registry, stress test.
        'crisis_monitoring' => ['read' => $financeReaders, 'write' => $finance, 'grants' => ['read' => ['crisis_monitoring.*'], 'write' => ['crisis_monitoring.*']]],
        'accounts_payable_approval' => ['read' => $financeReaders, 'write' => $managers],
        // GR/IR month-end closing (Mod 048): the accounting roles and the procurement managers read the closings; the accounting roles and the CFO post and reverse them.
        'procurement_period_closing' => ['read' => [...$financeReaders, 'procurement_manager', 'cfo'], 'write' => [...$finance, 'cfo'], 'grants' => ['read' => ['procurement_period_closing.*'], 'write' => ['procurement_period_closing.*']]],
        // Review of supplier order confirmations beyond the tolerance (Mod 046): approving them moves the promised date and price to the order.
        'procurement_confirmation_review' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'purchasing', 'procurement_manager', 'cfo'], 'grants' => ['read' => ['procurement_confirmation_review.*'], 'write' => ['procurement_confirmation_review.*']]],
        // Swiss VAT compliance (Mod 024): Effective & Saldosteuersatz returns, Bezugsteuer, input tax adjustments, and SuisseTax XML.
        'swiss_vat' => ['read' => $financeReaders, 'write' => $finance, 'grants' => ['read' => ['swiss_vat.*'], 'write' => ['swiss_vat.*']]],
        'ocr_settings' => ['read' => $managers, 'write' => $managers],
        // Workplace health, safety and training (Mod 099). hse: the operational roles read the compliance matrix, the clearance verdict
        // and the physician judgments (outcome and prescriptions); the HSE team (hr, hse, admins) writes certificates, PPE and incidents.
        // hse_medical: who records physician judgments. hse_clinical: clinical notes belong to the occupational physician alone,
        // so owners and admins are deliberately absent (GDPR Art. 9 / nLPD).
        'hse' => [
            'read' => ['owner', 'admin', 'hr', 'hse', 'production', 'technician', 'service_manager', 'project_manager', 'accountant', 'member'],
            'write' => ['owner', 'admin', 'hr', 'hse'],
        ],
        // MRP I & II (Mod 063). mrp_planning: every member reads runs, proposals, pegging and the Gantt; production planners and admins run MRP,
        // level the capacity and move Gantt blocks. mrp_release: firming, releasing and dismissing proposals creates purchase requisitions and
        // production orders, so only the roles that commit materials and capacity do it.
        'mrp_planning' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'production', 'technician', 'purchasing', 'procurement_manager']],
        'mrp_release' => ['read' => ['owner', 'admin', 'production', 'purchasing', 'procurement_manager'], 'write' => ['owner', 'admin', 'production', 'purchasing', 'procurement_manager']],
        // Master Production Schedule (Mod 062). mps_planning: every member reads horizons, matrix and RCCP; production planners and admins import demand,
        // recalculate and edit cells outside the frozen zone. mps_release: releasing the plan to MRP and the management override inside the frozen zone.
        'mps_planning' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'production', 'technician', 'purchasing', 'procurement_manager']],
        'mps_release' => ['read' => ['owner', 'admin', 'production', 'purchasing', 'procurement_manager'], 'write' => ['owner', 'admin', 'production', 'purchasing', 'procurement_manager']],
        'hse_medical' => ['read' => ['owner', 'admin', 'hr', 'hse', 'medico'], 'write' => ['owner', 'admin', 'hr', 'hse', 'medico']],
        'hse_clinical' => ['read' => ['medico'], 'write' => ['medico'], 'grants' => ['read' => ['hse.clinical.read'], 'write' => ['hse.clinical.write']]],
        // AI Services & Cognitive Automation Layer (Mod 093). ai_copilot (ai.copilot.use): every member asks the copilot and drafts
        // messages, each answer limited to what the caller may read; ai_review (ai.suggestions.review): the finance and sales teams
        // work the review queue and the insights; ai_admin (ai.admin.configure): owners and admins set up providers and policies and
        // read the usage and audit trail.
        'ai_copilot' => ['read' => $anyMember, 'write' => $anyMember, 'grants' => ['read' => ['ai.copilot.use', 'ai.*'], 'write' => ['ai.copilot.use', 'ai.*']]],
        'ai_review' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'purchasing', 'procurement_manager', 'warehouse'],
            'write' => [...$finance, 'sales', 'sales_manager', 'purchasing', 'procurement_manager'],
            'grants' => ['read' => ['ai.suggestions.view', 'ai.suggestions.review', 'ai.*'], 'write' => ['ai.suggestions.review', 'ai.*']],
        ],
        'ai_admin' => ['read' => $managers, 'write' => $managers, 'grants' => ['read' => ['ai.admin.configure', 'ai.*'], 'write' => ['ai.admin.configure', 'ai.*']]],
        'forecasting_wms' => [
            'read' => $managers,
            'write' => ['owner', 'admin', 'warehouse', 'purchasing', 'procurement_manager'],
            'grants' => ['write' => ['forecasting.apply_wms', 'forecasting.*']],
        ],
        'integrations' => ['read' => $managers, 'write' => $managers],
        // MCP server (AI clients such as Claude Desktop, Claude Code, Cursor): connections, tokens and the tool-call audit log are for owners and admins.
        'mcp_server' => ['read' => $managers, 'write' => $managers],
        'payment_links' => ['read' => $financeReaders, 'write' => ['owner', 'admin', 'accountant', 'sales']],
        // Personal data of members, minors included: closed to ordinary members. The accountant writes fees and payments
        // only, which the module checks by capability. Instructors, guardians and members use the member area.
        'associations' => ['read' => ['owner', 'admin', 'secretary', 'accountant'], 'write' => ['owner', 'admin', 'secretary', 'accountant']],
        // Workshop staff work the folders; invoices and vehicle sales are reserved by the policy to the invoicing roles.
        'workshop' => [
            'read' => [...$financeReaders, 'sales', 'technician', 'service_manager'],
            'write' => [...$finance, 'sales', 'technician', 'service_manager'],
        ],
        // Site staff measure and book costs; billings are reserved by the policy to the invoicing roles.
        'construction_trades' => [
            'read' => [...$financeReaders, 'sales', 'project_manager', 'technician'],
            'write' => [...$finance, 'sales', 'project_manager', 'technician'],
        ],
        // Children's data: closed to everybody else. The policy splits care (educators), records (management) and
        // billing (management and accountant); the read-only accountant stays out.
        'childcare' => [
            'read' => ['owner', 'admin', 'childcare_manager', 'educator', 'accountant'],
            'write' => ['owner', 'admin', 'childcare_manager', 'educator', 'accountant'],
        ],
        // Hours and amounts of every professional and client: partners and finance only.
        'practice' => ['read' => $financeReaders, 'write' => $finance],
        // Waiting and kitchen staff work orders; the room plan and voids are reserved by the policy to managers.
        'hospitality' => [
            'read' => [...$financeReaders, 'sales', 'member'],
            'write' => ['owner', 'admin', 'sales', 'member'],
        ],
        // Every member announces their own guests; the policy reserves the register of visitors, check-in, the list of
        // who is on site and the kiosks to reception (owner, admin, receptionist). Read-only roles never write.
        'visitors' => ['read' => $anyMember, 'write' => $anyMember],
        // INTRA lists of goods and services with other member states: finance and customs staff. The read-only
        // accountant reads them; read-only roles never write.
        'intrastat' => [
            'read' => [...$financeReaders, 'customs'],
            'write' => [...$finance, 'customs'],
        ],
        // Quality management (non-conformities, CAPA, audits, controlled procedures): every member reads and raises
        // quality issues; owners, administrators, production and service staff manage them. Approving a procedure is
        // reserved by the policy to owners, administrators and members granted quality.approve.
        'quality' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'production', 'technician', 'service_manager', 'procurement_manager', 'member'],
        ],
        // Governance, risk and compliance: every member reads the register and works on the remediation actions they own;
        // the policy reserves the register, the controls library, the audit plan and the calendar to owners, administrators,
        // accountants and members granted governance.manage, and the management decisions (accepting a risk, approving a
        // plan, verifying an action) to owners, administrators and members granted governance.approve.
        'governance' => ['read' => $anyMember, 'write' => $anyMember],
        // Business trips and travel expenses: every member requests and follows their own trips. The policy lets owners,
        // administrators, HR and accountants see every trip, approve (also travel.approve) and maintain the rate tables
        // (also travel.rates); owners, administrators and accountants (also travel.reconcile) record advances and reconcile.
        'travel' => ['read' => $anyMember, 'write' => $anyMember],
        // Expense reports (Mod 075): every member files their own; ExpenseReportPolicy reserves approval and payout to managers and finance.
        'expense_management' => ['read' => $anyMember, 'write' => $anyMember],
        // Tender management (Mod 169): bids, vault documents and offers are finance work; TenderManagementPolicy keeps the award conversion to owners, administrators and accountants.
        'tender_management' => ['read' => $financeReaders, 'write' => $finance],
        // Configure-price-quote: every member reads the configurable models and configurations; sales staff configure
        // and quote. Models, options and rules are reserved by the policy to owners, administrators, sales managers and
        // members granted configurator.manage; approving a configuration below the minimum margin to owners,
        // administrators, sales managers and members granted configurator.approve.
        'configurator' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager'],
        ],
        // Supplier onboarding, qualification and bank detail changes: purchasing and finance staff only. Approving a
        // bank detail change is reserved by the policy to owners, administrators, accountants and members granted
        // supplier_portal.bank_approve; the requester never approves their own request. Quality managers review the
        // compliance dossier of the suppliers. Emergency overrides of the compliance block (supplier_portal.compliance_override)
        // are reserved by the policy to owners, administrators and procurement managers.
        'supplier_portal' => [
            'read' => [...$financeReaders, 'purchasing', 'procurement_manager', 'quality'],
            'write' => [...$finance, 'purchasing', 'procurement_manager', 'quality'],
        ],
        // Lease accounting (IFRS 16, OIC, Swiss GAAP FER): right-of-use assets and lease liabilities are ledger data,
        // so the module is for finance only; the read-only accountant reads it and never writes.
        'leases' => ['read' => $financeReaders, 'write' => $finance],
        // ESG and carbon accounting: every member reads; owners, administrators, accountants and operational staff keep
        // the activity data. Reopening a closed period and approving a materiality assessment are reserved by the policy
        // to owners, administrators and members granted sustainability.approve.
        'sustainability' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'production', 'technician', 'procurement_manager', 'member'],
        ],
        // Facility management: every member books rooms and desks and raises service requests; the policy reserves
        // buildings, spaces, inspections and meters to facility managers and operators. Read-only roles never write.
        'facility' => ['read' => $anyMember, 'write' => $anyMember],
        // Planning and budgeting (controlling): every member reads; owners, administrators, accountants and department
        // staff keep versions, lines and drivers. Approving, rejecting and locking a version are reserved by the policy
        // to owners, administrators and members granted budgeting.approve. The spend lock (Mod 019) adds budgeting.control.manage
        // (spend rules, thresholds, actual volumes: owners, administrators and accountants have it) and budgeting.override.approve
        // (the CFO decision on an override request: owners and administrators have it).
        'budgeting' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'production', 'procurement_manager', 'sales_manager', 'member'],
        ],
        // Controlling (analytical cost accounting, margin control, working capital KPIs, budgets with rolling forecast):
        // finance, sales management and production read; owners, administrators and accountants keep cost centers, jobs,
        // allocation rules and plans. Running allocations needs controlling.allocations.run (owners, administrators and
        // accountants have it) and approving or locking a plan budgeting.approve, both reserved by the policy.
        'controlling' => [
            'read' => [...$financeReaders, 'sales_manager', 'production', 'procurement_manager'],
            'write' => [...$finance, 'production'],
        ],
        // Industrial and analytical cost accounting (Mod 018): finance, sales management and production read; owners,
        // administrators and accountants keep centers, rules, drivers and manual analytical postings. Running, consolidating
        // and reversing apportionment cycles is reserved by the policy to analytical.apportionment.run.
        'analytical_accounting' => [
            'read' => [...$financeReaders, 'sales_manager', 'production', 'procurement_manager'],
            'write' => [...$finance],
        ],
        // Sales and operations planning (S&OP): every member reads; planners, production, purchasing and finance staff keep
        // the scenarios, plan lines and capacity data. Approving, rejecting, locking and publishing a plan are reserved by
        // the policy to owners, administrators and members granted planning.approve.
        'planning' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'production', 'procurement_manager', 'sales_manager', 'member'],
        ],
        // Fleet management (company vehicles): every member reads; owners, administrators, accountants and operational
        // staff keep vehicles, fuel, services, deadlines and fines. Read-only roles never write.
        'fleet' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'production', 'technician', 'procurement_manager', 'member'],
        ],
        // Business intelligence (dashboards, pivots, calculated measures, snapshots): every member reads what is shared with
        // them; the datasets themselves stay limited by the module of their data. Managers and finance design and share.
        'business_intelligence' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'sales_manager', 'procurement_manager', 'service_manager', 'project_manager', 'member'],
        ],
        // Platform: the recycle bin (restore or destroy deleted records) is for owners and administrators; the notification centre is personal and has no module rule.
        'platform' => ['read' => $managers, 'write' => $managers],
        // Marketplace (connectors holding credentials of external systems): only owners and administrators manage them.
        'marketplace' => ['read' => $managers, 'write' => $managers],
        // Plugin framework (Mod 106): only owners and administrators browse, install, configure and monitor plugins (they run code next to company data
        // and hold secrets of external systems); every member reads the declarative widgets the installed plugins render in the UI slots.
        'plugins' => ['read' => $managers, 'write' => $managers],
        'plugin_slots' => ['read' => $anyMember, 'write' => $managers],
        // Event management (events, sessions, tickets, registrations, check-in): every member reads; owners,
        // administrators, accountants, sales and service staff keep them.
        'events' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'service_manager', 'member'],
        ],
        // Product lifecycle management (change orders, item revisions): every member reads; owners, administrators,
        // production, technical and purchasing staff keep them. Deciding a change order is reserved to its approvers.
        'plm' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'production', 'technician', 'procurement_manager', 'member'],
        ],
        // Volume rebates and trade promotions: finance and sales roles read; owners, administrators, accountants, sales
        // managers and purchasing managers keep agreements (customers and suppliers), accruals, settlements and promotions.
        'rebates' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'procurement_manager'],
            'write' => [...$finance, 'sales_manager', 'procurement_manager'],
        ],
        // GDO trade terms (Mod 231): framework contracts with retail chains, tiered year-end rebates, trade promotions, monthly
        // accruals and settlements. Finance and sales roles read; owners, administrators, accountants and sales managers write.
        // GdoTradeTermsPolicy reserves running and reversing the accrual and settling to finance (or gdo_trade_terms.settle).
        'gdo_trade_terms' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales_manager'],
            'grants' => [
                'read' => ['gdo_trade_terms.read', 'gdo_trade_terms.write', 'gdo_trade_terms.settle', 'gdo_trade_terms.*'],
                'write' => ['gdo_trade_terms.write', 'gdo_trade_terms.settle', 'gdo_trade_terms.*'],
            ],
        ],
        // Industrial laundries and linen / workwear rental (Mod 177): tunnel gate scans, par stock contracts, PPE wash limits, RABC
        // batches and the monthly bill. Finance, sales and warehouse roles read; owners, administrators, accountants, sales
        // managers and the warehouse and production staff of the laundry write. IndustrialLaundryPolicy reserves consolidating the
        // monthly bill and drafting its invoice to finance (or industrial_laundry.bill).
        'industrial_laundry' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'warehouse', 'production'],
            'write' => [...$finance, 'sales_manager', 'warehouse', 'production'],
            'grants' => [
                'read' => ['industrial_laundry.read', 'industrial_laundry.write', 'industrial_laundry.bill', 'industrial_laundry.*'],
                'write' => ['industrial_laundry.write', 'industrial_laundry.bill', 'industrial_laundry.*'],
            ],
        ],
        // Statutory financial statements (Mod 167): XBRL civil-code and Swiss CO / Swiss GAAP FER dossier, notes, crisis indicators, PDF/A
        // deposit package. Finance roles read; owners, administrators and accountants write. StatutoryFinancialsPolicy reserves locking,
        // reopening and filing a dossier to finance (or statutory_financials.file).
        'statutory_financials' => [
            'read' => [...$financeReaders],
            'write' => [...$finance],
            'grants' => [
                'read' => ['statutory_financials.read', 'statutory_financials.write', 'statutory_financials.file', 'statutory_financials.*'],
                'write' => ['statutory_financials.write', 'statutory_financials.file', 'statutory_financials.*'],
            ],
        ],
        // Passenger transport (Mod 176): bookings, dispatch, fleet, driver compliance, tachograph archive, NCC service sheets, concierge
        // and school bus contracts. Finance, dispatchers and operations managers read and write; PassengerTransportPolicy reserves
        // invoicing to finance (or passenger_transport.bill).
        'passenger_transport' => [
            'read' => [...$financeReaders, 'dispatcher', 'operations_manager', 'sales', 'sales_manager'],
            'write' => [...$finance, 'dispatcher', 'operations_manager'],
            'grants' => [
                'read' => ['passenger_transport.read', 'passenger_transport.write', 'passenger_transport.bill', 'passenger_transport.*'],
                'write' => ['passenger_transport.write', 'passenger_transport.bill', 'passenger_transport.*'],
            ],
        ],
        // Customer satisfaction surveys (Mod 245): NPS / CSAT / CES templates, dispatch monitor, closed-loop detractor recovery and the
        // ISO 9001 § 9.1.2 analytics. Sales, service and quality roles work the recovery queue; finance and managers read the analytics.
        'customer_satisfaction' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'operations_manager', 'support_manager', 'dispatcher', 'technician'],
            'write' => [...$finance, 'sales_manager', 'operations_manager', 'support_manager'],
            'grants' => [
                'read' => ['customer_satisfaction.read', 'customer_satisfaction.write', 'customer_satisfaction.*'],
                'write' => ['customer_satisfaction.write', 'customer_satisfaction.*'],
            ],
        ],
        // Distribution, multi-warehouse and transfers - DRP (Issue #271): warehouse, purchasing and operations roles plan the network;
        // every member reads. Consignment settlements and transfers follow the inventory write roles.
        'distribution' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'warehouse', 'purchasing', 'operations_manager', 'sales_manager', 'technician', 'member'],
            'grants' => [
                'read' => ['distribution.read', 'distribution.write', 'distribution.*'],
                'write' => ['distribution.write', 'distribution.*'],
            ],
        ],
        // Swiss eBill (Mod 025): direct SIX Paynet / PostFinance transmission of issued invoices, the participant directory of the customers, the
        // lifecycle monitor and the settlement via camt.054. Finance configures and sends; sales roles read the delivery state of their invoices.
        'swiss_ebill' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales_manager'],
            'grants' => [
                'read' => ['swiss_ebill.read', 'swiss_ebill.write', 'swiss_ebill.*'],
                'write' => ['swiss_ebill.write', 'swiss_ebill.*'],
            ],
        ],
        // PagoPA & eBill hub (Mod 351): pagoPA debt positions with IUV payment notices, RT receipts, FDR reporting flows and the three-way bank reconciliation
        // (Italy), and the multi-biller Swiss eBill hub with recipient discovery and QR-bill fallback (Switzerland). Finance and operations managers write;
        // sales roles read the collection state of their invoices.
        'pagopa_ebill' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'sales_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['pagopa_ebill.read', 'pagopa_ebill.write', 'pagopa_ebill.*'],
                'write' => ['pagopa_ebill.write', 'pagopa_ebill.*'],
            ],
        ],
        // OpenAPI.com Invoice (invoice.openapi.com): SDI / EU e-invoicing, Italian receipts and e-receipts, stores and cashiers, callbacks and API logs.
        // Finance configures and transmits; sales roles read the delivery state of their invoices.
        'openapi_invoice' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales_manager'],
            'grants' => [
                'read' => ['openapi_invoice.read', 'openapi_invoice.write', 'openapi_invoice.*'],
                'write' => ['openapi_invoice.write', 'openapi_invoice.*'],
            ],
        ],
        // Subcontracting (Mod 065): conto lavoro passivo/attivo, stock at subcontractors and the Art. 53 DPR 633/72 register. Production,
        // procurement and operations plan, dispatch and receive; finance reads and exports the register. SubcontractingPolicy
        // adds the fine-grained subcontracting.* permissions (view, create, dispatch, receive, ledger.export).
        // Foreign VAT refund (Mod 227): ledger of the foreign VAT, claims to the EU portal / ESTV / Pescara, mandates of the fiscal representatives
        // and the accounting of the refund. Finance roles work on it; purchasing and operations managers read the split of their documents.
        'foreign_vat_refund' => [
            'read' => [...$financeReaders, 'procurement_manager', 'operations_manager'],
            'write' => [...$finance],
            'grants' => [
                'read' => ['foreign_vat_refund.read', 'foreign_vat_refund.write', 'foreign_vat_refund.*'],
                'write' => ['foreign_vat_refund.write', 'foreign_vat_refund.*'],
            ],
        ],
        // Bonded warehouses, IVA warehouses (Art. 50-bis) and AEO (Mod 353): MRN bonded stock ledger, CGU guarantee, TD22 / TD23 self-invoices and the
        // AEO audit log. The customs manager ("customs") and the fiscal manager (finance roles) write; warehouse and operations managers read.
        'bonded_warehouses' => [
            'read' => [...$financeReaders, 'customs', 'warehouse', 'operations_manager'],
            'write' => [...$finance, 'customs'],
            'grants' => [
                'read' => ['bonded_warehouses.read', 'bonded_warehouses.write', 'bonded_warehouses.*'],
                'write' => ['bonded_warehouses.write', 'bonded_warehouses.*'],
            ],
        ],
        // Olive oil mills and grain mills (Mod 297): crop deliveries, weighbridge, milling cycles, molenda settlements, tanks and the SIAN oil register.
        // Finance, warehouse and operations managers write (the mill floor works on the deliveries and the tanks); purchasing and sales read.
        'olive_mill' => [
            'read' => [...$financeReaders, 'warehouse', 'operations_manager', 'purchasing', 'sales'],
            'write' => [...$finance, 'warehouse', 'operations_manager'],
            'grants' => [
                'read' => ['olive_mill.read', 'olive_mill.write', 'olive_mill.*'],
                'write' => ['olive_mill.write', 'olive_mill.*'],
            ],
        ],
        // Private schools (Mod 312): academic setup, enrolments and tuition, class register, report cards and the ministerial exports. The roles of a
        // school (teacher, school administrator, family) are specific to it, so the module opens to every member and the policies of the module
        // (ClassRegisterPolicy, EnrollmentContractPolicy, ReportCardPolicy, TuitionInstallmentPolicy) decide what each role may do.
        'private_school' => [
            'read' => $anyMember,
            'write' => $anyMember,
            'grants' => [
                'read' => ['private_school.read', 'private_school.write', 'private_school.*'],
                'write' => ['private_school.write', 'private_school.*'],
            ],
        ],
        // Ski and snowboard schools, alpine guides and outdoor centres (Mod 286): instructor roster, planning board, group courses, packages and payouts.
        // Finance and operations managers write (the school secretariat plans and bills); sales and HR read.
        'ski_school' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'hr'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['ski_school.read', 'ski_school.write', 'ski_school.*'],
                'write' => ['ski_school.write', 'ski_school.*'],
            ],
        ],
        // Eyewear manufacturing (Mod 378): collection models, variant matrix, parametric BOM, production lots through the subcontracting chain,
        // agent sample bags, the B2B trade fair order grid and the EU MDR / PPE compliance documents. Finance, warehouse, operations and sales
        // (the showroom takes the orders) write; purchasing reads (the subcontractors).
        'eyewear' => [
            'read' => [...$financeReaders, 'warehouse', 'operations_manager', 'purchasing', 'sales'],
            'write' => [...$finance, 'warehouse', 'operations_manager', 'sales'],
            'grants' => [
                'read' => ['eyewear.read', 'eyewear.write', 'eyewear.*'],
                'write' => ['eyewear.write', 'eyewear.*'],
            ],
        ],
        // Smartphone, PC and electronics repair shops (Mod 396): intake, bench board, parts, quotes, dealers and buyback. Counter staff and technicians
        // write (the technician closes tickets and fits parts); finance reads and bills. The unlock credentials and the checklist override are
        // narrower: see RepairPolicy.
        'erepair' => [
            'read' => [...$financeReaders, 'operations_manager', 'service_manager', 'sales', 'technician', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'sales', 'technician'],
            'grants' => [
                'read' => ['erepair.read', 'erepair.write', 'erepair.*'],
                'write' => ['erepair.write', 'erepair.*'],
            ],
        ],
        // 1D / 2D cutting stock and nesting optimizer (Mod 359): jobs, demand, stock profiles, WMS reusable remnants, solving and shop-floor execution.
        // Finance and operations managers plan; production roles (technician, member) execute the cuts.
        // Universal supplier catalogue (Mod 205): price list import, virtual ETIM catalogue, multi-supplier comparison, price diff alerts and margin protection.
        // Buyers and finance write; any member reads the catalogue (estimators search it while quoting).
        'supplier_catalog' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'purchasing', 'procurement_manager', 'department_manager', 'division_director', 'cfo', 'ceo', 'sales_manager', 'member'],
            'grants' => [
                'read' => ['supplier_catalog.read', 'supplier_catalog.write', 'supplier_catalog.*'],
                'write' => ['supplier_catalog.write', 'supplier_catalog.*'],
            ],
        ],
        'cutting' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'service_manager', 'technician', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician', 'member'],
            'grants' => [
                'read' => ['cutting.read', 'cutting.write', 'cutting.*'],
                'write' => ['cutting.write', 'cutting.*'],
            ],
        ],
        // Equine veterinary clinics, riding schools and stables (Mod 377): equine dossier, DPA / antidoping medication, PPE, farrier, reproduction, cryo tank, stable and syndicate billing.
        // Finance and operations managers write; the clinic staff roles write the clinical records; sales and HR read.
        'equine' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'service_manager', 'technician', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician'],
            'grants' => [
                'read' => ['equine.read', 'equine.write', 'equine.*'],
                'write' => ['equine.write', 'equine.*'],
            ],
        ],
        // Swimming pools, wellness centers and water treatment (Mod 362): installations and technical rooms, water chemistry with the Langelier index, dosing, seasonal
        // contracts, campaigns, visits with van stock deduction and the UNI 10637 / SIA 385/9 self-control register. Finance and operations managers write; field
        // technicians write the visits and the water logs.
        'pool_wellness' => [
            'read' => [...$financeReaders, 'operations_manager', 'service_manager', 'sales', 'technician', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician'],
            'grants' => [
                'read' => ['pool_wellness.read', 'pool_wellness.write', 'pool_wellness.*'],
                'write' => ['pool_wellness.write', 'pool_wellness.*'],
            ],
        ],
        // Notary offices (Mod 361): deed dossiers, repertory, MUI, dedicated account L. 147/2013 and Art. 15 billing. Finance and operations managers
        // write; sales and members read. The escrow release stays inside the module write grant but is blocked by a domain rule (clean transcription).
        'notary' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'member'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['notary.read', 'notary.write', 'notary.*'],
                'write' => ['notary.write', 'notary.*'],
            ],
        ],
        // AI governance and PII gateway (Mod 208): owners and administrators, or a member (the DPO) granted ai_governance.* permissions on the membership.
        // AiGovernancePolicy then asks the exact ability (view, manage_policies, manage_budgets, review_hitl, manage_opt_outs). `ai_governance_self` is the
        // self service of every member: the own opt-out, the status of a subject and the option lists.
        'ai_governance' => [
            'read' => $managers,
            'write' => $managers,
            'grants' => [
                'read' => ['ai_governance.view', 'ai_governance.manage_policies', 'ai_governance.manage_budgets', 'ai_governance.review_hitl', 'ai_governance.manage_opt_outs', 'ai_governance.*'],
                'write' => ['ai_governance.manage_policies', 'ai_governance.manage_budgets', 'ai_governance.review_hitl', 'ai_governance.manage_opt_outs', 'ai_governance.*'],
            ],
        ],
        'ai_governance_self' => ['read' => $anyMember, 'write' => $anyMember],
        // International tax rules engine (Mod 184): time-versioned VAT / MWST rates, the cross-border decision matrix, EU OSS / IOSS returns and the Swiss
        // mail-order regime. Finance roles read and write; the reference rates and rules (tenant_id null) are read-only for every company.
        'tax_engine' => [
            'read' => [...$financeReaders, 'operations_manager'],
            'write' => $finance,
            'grants' => [
                'read' => ['tax_engine.read', 'tax_engine.write', 'tax_engine.*'],
                'write' => ['tax_engine.write', 'tax_engine.*'],
            ],
        ],
        // Dynamic multi-currency price lists (Issue #455): rounding profiles, pegged price lists, FX corridors and the guided repricing. Finance and
        // sales roles read; owners, administrators, accountants and sales managers write. Unlocking a margin alert is further limited by the policy to
        // owners, administrators, sales managers and the members granted `approve-margin-override`.
        'fx_pricing' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'procurement_manager'],
            'write' => [...$finance, 'sales_manager'],
            'grants' => [
                'read' => ['fx_pricing.read', 'fx_pricing.write', 'fx_pricing.*'],
                'write' => ['fx_pricing.write', 'fx_pricing.*'],
            ],
        ],
        // Margin protection of quotes and sales orders: whoever writes quotes and orders evaluates their margin (the check stores the alerts).
        'fx_pricing_guard' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'procurement_manager'],
            'write' => [...$finance, 'sales', 'sales_manager'],
            'grants' => [
                'read' => ['fx_pricing_guard.read', 'fx_pricing_guard.write', 'fx_pricing_guard.*', 'approve-margin-override'],
                'write' => ['fx_pricing_guard.write', 'fx_pricing_guard.*', 'approve-margin-override'],
            ],
        ],
        // AI orchestrator (Mod 119): the routing, residency, budget and keys of the AI models are administered by owners and admins (write), read by
        // finance (the cost report). The business roles call the models and search the indexed records; a plain member needs the grant
        // ai.orchestrator.invoke. The budget cap of the company bounds what the calls can cost.
        'ai_orchestrator' => [
            'read' => [...$financeReaders],
            'write' => $managers,
            'grants' => [
                'read' => ['ai.orchestrator.view', 'ai.orchestrator.configure', 'ai.orchestrator.*'],
                'write' => ['ai.orchestrator.configure', 'ai.orchestrator.*'],
            ],
        ],
        'ai_orchestrator_invoke' => [
            'read' => [...$managers, 'accountant', 'sales', 'sales_manager', 'operations_manager', 'procurement_manager', 'service_manager', 'project_manager', 'production'],
            'write' => $managers,
            'grants' => [
                'read' => ['ai.orchestrator.invoke', 'ai.orchestrator.*'],
                'write' => ['ai.orchestrator.configure', 'ai.orchestrator.*'],
            ],
        ],
        // Fiscal printers and CH/IT receipt compliance (Mod 086): finance reads the devices, receipts and closures; finance and sales (the till) emit,
        // void and return receipts, take terminal payments and close the fiscal day.
        'fiscal_printers' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales', 'sales_manager'],
            'grants' => [
                'read' => ['fiscal_printers.read', 'fiscal_printers.write', 'fiscal_printers.*'],
                'write' => ['fiscal_printers.write', 'fiscal_printers.*'],
            ],
        ],
        // Nutrition practice (Mod 270): patient records, anthropometry/BIA, meal plans, care packages and healthcare billing. Practitioners (finance and
        // operations roles) read and write every record; a patient (role member) only reaches the patient app endpoints (`nutrition_patient`), limited by the
        // policy to the record linked to the own user.
        'nutrition' => [
            'read' => [...$financeReaders, 'operations_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['nutrition.read', 'nutrition.write', 'nutrition.*'],
                'write' => ['nutrition.write', 'nutrition.*'],
            ],
        ],
        // Print engine and visual document designer (Mod 142): finance, sales and operations roles read the templates; finance and operations roles design them
        // (layout, protected regulatory zones, letterheads, rollback). The system templates are read-only for everyone.
        'print_designer' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['print_designer.read', 'print_designer.write', 'print_designer.*'],
                'write' => ['print_designer.write', 'print_designer.*'],
            ],
        ],
        // Certified mail gateway (Mod 306): PEC / REM and IncaMail / PrivaSphere mailboxes, the acts with their peremptory deadlines, replies and the hand-over to
        // the digital preservation. Finance and operations roles read and write; the `certified_mail.manage` grant also receives the 24 hour escalations.
        'certified_mail' => [
            'read' => [...$financeReaders, 'operations_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['certified_mail.read', 'certified_mail.write', 'certified_mail.manage', 'certified_mail.*'],
                'write' => ['certified_mail.write', 'certified_mail.manage', 'certified_mail.*'],
            ],
        ],
        // Conversational portal AI bot (Mod 307): channel configuration, the knowledge base and the live handoff desk of the customer care operators.
        'portal_chatbot' => [
            'read' => [...$financeReaders, 'operations_manager', 'service_manager', 'sales', 'technician'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician'],
            'grants' => [
                'read' => ['portal_chatbot.read', 'portal_chatbot.write', 'portal_chatbot.manage', 'portal_chatbot.*'],
                'write' => ['portal_chatbot.write', 'portal_chatbot.manage', 'portal_chatbot.*'],
            ],
        ],
        // Software house, system integrator and MSP operations (Mod 281): prepaid-hours contracts and their ledger, SLA matrices and timers, cloud subscriptions
        // with pro-rata and distributor reconciliation, the customer CMDB and the executive KPIs. Finance and operations managers write; technicians link the
        // assets to the tickets they work.
        'msp' => [
            'read' => [...$financeReaders, 'operations_manager', 'service_manager', 'sales', 'technician'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician'],
            'grants' => [
                'read' => ['msp.read', 'msp.write', 'msp.*'],
                'write' => ['msp.write', 'msp.*'],
            ],
        ],
        // SIEM, active sessions and technical logs (Mod 113): tenant owners and administrators; a CISO or a DPO is granted `siem.read` (read-only: the
        // dashboard, the access log, the technical errors, the personal data journal) or `siem.write` (also ends sessions and generates the inspection
        // packages) in the permissions of the tenant_user pivot. Every member lists and ends the own sessions (/security/me/sessions, no module).
        'siem' => [
            'read' => $managers,
            'write' => $managers,
            'grants' => [
                'read' => ['siem.read', 'siem.write', 'siem.*'],
                'write' => ['siem.write', 'siem.*'],
            ],
        ],
        // Responsibility center accounting (Mod 226): cost / revenue / profit / investment centers, internal transfers, ROCE and ROI. Finance roles work the
        // module; the read-only roles consult it. Single users can be granted responsibility_centers.view / .manage on the membership.
        'responsibility_centers' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['responsibility_centers.view', 'responsibility_centers.manage', 'responsibility_centers.*'],
                'write' => ['responsibility_centers.manage', 'responsibility_centers.*'],
            ],
        ],
        // OECD transfer pricing and CH-IT intercompany management fees (Mod 226): agreements, benchmark corridors, cost plus runs, corridor monitor and the
        // country file / benefit test dossier. Finance roles work the module; approving a run (TransferPricingPolicy::approve) needs owner / admin or
        // tp_runs.approve, exporting the country file tp_country_file.export or write access.
        'transfer_pricing' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['transfer_pricing.read', 'intercompany_agreements.manage', 'tp_runs.execute', 'tp_runs.approve', 'tp_benchmarks.manage', 'tp_country_file.export', 'transfer_pricing.*'],
                'write' => ['intercompany_agreements.manage', 'tp_runs.execute', 'tp_runs.approve', 'tp_benchmarks.manage', 'transfer_pricing.*'],
            ],
        ],
        // Collection remittances (Mod 146): Ri.Ba. CBI, SEPA SDD / LSV+ / BDD, SBF invoice advance and factoring, direct debit mandates, bank credit lines
        // and unpaid returns. Finance roles work the whole module; the read-only roles consult it.
        'collection_remittances' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['collection_remittances.read', 'collection_remittances.write', 'collection_remittances.*', 'treasury.*'],
                'write' => ['collection_remittances.write', 'collection_remittances.*', 'treasury.*'],
            ],
        ],
        // Bills of exchange and checks portfolio (Mod 229): vault, endorsement, renewal, bank presentation lists, castelletto, unpaid returns and protests.
        // Finance roles work the whole module; the read-only roles consult it.
        'bills_portfolio' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['bills_portfolio.read', 'bills_portfolio.write', 'bills_portfolio.*', 'treasury.*'],
                'write' => ['bills_portfolio.write', 'bills_portfolio.*', 'treasury.*'],
            ],
        ],
        // Corporate insurance and claims (Mod 225): policy register, insured assets, premium competence plan, year-end premium adjustment and claim
        // dossiers. Finance roles work the whole module; the read-only roles consult it.
        'corporate_insurance' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['corporate_insurance.read', 'corporate_insurance.write', 'corporate_insurance.*'],
                'write' => ['corporate_insurance.write', 'corporate_insurance.*'],
            ],
        ],
        // Debt, leasing and bank guarantees (Mod 147): loans and mortgages, leases (OIC 12 / IFRS 16 / FER 13), guarantees and the net financial position.
        'debt_and_leasing' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['debt_and_leasing.read', 'debt_and_leasing.write', 'debt_and_leasing.*', 'treasury.*'],
                'write' => ['debt_and_leasing.write', 'debt_and_leasing.*', 'treasury.*'],
            ],
        ],
        // Strategic financial planning (Mod 228): multi-year three statement plans, scenarios, stress tests and covenant / Art. 2086 c.c. / Art. 725 CO monitoring.
        // Finance roles work the whole module; the read-only roles consult it.
        'strategic_financial_planning' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['strategic_financial_planning.read', 'strategic_financial_planning.write', 'strategic_financial_planning.*', 'treasury.*'],
                'write' => ['strategic_financial_planning.write', 'strategic_financial_planning.*', 'treasury.*'],
            ],
        ],
        // Advanced industrial cost accounting (Mod 148): controllers and finance run the BAB allocation, the ABC costing and the inventory valuation;
        // production and operations managers read the results and maintain the drivers.
        'industrial_costing' => [
            'read' => [...$financeReaders, 'operations_manager', 'production'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['industrial_costing.read', 'industrial_costing.write', 'industrial_costing.*'],
                'write' => ['industrial_costing.write', 'industrial_costing.*'],
            ],
        ],
        // Manufacturing costing (Mod 067): standard cost rollups, WIP ledgers, settlement and production variance analysis. Finance and operations
        // read and maintain; freezing a rollup version (manufacturing.costing.freeze) and settling an order (manufacturing.costing.settle) are reserved by
        // the policy to owners, administrators, accountants and members granted those permissions.
        'manufacturing_costing' => [
            'read' => [...$financeReaders, 'operations_manager', 'production'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['manufacturing.costing.view', 'manufacturing.costing.manage', 'manufacturing_costing.read', 'manufacturing_costing.write', 'manufacturing_costing.*'],
                'write' => ['manufacturing.costing.manage', 'manufacturing_costing.write', 'manufacturing_costing.*'],
                'freeze' => ['manufacturing.costing.freeze', 'manufacturing_costing.*'],
                'settle' => ['manufacturing.costing.settle', 'manufacturing_costing.*'],
            ],
        ],
        // Group consolidation (Mod 383): ownership tree, reporting packages, translation, intercompany eliminations and consolidated statements of the group.
        // Finance reads and maintains it; finalizing a perimeter (group_consolidation.finalize) is reserved by the policy to owners, administrators,
        // accountants and members granted that permission. Reading the ledger of a member company also requires the ledger read access on that company.
        'group_consolidation' => [
            'read' => [...$financeReaders],
            'write' => [...$finance],
            'grants' => [
                'read' => ['group_consolidation.read', 'group_consolidation.write', 'group_consolidation.*'],
                'write' => ['group_consolidation.write', 'group_consolidation.*'],
                'finalize' => ['group_consolidation.finalize', 'group_consolidation.*'],
            ],
        ],
        // Grants, R&D tax credits, Transizione 5.0 and Innosuisse (Mod 385): finance and operations managers write; finance readers read.
        'grants' => [
            'read' => [...$financeReaders, 'operations_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['grants.read', 'grants.write', 'grants.*'],
                'write' => ['grants.write', 'grants.*'],
            ],
        ],
        // Custom fields, form builder and print/PDF template designer (Mod 010, Issue #254): every member reads the definitions and templates (forms and
        // prints need them); owners and administrators write them.
        'custom_fields' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin'],
            'grants' => [
                'read' => ['custom_fields.read', 'custom_fields.write', 'custom_fields.*'],
                'write' => ['custom_fields.write', 'custom_fields.*'],
            ],
        ],
        // Master Data Management (Mod 145): registry lookup, duplicate detection, merge and deduplication queue. Everyone who maintains the partner
        // registry reads and checks duplicates; merging rewrites accounting references, so only finance and sales managers write.
        'mdm' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'procurement_manager', 'operations_manager', 'member'],
            'write' => [...$finance, 'sales', 'sales_manager', 'procurement_manager'],
            'grants' => [
                'read' => ['mdm.read', 'mdm.write', 'mdm.*'],
                'write' => ['mdm.write', 'mdm.*'],
            ],
        ],
        'nutrition_patient' => [
            'read' => [...$financeReaders, 'operations_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'member'],
            'grants' => [
                'read' => ['nutrition_patient.read', 'nutrition_patient.write', 'nutrition_patient.*', 'nutrition.*'],
                'write' => ['nutrition_patient.write', 'nutrition_patient.*', 'nutrition.*'],
            ],
        ],
        // Omnichannel POS terminal (Mod 085): terminals, cashier sessions, checkout with split payments, offline order sync, X and blind Z reports. Cashiers
        // are sales users; finance and operations managers manage the terminals and read the reports.
        'pos_terminal' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales'],
            'write' => [...$finance, 'operations_manager', 'sales'],
            'grants' => [
                'read' => ['pos_terminal.read', 'pos_terminal.write', 'pos_terminal.*'],
                'write' => ['pos_terminal.write', 'pos_terminal.*'],
            ],
        ],
        // Private security and vigilance (Mod 282): the module "private_security_vigilance" opens the reads (view); every area of writes has its own module so a
        // role can be granted one area only: guards (manage_guards), licenses (manage_licenses), shifts (schedule_shifts), field operations (guard terminals),
        // dispatch (dispatch_alarms) and billing (bill_contracts). The guards on the street are members: they scan, trigger the man-down and close interventions.
        'private_security_vigilance' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'service_manager', 'member'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['private_security_vigilance.read', 'private_security_vigilance.view', 'private_security_vigilance.write', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.write', 'private_security_vigilance.*'],
            ],
        ],
        'private_security_guards' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'service_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'hr'],
            'grants' => [
                'read' => ['private_security_vigilance.view', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.manage_guards', 'private_security_vigilance.*'],
            ],
        ],
        'private_security_licenses' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'service_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'hr'],
            'grants' => [
                'read' => ['private_security_vigilance.view', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.manage_licenses', 'private_security_vigilance.*'],
            ],
        ],
        'private_security_shifts' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'service_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager'],
            'grants' => [
                'read' => ['private_security_vigilance.view', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.schedule_shifts', 'private_security_vigilance.*'],
            ],
        ],
        'private_security_field' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'service_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'member'],
            'grants' => [
                'read' => ['private_security_vigilance.view', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.field', 'private_security_vigilance.*'],
            ],
        ],
        'private_security_dispatch' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'service_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager'],
            'grants' => [
                'read' => ['private_security_vigilance.view', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.dispatch_alarms', 'private_security_vigilance.*'],
            ],
        ],
        'private_security_billing' => [
            'read' => [...$financeReaders, 'operations_manager', 'service_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['private_security_vigilance.view', 'private_security_vigilance.*'],
                'write' => ['private_security_vigilance.bill_contracts', 'private_security_vigilance.*'],
            ],
        ],
        // Outpatient surgery clinic (Mod 309): operating block booking, WHO checklist, implants, narcotics, claims and fee splits. Finance and operations roles
        // work the whole clinic; a doctor (role member) only reaches the doctor portal (`surgery_clinic_doctor`), limited by the policy to the own staff record.
        'surgery_clinic' => [
            'read' => [...$financeReaders, 'operations_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['surgery_clinic.read', 'surgery_clinic.write', 'surgery_clinic.*'],
                'write' => ['surgery_clinic.write', 'surgery_clinic.*'],
            ],
        ],
        'surgery_clinic_doctor' => [
            'read' => [...$financeReaders, 'operations_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'member'],
            'grants' => [
                'read' => ['surgery_clinic_doctor.read', 'surgery_clinic_doctor.write', 'surgery_clinic_doctor.*', 'surgery_clinic.*'],
                'write' => ['surgery_clinic_doctor.write', 'surgery_clinic_doctor.*', 'surgery_clinic.*'],
            ],
        ],
        // University and higher education student information system (Mod 400): degree programs, careers, study plans, tuition, exam sessions and graduation.
        // The registrar office (finance and operations roles) writes everything; teachers (permission `university_sis.teacher`) grade the sessions of the own
        // courses; students (role member) only reach the student endpoints (`university_sis_student`), limited by the access gate to the own career.
        'university_sis' => [
            'read' => [...$financeReaders, 'operations_manager'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['university_sis.read', 'university_sis.write', 'university_sis.teacher', 'university_sis.registrar', 'university_sis.*'],
                'write' => ['university_sis.write', 'university_sis.teacher', 'university_sis.registrar', 'university_sis.*'],
            ],
        ],
        'university_sis_student' => [
            'read' => [...$financeReaders, 'operations_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'member'],
            'grants' => [
                'read' => ['university_sis_student.read', 'university_sis_student.write', 'university_sis_student.*', 'university_sis.teacher', 'university_sis.*'],
                'write' => ['university_sis_student.write', 'university_sis_student.*', 'university_sis.teacher', 'university_sis.*'],
            ],
        ],
        // Consignment stock (Mod 186): conto deposito / call-off stock, goods on approval and loan for use with the 365 day statutory deadline and the register of
        // Art. 50 co. 5-bis DL 331/1993. Finance, operations and sales write; members read.
        'consignment_stock' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'member'],
            'write' => [...$finance, 'operations_manager', 'sales'],
            'grants' => [
                'read' => ['consignment_stock.read', 'consignment_stock.write', 'consignment_stock.*'],
                'write' => ['consignment_stock.write', 'consignment_stock.*'],
            ],
        ],
        // Returnable transport items (Mod 234): RTI containers, demurrage and sanitation cycles. Operations, sales and finance write; members read.
        'rti' => [
            'read' => [...$financeReaders, 'operations_manager', 'warehouse_manager', 'sales', 'member'],
            'write' => [...$finance, 'operations_manager', 'warehouse_manager', 'sales'],
            'grants' => [
                'read' => ['rti.read', 'rti.write', 'rti.*'],
                'write' => ['rti.write', 'rti.*'],
            ],
        ],
        // Workshop and tire shop vertical (Mod 124): vehicle registry and service book, tire hotel, work orders, planner, campaigns. Every member reads;
        // finance, operations, service, warehouse and sales roles write.
        'workshop_tire_shop' => [
            'read' => $anyMember,
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician', 'warehouse', 'warehouse_manager', 'sales', 'sales_manager'],
            'grants' => [
                'read' => ['workshop_tire_shop.read', 'workshop_tire_shop.write', 'workshop_tire_shop.*'],
                'write' => ['workshop_tire_shop.write', 'workshop_tire_shop.*'],
            ],
        ],
        // CMMS (Issue #202): asset registry, preventive plans, work orders, spare parts. Every member reads; operations, service and the technicians write.
        'cmms' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'operations_manager', 'service_manager', 'technician'],
            'grants' => [
                'read' => ['cmms.read', 'cmms.write', 'cmms.*'],
                'write' => ['cmms.write', 'cmms.*'],
            ],
        ],
        // Industrial EAM / CMMS (Mod 149, issue #395): asset hierarchy, preventive plans, breakdown dispatch, work orders with LOTO, MRO critical spares and the
        // statutory safety register (SUVA / EKAS, D.Lgs. 81/08). Every member reads; operations, service and the technicians write.
        'industrial_eam' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'operations_manager', 'service_manager', 'technician', 'production'],
            'grants' => [
                'read' => ['industrial_eam.read', 'industrial_eam.write', 'industrial_eam.*'],
                'write' => ['industrial_eam.write', 'industrial_eam.*'],
            ],
        ],
        // Multi-branch (Mod 185): branches / local units, sectional sequences, geographic price lists and separate VAT activities (Art. 36 DPR 633/72). Every member
        // reads (the branch selector needs the list of the branches); owners, admins and accountants write, the assignment of the users included.
        'multi_branch' => [
            'read' => $anyMember,
            'write' => $finance,
            'grants' => [
                'read' => ['multi_branch.read', 'multi_branch.write', 'multi_branch.*'],
                'write' => ['multi_branch.write', 'multi_branch.*'],
            ],
        ],
        // Job cost allocation and three level full costing (Mod 204): overhead pools, allocation keys, indirect hours reconciliation and consolidation of the
        // monthly runs. Finance (controllers, CFO) writes; project managers and members read.
        'job_cost_allocation' => [
            'read' => [...$financeReaders, 'project_manager', 'operations_manager', 'member'],
            'write' => [...$finance],
            'grants' => [
                'read' => ['job_cost_allocation.read', 'job_cost_allocation.write', 'job_cost_allocation.*'],
                'write' => ['job_cost_allocation.write', 'job_cost_allocation.*'],
            ],
        ],
        // Tax payment compliance (Mod 165): F24 delegations, credit offsets, ravvedimento operoso and Swiss tax installments. Finance writes; operations and members read.
        'tax_payments' => [
            'read' => [...$financeReaders, 'operations_manager', 'member'],
            'write' => [...$finance],
            'grants' => [
                'read' => ['tax_payments.read', 'tax_payments.write', 'tax_payments.*'],
                'write' => ['tax_payments.write', 'tax_payments.*'],
            ],
        ],
        // Shared fiscal engine (Mod 107): country strategies, effective-dated rule table and the preventive XML schema pipeline. Finance writes company rules; operations and members read.
        'fiscal_engine' => [
            'read' => [...$financeReaders, 'operations_manager', 'member'],
            'write' => [...$finance],
            'grants' => [
                'read' => ['fiscal_engine.read', 'fiscal_engine.write', 'fiscal_engine.*'],
                'write' => ['fiscal_engine.write', 'fiscal_engine.*'],
            ],
        ],
        // Dangerous goods (Mod 236): ADR / SDR / RID classification, the 1,000 point rule, mixed loading, UFI / OPChim data and the tracked SDS dispatch.
        // Finance and operations managers write; sales and members read the compliance panels.
        'dangerous_goods' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'member'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['dangerous_goods.read', 'dangerous_goods.write', 'dangerous_goods.*'],
                'write' => ['dangerous_goods.write', 'dangerous_goods.*'],
            ],
        ],
        // Packaging, returnable containers and environmental contributions (Mod 151): CONAI (IT) and SWICO / SENS / INOBAT / VetroSwiss (CH) contributions, deposits
        // and periodic declarations. Finance and operations managers write; sales and members read the panels.
        'packaging_compliance' => [
            'read' => [...$financeReaders, 'operations_manager', 'sales', 'member'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['packaging_compliance.read', 'packaging_compliance.write', 'packaging_compliance.*'],
                'write' => ['packaging_compliance.write', 'packaging_compliance.*'],
            ],
        ],
        // Integrated QMS + CMMS (Mod 066, issue #199): inspection plans, inspections, NCR details, 8D reports, plant asset profiles, maintenance plans,
        // condition monitoring and maintenance work orders. Every member reads; plant, quality and service staff write. Signing off an 8D closure and
        // overriding an inspection disposition are reserved by the policy to owners, administrators and members granted quality_maintenance.approve.
        'quality_maintenance' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'production', 'technician', 'service_manager', 'operations_manager', 'member'],
            'grants' => [
                'read' => ['quality_maintenance.read', 'quality_maintenance.write', 'quality_maintenance.*'],
                'write' => ['quality_maintenance.write', 'quality_maintenance.*'],
                'approve' => ['quality_maintenance.approve', 'quality_maintenance.*'],
            ],
        ],
        // Intellectual property, royalties and Patent Box (Mod 384): IP portfolio, annuities, employee inventor awards, licensing agreements, royalty statements
        // and the CH / IT Patent Box ledgers. Finance and operations managers write; HR and the other readers of finance only read.
        'intellectual_property' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['intellectual_property.read', 'intellectual_property.write', 'intellectual_property.*'],
                'write' => ['intellectual_property.write', 'intellectual_property.*'],
            ],
        ],
        // Official statistical surveys UST/BFS and ISTAT (Mod 360): obligations, compilation from the ledgers, plausibility cockpit, overrides, export and receipts.
        // Finance and operations managers write; HR and members only read.
        'statistical_surveys' => [
            'read' => [...$financeReaders, 'operations_manager', 'hr', 'member'],
            'write' => [...$finance, 'operations_manager'],
            'grants' => [
                'read' => ['statistical_surveys.read', 'statistical_surveys.write', 'statistical_surveys.*'],
                'write' => ['statistical_surveys.write', 'statistical_surveys.*'],
            ],
        ],
        // Solar PV and BESS O&M (Mod 397): plants, digital twin, telemetry, thermography, washing and the regulatory calendar. Operations and field staff
        // write; SolarOmPolicy reserves the generation of invoices and credit notes (the `bill` ability) to owners, administrators and accountants.
        'solar_om' => [
            'read' => [...$financeReaders, 'operations_manager', 'technician', 'member'],
            'write' => [...$finance, 'operations_manager', 'technician', 'member'],
            'grants' => [
                'read' => ['solar_om.read', 'solar_om.write', 'solar_om.bill', 'solar_om.*'],
                'write' => ['solar_om.write', 'solar_om.bill', 'solar_om.*'],
            ],
        ],
        // Green care (Mod 126): sites, seasonal contracts, crews, routes, phytosanitary diary and green waste. Crews close their own stops and
        // write the diary; finance and operations manage contracts and billing.
        'green_care' => [
            'read' => [...$financeReaders, 'operations_manager', 'service_manager', 'technician', 'project_manager', 'member'],
            'write' => [...$finance, 'operations_manager', 'service_manager', 'technician', 'member'],
            'grants' => [
                'read' => ['green_care.read', 'green_care.write', 'green_care.*'],
                'write' => ['green_care.write', 'green_care.*'],
            ],
        ],
        'subcontracting' => [
            'read' => [...$financeReaders, 'production', 'procurement_manager', 'operations_manager', 'sales_manager', 'technician'],
            'write' => [...$finance, 'production', 'procurement_manager', 'operations_manager'],
            'grants' => [
                'read' => ['subcontracting.view', 'subcontracting.read', 'subcontracting.write', 'subcontracting.create', 'subcontracting.dispatch', 'subcontracting.receive', 'subcontracting.ledger.export', 'subcontracting.*'],
                'write' => ['subcontracting.write', 'subcontracting.create', 'subcontracting.dispatch', 'subcontracting.receive', 'subcontracting.*'],
            ],
        ],
        // Down-payment chain (Mod 203): advance invoices (TD02), pro-forma requests, earnest money and security deposits, the final
        // settlement with the multi-rate deduction and the advance credit notes. Sales plan and emit; finance resolves deposits, settles
        // and credits. DownPaymentPolicy adds the fine-grained down_payments.* permissions.
        'down_payments' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales_manager'],
            'grants' => [
                'read' => ['down_payments.view', 'down_payments.read', 'down_payments.write', 'down_payments.create', 'down_payments.emit', 'down_payments.deposit.resolve', 'down_payments.settle', 'down_payments.credit_note', 'down_payments.*'],
                'write' => ['down_payments.write', 'down_payments.create', 'down_payments.emit', 'down_payments.deposit.resolve', 'down_payments.settle', 'down_payments.credit_note', 'down_payments.*'],
            ],
        ],
        // Franchise network governance (Mod 244): the franchise director (owner, administrator, franchise_director) governs the network,
        // the area manager audits the stores assigned to them, the franchisee owner and manager use the portal of their own store.
        // FranchiseNetworkPolicy reserves every action to its role.
        'franchise_network' => [
            'read' => $anyMember,
            'write' => [...$finance, 'franchise_director', 'area_manager', 'franchisee_owner', 'franchisee_manager'],
            'grants' => [
                'read' => ['franchise_network.read', 'franchise_network.write', 'franchise_network.manage', 'franchise_network.audit', 'franchise_network.portal', 'franchise_network.*'],
                'write' => ['franchise_network.write', 'franchise_network.manage', 'franchise_network.audit', 'franchise_network.portal', 'franchise_network.*'],
            ],
        ],
        // Product catalog (Mod 052): every member reads; owners, administrators, accountants, warehouse, purchasing and sales roles
        // maintain products, variant matrices, kits, units of measure and the CH / IT classification, and import / export the catalog.
        'product_catalog' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'warehouse', 'purchasing', 'sales', 'sales_manager', 'member'],
            'grants' => [
                'read' => ['product_catalog.read', 'product_catalog.write', 'product_catalog.*'],
                'write' => ['product_catalog.write', 'product_catalog.*'],
            ],
        ],
        // Corporate conventions, partner employee discounts and welfare cards (Mod 358): sales and finance roles read and write the
        // conventions, the till and the welfare vouchers; ConventionPolicy reserves the B2B invoice of the employer quota and the
        // settlement of welfare vouchers to finance (or corporate_conventions.bill).
        'corporate_conventions' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales', 'sales_manager'],
            'grants' => [
                'read' => ['corporate_conventions.read', 'corporate_conventions.write', 'corporate_conventions.bill', 'corporate_conventions.*'],
                'write' => ['corporate_conventions.write', 'corporate_conventions.bill', 'corporate_conventions.*'],
            ],
        ],
        // Advanced pricing (price lists, cascading discounts, promotions, margin guardrails): finance and sales roles read;
        // owners, administrators, accountants and sales managers write. Authorizing a below-margin document is further
        // limited by the policy to owners, administrators and the role of the margin policy.
        'pricing' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager', 'procurement_manager'],
            'write' => [...$finance, 'sales_manager'],
        ],
        // Credit risk and collections: finance and sales roles read; owners, administrators, accountants and sales
        // managers score customers, work the cases and request limits. Deciding a credit limit request and writing a
        // case off are reserved by the policy to owners, administrators and members granted credit-management.approve.
        'credit-management' => [
            'read' => [...$financeReaders, 'sales', 'sales_manager'],
            'write' => [...$finance, 'sales_manager'],
        ],
        // Dock scheduling and yard management (Mod 237): carrier appointments, gate kiosk, yard board and the dwell time / demurrage audit. Every member
        // reads; warehouse, procurement and logistics staff operate; DockSchedulingPolicy reserves the dock configuration to managers.
        'dock_scheduling' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'manager', 'operator', 'production', 'warehouse', 'technician', 'procurement_manager', 'purchasing', 'member'],
            'grants' => [
                'read' => ['dock_scheduling.read', 'dock_scheduling.write', 'dock_scheduling.manage', 'dock_scheduling.*'],
                'write' => ['dock_scheduling.write', 'dock_scheduling.manage', 'dock_scheduling.*'],
            ],
        ],
        // Advanced warehouse management (RF tasks, slotting, cross-docking, docks, waves): every member reads; owners,
        // administrators, accountants and warehouse, production and procurement staff run the floor. Read-only roles never write.
        'wms' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'production', 'warehouse', 'technician', 'procurement_manager', 'purchasing', 'member'],
        ],
        // Transportation management (carriers, tariffs, transport orders, trips, quotes, freight audit): every member
        // reads; owners, administrators, accountants and logistics, sales and procurement staff keep the records.
        'transportation' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'warehouse', 'sales', 'sales_manager', 'purchasing', 'procurement_manager', 'production', 'member'],
        ],
        // Talent and learning, learning side: every member reads the catalogue and answers the open surveys; owners,
        // administrators and HR keep courses, paths, enrolments and surveys. The policy reserves the lists that show other
        // employees (enrolments, certificates, compliance, survey results) to those roles and to members granted
        // talent_learning.manage.
        'talent_learning' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'hr']],
        // Talent and learning, planning side: succession plans and merit proposals hold pay data, so owners, administrators,
        // HR and payroll only. Approving a merit proposal is reserved by the policy to owners, administrators and members
        // granted talent_planning.approve.
        'talent_planning' => ['read' => ['owner', 'admin', 'hr', 'payroll'], 'write' => ['owner', 'admin', 'hr', 'payroll']],
        // Returns and warranty (RMA): sales and warehouse staff handle the returns; authorising a return, overriding the
        // return window and deciding a warranty claim are reserved by the policy to owners, administrators and members
        // granted returns.approve.
        'returns' => ['read' => $anyMember, 'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'warehouse', 'purchasing', 'service_manager', 'technician', 'member']],
        // Collaboration (global search, comments with mentions, shared tags, record timeline): every member reads and writes.
        // Each record type also needs read access to its own module, checked per request by the collaboration registry.
        'collaboration' => ['read' => $anyMember, 'write' => $anyMember],
        // Van Selling & Offline Field Sales (Mod 233, Issue #479): mobile van warehouses, global load DDT, field routes,
        // GS1-128 variable-weight sales, dedicated fiscal sectionals, thermal printing, offline delta sync & EOD settlement.
        'van_sales_and_field_force' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'warehouse', 'dispatcher', 'operations_manager', 'member'],
            'grants' => [
                'read' => ['van_sales.view', 'van_sales.manage', 'van_sales.settle', 'van_sales.credit_override', 'van_sales.*'],
                'write' => ['van_sales.manage', 'van_sales.settle', 'van_sales.credit_override', 'van_sales.*'],
            ],
        ],
        // Epic [Dominio 04] SD#139 — Sales Bounded Context (Mod 033-042).
        'sales_bounded_context' => [
            'read' => $anyMember,
            'write' => ['owner', 'admin', 'accountant', 'sales', 'sales_manager', 'member'],
            'grants' => [
                'read' => ['sales_bc.view', 'sales_bc.manage', 'sales_bc.approve_margin', 'sales_bc.*'],
                'write' => ['sales_bc.manage', 'sales_bc.approve_margin', 'sales_bc.*'],
            ],
        ],
        // Bulk import/export, data quality and reversible bulk updates (Mod 104, Issue #279).
        'bulk_operations' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['bulk_operations.read', 'bulk_operations.view', 'bulk_operations.write', 'bulk_operations.manage', 'bulk_operations.rollback', 'bulk_operations.*'],
                'write' => ['bulk_operations.write', 'bulk_operations.manage', 'bulk_operations.rollback', 'bulk_operations.*'],
            ],
        ],
        // Guided Data Migration & Import/Export Wizard (Mod 104, Issue #253).
        'data_migration' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['data_migration.read', 'data_migration.view', 'data_migration.write', 'data_migration.manage', 'data_migration.execute', 'data_migration.rollback', 'data_migration.*'],
                'write' => ['data_migration.write', 'data_migration.manage', 'data_migration.execute', 'data_migration.rollback', 'data_migration.*'],
            ],
        ],

        // Italian Esterometro & Reverse Charge Self-Invoicing (Mod 027, Issue #287).
        'esterometro' => [
            'read' => $financeReaders,
            'write' => $finance,
            'grants' => [
                'read' => ['esterometro.read', 'esterometro.view', 'esterometro.write', 'esterometro.manage', 'esterometro.send', 'esterometro.*'],
                'write' => ['esterometro.write', 'esterometro.manage', 'esterometro.send', 'esterometro.*'],
            ],
        ],
    ],

    /*
    | Members with these roles can never write, on any route. The check runs in the tenant middleware because the
    | routes of routes/api.php do not all declare a module, so leaving a role out of the write lists is not enough.
    */
    'read_only_roles' => ['accountant_readonly'],

    /*
    | Named POST routes that only simulate (they save nothing), so a read-only member may call them.
    */
    'read_only_safe_routes' => ['olive-mill.settlements.preview', 'crisis-monitoring.stress-test'],

    /*
    | What an API key may be granted, as "<module>.<read|write>" (checked by module.access) or "<resource>:<read|write>"
    | (checked by api.scope on the public API under /api/v1/public). The key takes the place of the role in the check.
    */
    'api_key_scopes' => [
        'reporting.read',
        'invoices:read',
        'invoices:write',
        'clients:read',
        'f24:read',
        'templates:read',
    ],

    /*
    | The module whose role rules bound each resource scope: a key can never be given a scope on a module its creator
    | cannot read (or write, for a :write scope).
    */
    'api_key_scope_modules' => [
        'invoices' => 'invoicing',
        'clients' => 'crm',
        'f24' => 'treasury',
        'templates' => 'communication',
    ],
];
