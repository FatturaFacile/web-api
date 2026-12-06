- `procurement` master data (slice B2/W2) is ported with 50 endpoints under `procurement/*` plus `invoice-approvals/matrices`: suppliers
  CRUD, catalogues, price breaks and offers, contracts with lines, balance and call-offs, supplier qualification, documents and
  evaluations, performance, scorecards and SRM (dashboard, scorecards), spend, open-order and price-variance analytics,
  document flow, price checks, procurement settings, procurement approval matrices, supplier invoice approval matrices and the
  show/submit of a supplier invoice approval. Responses use the standard `ApiResponse` envelope (Laravel returned bare resources
  on some of these routes); deleting a supplier document or a procurement approval matrix answers 204. Deviations and stand-ins:
  a supplier shares the id of its CRM contact (`Supplier.Id == Contact.Id`); `IBuyingFigures` and `ISupplierInvoiceApprovals`
  are the ports to the purchase tables, with EF defaults in `FatturaFacile.Infrastructure/Buying` (the NCR, RFQ responsiveness and
  blocked-invoice figures are empty until the quality and RFQ slices land); the price check reads the invoice lines from the
  request and does not parse a supplier invoice XML; approver existence is checked against the tenant members; the approval
  workflow instance of a submitted invoice is not created (`workflow_instance_id` stays null) until the workflow slice is
  ported. Unit and HTTP tests were written but, per the project rules, not run locally, so the coverage target is unverified.
