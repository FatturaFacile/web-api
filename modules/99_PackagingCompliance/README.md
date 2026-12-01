# Packaging, returnable containers and environmental contributions (Mod 151, Issue #397)

Module `Modules\PackagingCompliance` (feature / permission key `packaging_compliance`). Tables `packaging_tariffs`, `product_packaging_specs`,
`partner_environmental_profiles`, `returnable_container_types`, `returnable_packaging_ledger`, `environmental_contribution_entries`,
`environmental_declarations`, `environmental_declaration_lines` (+ column `invoice_items.environmental_line`).

* Italy: CONAI contribution (CAC) by material (steel, aluminum, paper, wood, plastic bands A1 A2 B1 B2 C, glass, composite, bioplastic), customer status
  (standard user, producer / first assignee, habitual exporter Mod. 6.5 with plafond %, small trader, exempt), legend "Contributo Ambientale CONAI assolto",
  returnable deposits under art. 15 c. 1 n. 4 DPR 633/72 (SDI nature N1), declarations Mod. 6.1 / 6.2 / 6.5 summary / 6.10.
* Switzerland: vRG / TAR of SWICO, SENS, INOBAT and VetroSwiss / PRS in CHF, deposits outside the consideration (art. 18 LIVA, Info IVA 04 AFC),
  consortium reports.
* An unreturned container (`due_return_date` passed, `open_unreturned_qty > 0`) is billed as a taxable sale by `ReconcileAndBillUnreturnedContainersHandler`
  (API `POST packaging/returnables/reconcile`, console `packaging:reconcile-unreturned-containers`, scheduled daily).
* Every text is seeded (group `PKG`, `PackagingComplianceTranslations` + `PackagingComplianceUiFrontendTranslations`): none lives in the frontend.
* The reference tariffs and the CONAI status rules are REFERENCE values to be checked against the consortium circulars in force.

## API (all under `/api/v1`, envelope `{success, message, data, meta}`; errors RFC 7807 with `code`)

| Method + path | Body / query | Result `data` |
|---|---|---|
| GET `packaging/options` | | `{country, currency, materials[], levels[], schemes[], tariff_bases[], conai_statuses[], display_modes[], container_kinds[], partner_roles[], movement_types[], billing_statuses[], deposit_regimes[], period_types[], declaration_statuses[], declaration_forms{IT[],CH[]}, tariff_codes{SWICO[],SENS[],INOBAT[],VETROSWISS[]}, containers[container]}` |
| GET `products/{id}/packaging-spec` | | `{product_id, levels[spec]}` |
| PUT `products/{id}/packaging-spec` | `{levels:[spec]}` (replaces the levels) | `{product_id, levels[spec]}` |
| POST `packaging/estimate` | `{product_id, quantity, contact_id?, date?, levels?[spec]}` | `{country, currency, date, levels[{level, material, packages, weight_kg}], contributions[contribution], total_net, total_gross, total_exempt, display_mode, notices[{code,text}], warnings[{code,message}]}` |
| GET / PUT `contacts/{id}/environmental-profile` | `{conai_status, exemption_plafond_percentage, exemption_protocol_reference?, exemption_valid_until?, display_mode?}` | profile |
| GET `packaging/tariffs` | `country_iso, scheme, active_on, q, per_page, page` | `tariff[]` + page meta |
| POST / PUT / DELETE `packaging/tariffs[/{id}]` | tariff fields | `tariff` (global rows are read-only) |
| GET / POST / PUT / DELETE `packaging/container-types[/{id}]` | `{code, container_type, name, product_id?, deposit_unit_value, currency, max_return_days, is_active}` | `container` |
| GET `packaging/returnables/ledger` | `partner_id, partner_role, container_type_id, container_kind, billing_status, overdue, from, to, per_page, page` | `entry[]` + page meta |
| GET `packaging/returnables/balances` | same filters | `balance[]`, meta `{total_deposit_held, overdue_partners}` |
| GET `packaging/returnables/partners/{id}/statement` | | `{partner{id,name,country}, balances[balance], entries[entry], totals{deposit_held, overdue_qty}}` |
| POST `packaging/returnables/movements` | `{partner_id, partner_role, container_type_id, movement_type(DELIVERY_OUT|RETURN_IN|ADJUSTMENT), quantity, document_type?, document_id?, document_date?, notes?}` | `entry` (201) |
| POST `packaging/returnables/reconcile` | `{partner_id?, reference_date?, emit?}` | `{reference_date, partners_billed, containers_billed, invoices[{invoice_id, invoice_number, partner_id, partner_name, status, total_gross, currency, containers[{container_type_id, code, quantity}]}]}` |
| GET `ddt/{id}/packaging` | | `{document_id, document_type, country, contributions[contribution], display_mode, notices[{code,text}], returnables[entry]}` |
| GET `ddt/{id}/packaging/suggestions` | | `{containers[{container_type_id, code, name, suggested_quantity}]}` |
| GET `invoices/{id}/packaging` | | `{document_id, document_type, status, can_recalculate, country, contributions[contribution], deposit_lines[{item_id, description, quantity, unit_price, line_total, natura, regime, container_type_id}], notices[{code,text}], totals{contribution_net, contribution_gross, contribution_exempt, deposit_total}}` |
| POST `invoices/{id}/packaging/recalculate` | draft invoices only | same as above |
| GET `packaging/declarations` | `country_iso, form, status, per_page, page` | `declaration[]` + page meta |
| POST `packaging/declarations/preview` | `{country_iso, consortium_or_form_code, period_type, period_start, period_end?}` | `declaration` (id null, status DRAFT, not stored) |
| POST `packaging/declarations` | same | `declaration` (201, stored as DRAFT) |
| GET `packaging/declarations/{id}` | | `declaration` |
| POST `packaging/declarations/{id}/finalize` | | `declaration` (FINALIZED) |
| GET `packaging/declarations/{id}/export` | `format=csv|pdf|xml` | file download (marks the declaration EXPORTED) |

