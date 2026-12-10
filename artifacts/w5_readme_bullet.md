- `app-v1-procurement` (slice B2/W5) is ported **for the purchase requisitions only**: the v1 routes
  (`procurement/purchase-requisitions`: index, store, show, update, destroy, `budget-preview`, `submit`, `approve`, `reject`,
  `pending-approvals`, `convert`, `one-click-action`) and the legacy routes (`procurement/requisitions`: index, store, show,
  update, destroy, `submit-approval`, `approve`, `reject`, `cancel`). **Not ported yet:** the RFQ endpoints (index, store,
  from-requisitions, show, update, publish, issue, extend-deadline, comparison, comparison-matrix, quotes, award, cancel), the
  RFQ attachments and the public RFQ supplier portal (the RFQ domain entities and EF configurations exist and are mapped, but
  have no handlers or controllers). Deviations: one unified column set replaces the legacy backend's dual legacy/new requisition columns
  (the legacy routes expose the aliases `requestor_user_id` and `required_by_date`); every response uses the `ApiResponse`
  envelope instead of raw resources; the approval chain is the default legacy delegation tiers (department manager from 0,
  division director from 1000, CFO from 10000.01) mapped onto tenant roles (owner/admin stand in for the manager tiers), because
  the workflow engine and the approval matrices are not ported; the budget gateway is `NoBudgetConfiguredGateway` (nothing is
  ever over budget) and the catalog resolver only checks that the product exists (the supplier catalog is not ported); no
  approver mail or push is sent; the one-click email action always answers 410 because no signed tokens are issued; `convert`
  creates a draft purchase order for one supplier (the conversion to an RFQ is part of the unported RFQ slice). Suppliers are
  `Contact` rows. The pending-approvals, approve and reject routes are guarded by `procurement` only (the legacy backend also requires
  `workflow`). Gapless numbers use the document types `purchase_requisition` (`PR-`) and `rfq` (`RFQ-`). Unit and HTTP tests
  were written but, per the project rules, not run locally, so the coverage target is unverified.
