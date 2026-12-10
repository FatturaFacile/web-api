- `app-v1-procurement` (slice B2/W5) is ported: the v1 requisitions (`procurement/purchase-requisitions`: index, store, show,
  update, destroy, `budget-preview`, `submit`, `approve`, `reject`, `pending-approvals`, `convert`, `one-click-action`), the
  legacy requisitions (`procurement/requisitions`: index, store, show, update, destroy, `submit-approval`, `approve`, `reject`,
  `cancel`), the RFQs (`procurement/rfqs`: index, store, `from-requisitions`, show, update, `publish`, `issue`,
  `extend-deadline`, `comparison`, `comparison-matrix`, `quotes`, `award`, `cancel`), the RFQ attachments
  (`procurement/rfqs/{id}/attachments`: store, update, download, destroy) and the public supplier portal
  (`public/rfq-portal/{token}`: show, `attachments/{id}/download`, `bid`, `decline`; anonymous, rate limited, 401 for an unknown
  token and 410 for an expired link or a closed request). Deviations: one unified column set replaces the legacy backend's dual
  legacy/new requisition columns (the legacy routes expose the aliases `requestor_user_id` and `required_by_date`); every
  response uses the `ApiResponse` envelope; the approval chain is the default legacy delegation tiers (department manager
  from 0, division director from 1000, CFO from 10000.01) mapped onto tenant roles (owner/admin stand in for the manager
  tiers) because the workflow engine and the approval matrices are not ported; the budget gateway is
  `NoBudgetConfiguredGateway` (nothing is ever over budget); the catalog resolver only checks that the product exists (the
  supplier catalog is not ported); no approver or supplier mail, push or one-click tokens exist, so `one-click-action` always
  answers 410 and `publish`/`issue` (the same operation) return the supplier portal tokens once in the response, only their
  SHA-256 hash is stored, and the buyer shares the link; the RFQ bid scoring weights price (lowest landed cost scores 100), lead
  time, payment terms and a supplier rating that is not modelled (every supplier scores 100), the total cost of ownership equals
  the landed cost (financing is not modelled) and the scores are computed on read, not stored; the supplier `rating` and the
  RFQ expiry job (`under_evaluation`/`expired` transitions) are not ported; `award` creates one draft purchase order per awarded
  supplier and `convert` one for the chosen supplier (the order does not point back to the requisition or the RFQ: the links
  are kept in `purchase_requisition_document_links` and on the RFQ lines); attachments are stored by
  `IRfqAttachmentStore`, whose default writes to `storage/rfq-attachments` next to the application (replace it before
  production). Suppliers are `Contact` rows. The pending-approvals, approve and reject routes are guarded by `procurement`
  only (the legacy backend also requires `workflow`). Gapless numbers use the document types `purchase_requisition` (`PR-`) and `rfq`
  (`RFQ-`). The unit and HTTP tests were written but, per the project rules, not run locally, so the coverage target is
  unverified.