Shapes: `spec {level, material, units_per_package, packaging_unit_weight_kg, returnable_container_type_id, swico_sens_tariff_code_ch,
inobat_battery_category_ch, vetroswiss_prs_code_ch, battery_weight_kg, units_subject_to_vrg, conai_paid_upstream}`;
`contribution {scheme, tariff_code, material, weight_kg, units, rate_per_kg, rate_per_unit, gross_amount, exempt_amount, net_amount, exemption_percentage, display_mode, currency}`;
`tariff {id, country_iso, scheme, tariff_code, material, basis, rate_per_ton, rate_per_kg, rate_per_unit, currency, valid_from, valid_to, label_key, custom_label, is_global}`;
`container {id, code, container_type, name, product_id, deposit_unit_value, currency, max_return_days, is_active}`;
`entry {id, partner_id, partner_name, partner_role, document_type, document_id, document_date, due_return_date, container_type_id, container_code, container_name, container_type, movement_type, delivered_qty, returned_qty, billed_qty, open_unreturned_qty, balance_at_partner, deposit_unit_value, deposit_total_amount, currency, vat_exempt_regime, billing_status, is_overdue, billed_invoice_id, deposit_invoice_id, notes}`;
`balance {partner_id, partner_name, partner_role, container_type_id, container_code, container_name, container_type, delivered_qty, returned_qty, billed_qty, open_qty, deposit_held, overdue_qty, oldest_due_date, currency}`;
`declaration {id, country_iso, period_type, period_start, period_end, consortium_or_form_code, total_weight_kg, total_units, exempt_amount, total_amount, currency, status, finalized_at, exported_at, lines[{tariff_code, material, total_weight_kg, total_weight_tons, total_units, exempt_weight_kg, exempt_amount, net_weight_kg, net_units, contribution_amount}]}`.

Quantities and amounts are JSON numbers. Enum label keys: `PKG.V.<KIND>.<VALUE>` (kinds `MATERIAL`, `LEVEL`, `SCHEME`, `BASIS`, `CONAI_STATUS`, `DISPLAY`,
`CONTAINER`, `ROLE`, `MOVEMENT`, `BILLING`, `REGIME`, `PERIOD`, `FORM`, `DECL_STATUS`); tariff code labels `PKG.TARIFF.<CODE>`; screens `PKG.UI.*`.
