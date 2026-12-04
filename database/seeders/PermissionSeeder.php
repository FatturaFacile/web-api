<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\LookupCategory;
use App\Models\LookupItem;
use App\Models\LookupItemTranslation;

class PermissionSeeder extends GlobalDataSeeder
{
    /**
     * Seed standardized enterprise permissions into the global lookup catalog.
     */
    protected function seedGlobalData(): void
    {
        $category = LookupCategory::updateOrCreate(
            ['code' => 'enterprise_permission'],
            [
                'name' => 'Permessi di Sistema / Enterprise RBAC Permissions',
                'description' => 'Granular permissions catalog across all ERP modules',
                'is_system' => true,
            ]
        );

        $permissions = [
            ['code' => 'crm.view', 'label_it' => 'Visualizzazione CRM', 'label_en' => 'View CRM Records'],
            ['code' => 'crm.manage', 'label_it' => 'Gestione Completa CRM', 'label_en' => 'Full CRM Management'],
            ['code' => 'sales.orders.create', 'label_it' => 'Creazione Ordini Vendita', 'label_en' => 'Create Sales Orders'],
            ['code' => 'sales_orders.approve_credit', 'label_it' => 'Sblocco Ordini Bloccati per Fido', 'label_en' => 'Release Orders Blocked by Credit'],
            ['code' => 'invoicing.issue', 'label_it' => 'Emissione Fatture Attive', 'label_en' => 'Issue Sales Invoices'],
            ['code' => 'procurement.po.approve', 'label_it' => 'Approvazione Ordini Acquisto', 'label_en' => 'Approve Purchase Orders'],
            ['code' => 'inventory.movements.post', 'label_it' => 'Registrazione Movimenti Magazzino', 'label_en' => 'Post Stock Movements'],
            ['code' => 'manufacturing.mrp.execute', 'label_it' => 'Esecuzione Calcolo MRP', 'label_en' => 'Execute MRP Calculation'],
            ['code' => 'manufacturing.orders.release', 'label_it' => 'Rilascio Ordini Produzione', 'label_en' => 'Release Production Orders'],
            ['code' => 'gl.journals.post', 'label_it' => 'Registrazione Scritture Contabili', 'label_en' => 'Post General Ledger Journals'],
            ['code' => 'treasury.payments.execute', 'label_it' => 'Esecuzione Pagamenti Bancari', 'label_en' => 'Execute Banking Dispositions'],
            ['code' => 'service.tickets.dispatch', 'label_it' => 'Assegnazione Ticket Assistenza', 'label_en' => 'Dispatch Service Tickets'],
            ['code' => 'assets.depreciation.run', 'label_it' => 'Esecuzione Ammortamenti Cespiti', 'label_en' => 'Run Asset Depreciation'],
            ['code' => 'customs.view', 'label_it' => 'Visualizzazione Dogane e Origine', 'label_en' => 'View Customs and Origin Data'],
            ['code' => 'customs.manage', 'label_it' => 'Gestione Dogane e Origine', 'label_en' => 'Manage Customs and Origin Data'],
            ['code' => 'delivery_notes.view', 'label_it' => 'Visualizzazione DDT', 'label_en' => 'View Delivery Notes'],
            ['code' => 'delivery_notes.create', 'label_it' => 'Creazione DDT', 'label_en' => 'Create Delivery Notes'],
            ['code' => 'delivery_notes.update', 'label_it' => 'Modifica DDT in bozza', 'label_en' => 'Edit Draft Delivery Notes'],
            ['code' => 'delivery_notes.delete', 'label_it' => 'Eliminazione DDT in bozza', 'label_en' => 'Delete Draft Delivery Notes'],
            ['code' => 'delivery_notes.issue', 'label_it' => 'Emissione, spedizione e consegna DDT', 'label_en' => 'Issue, Dispatch and Deliver Delivery Notes'],
            ['code' => 'delivery_notes.cancel', 'label_it' => 'Annullamento DDT', 'label_en' => 'Cancel Delivery Notes'],
            ['code' => 'delivery_notes.invoice', 'label_it' => 'Fatturazione differita DDT', 'label_en' => 'Deferred Invoicing of Delivery Notes'],
            ['code' => 'delivery_notes.pdf', 'label_it' => 'Download PDF DDT', 'label_en' => 'Download Delivery Note PDF'],
            ['code' => 'logistics.transfers.manage', 'label_it' => 'Gestione Trasferimenti di Magazzino', 'label_en' => 'Manage Stock Transfers'],
            ['code' => 'logistics.transfers.approve', 'label_it' => 'Approvazione Trasferimenti e Discrepanze di Magazzino', 'label_en' => 'Approve Stock Transfers & Discrepancies'],
            ['code' => 'logistics.consignment.reconcile', 'label_it' => 'Riconciliazione Conto Deposito e Conto Lavoro', 'label_en' => 'Reconcile Consignment & Subcontracting'],
            ['code' => 'companies.view', 'label_it' => 'Consultazione Società del Gruppo', 'label_en' => 'View Group Companies'],
            ['code' => 'companies.manage', 'label_it' => 'Gestione Società, Sedi e Conti Intercompany', 'label_en' => 'Manage Companies, Sites and Intercompany Accounts'],
            ['code' => 'companies.members.manage', 'label_it' => 'Gestione Accessi per Società', 'label_en' => 'Manage Per-Company Access'],
            ['code' => 'companies.intercompany.view', 'label_it' => 'Consultazione Operazioni Intercompany', 'label_en' => 'View Intercompany Transactions'],
            ['code' => 'companies.intercompany.manage', 'label_it' => 'Registrazione e Storno Operazioni Intercompany', 'label_en' => 'Record and Cancel Intercompany Transactions'],
            ['code' => 'companies.consolidation.view', 'label_it' => 'Consultazione Bilancio Consolidato', 'label_en' => 'View Consolidated Reports'],
            ['code' => 'companies.consolidation.run', 'label_it' => 'Esecuzione Consolidamento di Gruppo', 'label_en' => 'Run Group Consolidation'],
            ['code' => 'audit.ledger.view', 'label_it' => 'Consultazione Piste di Audit', 'label_en' => 'Inspect Enterprise Audit Trails'],
            ['code' => 'audit.view', 'label_it' => 'Consultazione Audit Trail Immutabile', 'label_en' => 'View the Immutable Audit Trail'],
            ['code' => 'audit.verify', 'label_it' => 'Verifica Integrità Crittografica Audit Trail', 'label_en' => 'Verify Audit Trail Cryptographic Integrity'],
            ['code' => 'audit.export', 'label_it' => 'Esportazione Bundle Forense Audit Trail', 'label_en' => 'Export the Forensic Audit Bundle'],
            ['code' => 'ai_governance.view', 'label_it' => 'Consultazione Governance IA, FinOps e Registro di Trasparenza', 'label_en' => 'View AI Governance, FinOps and the Transparency Register'],
            ['code' => 'ai_governance.manage_policies', 'label_it' => 'Gestione Policy IA, Redazione PII e Router LLM Sovrano', 'label_en' => 'Manage AI Policy, PII Redaction and the Sovereign LLM Router'],
            ['code' => 'ai_governance.manage_budgets', 'label_it' => 'Gestione Budget Token IA', 'label_en' => 'Manage AI Token Budgets'],
            ['code' => 'ai_governance.review_hitl', 'label_it' => 'Revisione Umana dei Risultati IA (HITL)', 'label_en' => 'Review AI Results (Human in the Loop)'],
            ['code' => 'ai_governance.manage_opt_outs', 'label_it' => 'Gestione Opposizioni al Trattamento IA', 'label_en' => 'Manage AI Processing Opt-Outs'],
            ['code' => 'privacy.pii.unmask', 'label_it' => 'Visualizzazione Dati Personali in Chiaro', 'label_en' => 'Reveal Unmasked Personal Data'],
            ['code' => 'audit.worm.manage', 'label_it' => 'Gestione Archivio WORM Audit Trail', 'label_en' => 'Manage the Audit WORM Archive'],
            ['code' => 'responsibility_centers.view', 'label_it' => 'Consultazione Centri di Responsabilità, P&L e ROCE', 'label_en' => 'View Responsibility Centers, P&L and ROCE'],
            ['code' => 'responsibility_centers.manage', 'label_it' => 'Gestione Centri di Responsabilità e Trasferimenti Interni', 'label_en' => 'Manage Responsibility Centers and Internal Transfers'],
            ['code' => 'transfer_pricing.read', 'label_it' => 'Consultazione Transfer Pricing e Corridoio OCSE', 'label_en' => 'View Transfer Pricing and the OECD Corridor'],
            ['code' => 'intercompany_agreements.manage', 'label_it' => 'Gestione Accordi di Servizi Intercompany e Benefit Test', 'label_en' => 'Manage Intercompany Service Agreements and Benefit Tests'],
            ['code' => 'tp_runs.execute', 'label_it' => 'Esecuzione Ribaltamenti Cost Plus e Conguagli', 'label_en' => 'Execute Cost Plus Allocation Runs and Adjustments'],
            ['code' => 'tp_runs.approve', 'label_it' => 'Approvazione Ribaltamenti con Fatture Speculari', 'label_en' => 'Approve Allocation Runs with Mirrored Invoices'],
            ['code' => 'tp_benchmarks.manage', 'label_it' => 'Gestione Studi di Benchmark OCSE', 'label_en' => 'Manage OECD Benchmark Studies'],
            ['code' => 'tp_country_file.export', 'label_it' => 'Esportazione Country File e Dossier Benefit Test', 'label_en' => 'Export the Country File and Benefit Test Dossier'],
            ['code' => 'hr.payroll.view', 'label_it' => 'Consultazione Paghe Svizzere', 'label_en' => 'View Swiss Payroll'],
            ['code' => 'hr.payroll.manage', 'label_it' => 'Gestione Paghe Svizzere', 'label_en' => 'Manage Swiss Payroll'],
            ['code' => 'hcm.dossier.view_sensitive', 'label_it' => 'Consultazione Dati Sensibili Dossier HCM', 'label_en' => 'View Sensitive HCM Dossier Data'],
            ['code' => 'hcm.dossier.view_team', 'label_it' => 'Consultazione Dossier Team HCM', 'label_en' => 'View Team HCM Dossier'],
            ['code' => 'hcm.dossier.manage', 'label_it' => 'Gestione Dossier Dipendenti HCM', 'label_en' => 'Manage HCM Employee Dossiers'],
            ['code' => 'hcm.payslip_splitter.manage', 'label_it' => 'Suddivisione Massiva Cedolini PDF', 'label_en' => 'Manage Bulk PDF Payslip Splitter'],
            ['code' => 'hcm.change_requests.review', 'label_it' => 'Approvazione Richieste Modifica Dossier', 'label_en' => 'Review Employee Profile Change Requests'],
            ['code' => 'van_sales.view', 'label_it' => 'Consultazione Tentata Vendita e Field Sales', 'label_en' => 'View Van Selling & Field Sales'],
            ['code' => 'van_sales.manage', 'label_it' => 'Gestione Furgoni, Carichi e Giri Tentata Vendita', 'label_en' => 'Manage Van Selling Warehouses, Loads & Routes'],
            ['code' => 'van_sales.settle', 'label_it' => 'Chiusura e Quadratura Fine Giro Furgone', 'label_en' => 'Complete End-of-Day Van Settlement'],
            ['code' => 'van_sales.credit_override', 'label_it' => 'Sblocco Fido e Incasso in Tentata Vendita', 'label_en' => 'Override/Unblock Customer Credit in Field Sales'],
            ['code' => 'sales_bc.view', 'label_it' => 'Consultazione CRM & Vendite Omnicanale (SD#139)', 'label_en' => 'View Omnichannel CRM & Sales Pipeline (SD#139)'],
            ['code' => 'sales_bc.manage', 'label_it' => 'Gestione Pipeline CRM, CPQ, Ordini, DDT & Provvigioni (SD#139)', 'label_en' => 'Manage CRM, CPQ, Orders, DDT & Commissions (SD#139)'],
            ['code' => 'sales_bc.approve_margin', 'label_it' => 'Approvazione Deroga Margine Minimo (Mod 038)', 'label_en' => 'Approve Minimum Margin Guardrail Override (Mod 038)'],
            ['code' => 'bulk_operations.view', 'label_it' => 'Consultazione import/export massivi e qualità dati (Mod 104)', 'label_en' => 'View bulk import/export and data quality (Mod 104)'],
            ['code' => 'bulk_operations.manage', 'label_it' => 'Esecuzione import/export massivi e aggiornamenti massivi (Mod 104)', 'label_en' => 'Run bulk imports, exports and bulk updates (Mod 104)'],
            ['code' => 'bulk_operations.rollback', 'label_it' => 'Rollback operazioni massive (Mod 104)', 'label_en' => 'Roll back bulk operations (Mod 104)'],
            ['code' => 'sandbox_admin.view', 'label_it' => 'Consultazione sandbox di collaudo (Mod 105)', 'label_en' => 'View staging sandboxes (Mod 105)'],
            ['code' => 'sandbox_admin.manage', 'label_it' => 'Creazione, reset ed eliminazione sandbox di collaudo (Mod 105)', 'label_en' => 'Create, reset and delete staging sandboxes (Mod 105)'],
            ['code' => 'data_migration.view', 'label_it' => 'Consultazione Migrazione Dati Guidata (Mod 104)', 'label_en' => 'View Guided Data Migration (Mod 104)'],
            ['code' => 'data_migration.manage', 'label_it' => 'Esecuzione Migrazione Dati Guidata (Mod 104)', 'label_en' => 'Manage & Execute Guided Data Migration (Mod 104)'],
            ['code' => 'data_migration.rollback', 'label_it' => 'Rollback Atomico Migrazione Dati (Mod 104)', 'label_en' => 'Rollback Data Migration Batches (Mod 104)'],
            ['code' => 'fiduciary_portal.view', 'label_it' => 'Consultazione Portale Commercialista e Fiduciaria (Mod 032)', 'label_en' => 'View External Accountant & Fiduciary Portal (Mod 032)'],
            ['code' => 'subcontracting.view', 'label_it' => 'Visualizzazione Lavoro Conto Terzi (Mod 065)', 'label_en' => 'View Subcontracting Orders and Third-Party Stock (Mod 065)'],
            ['code' => 'subcontracting.create', 'label_it' => 'Creazione Ordini di Conto Lavoro (Mod 065)', 'label_en' => 'Create Subcontracting Orders (Mod 065)'],
            ['code' => 'subcontracting.dispatch', 'label_it' => 'Invio Materiali al Terzista e DDT Conto Lavoro (Mod 065)', 'label_en' => 'Dispatch Materials to Subcontractors and Issue DDT Conto Lavoro (Mod 065)'],
            ['code' => 'subcontracting.receive', 'label_it' => 'Ricezione Lavorato, Scarico Componenti e Materiali Cliente (Mod 065)', 'label_en' => 'Receive Processed Goods, Backflush Components and Customer Material (Mod 065)'],
            ['code' => 'subcontracting.ledger.export', 'label_it' => 'Esportazione Registro Conto Lavoro Art. 53 DPR 633/72 (Mod 065)', 'label_en' => 'Export Conto Lavoro Register Art. 53 DPR 633/72 (Mod 065)'],
            ['code' => 'down_payments.view', 'label_it' => 'Visualizzazione Catena Acconti, Caparre e Depositi (Mod 203)', 'label_en' => 'View Down Payment Chains, Earnest Money and Deposits (Mod 203)'],
            ['code' => 'down_payments.create', 'label_it' => 'Creazione Catena Acconti e Piano Rate (Mod 203)', 'label_en' => 'Create Down Payment Chains and Installment Plans (Mod 203)'],
            ['code' => 'down_payments.emit', 'label_it' => 'Emissione Acconti TD02, Pro-forma, Caparre e Depositi (Mod 203)', 'label_en' => 'Emit TD02 Advances, Pro-formas, Earnest Money and Deposits (Mod 203)'],
            ['code' => 'down_payments.deposit.resolve', 'label_it' => 'Risoluzione Caparre e Depositi: Imputazione, Trattenuta, Restituzione (Mod 203)', 'label_en' => 'Resolve Deposits: Impute, Forfeit, Refund (Mod 203)'],
            ['code' => 'down_payments.settle', 'label_it' => 'Fattura di Saldo con Storno Acconti Multi-Aliquota (Mod 203)', 'label_en' => 'Final Settlement Invoice with Multi-Rate Advance Deduction (Mod 203)'],
            ['code' => 'down_payments.credit_note', 'label_it' => 'Nota di Credito TD04 su Acconto (Mod 203)', 'label_en' => 'Advance Credit Note TD04 (Mod 203)'],
            ['code' => 'fiduciary_portal.verify', 'label_it' => 'Verifica Scritture dal Fiduciario (Mod 032)', 'label_en' => 'Mark Journal Entries as Fiduciary Verified (Mod 032)'],
            ['code' => 'fiduciary_portal.transcode', 'label_it' => 'Mappatura Personalizzata Piano dei Conti Studio (Mod 032)', 'label_en' => 'Manage Studio Chart of Accounts Transcoding (Mod 032)'],
            ['code' => 'fiduciary_portal.export', 'label_it' => 'Esportazioni Contabili Studio (Abacus/DATEV/TeamSystem/Zucchetti)', 'label_en' => 'Generate Studio Accounting Exports (Abacus/DATEV/TeamSystem/Zucchetti)'],
            ['code' => 'fiduciary_portal.lock_period', 'label_it' => 'Chiusura Periodo e Blocco Fiduciario (Mod 032)', 'label_en' => 'Manage Fiduciary Period Locks (Mod 032)'],
            ['code' => 'fiduciary_portal.notes', 'label_it' => 'Gestione Registro delle Note su Scritture (Mod 032)', 'label_en' => 'Manage Anchored Entry Notes & Clarifications (Mod 032)'],
            ['code' => 'fiduciary_portal.dossier', 'label_it' => 'Download Fascicolo Digitale di Bilancio (Mod 032)', 'label_en' => 'Download Digital Balance Sheet Dossier (Mod 032)'],
            ['code' => 'clm.contracts.view', 'label_it' => 'Consultazione Contratti e Radar Scadenze (Mod 098)', 'label_en' => 'View CLM Contracts and Cancellation Radar (Mod 098)'],
            ['code' => 'clm.contracts.manage', 'label_it' => 'Gestione Contratti, Clausole e Obbligazioni (Mod 098)', 'label_en' => 'Manage CLM Contracts, Clauses and Obligations (Mod 098)'],
            ['code' => 'clm.contracts.sign', 'label_it' => 'Firma Elettronica e Doppia Firma Art. 1341 (Mod 098)', 'label_en' => 'Execute CLM E-Signature and Art. 1341 Double Signature (Mod 098)'],
        ];

        foreach ($permissions as $idx => $perm) {
            $item = LookupItem::updateOrCreate(
                [
                    'tenant_id' => null,
                    'category_id' => $category->id,
                    'code' => $perm['code'],
                ],
                [
                    'sort_order' => $idx + 1,
                    'is_active' => true,
                    'is_system' => true,
                ]
            );

            LookupItemTranslation::updateOrCreate(
                [
                    'tenant_id' => null,
                    'lookup_item_id' => $item->id,
                    'locale' => 'it',
                ],
                [
                    'label' => $perm['label_it'],
                    'short_label' => $perm['code'],
                    'description' => "Permesso per {$perm['label_it']}",
                ]
            );

            LookupItemTranslation::updateOrCreate(
                [
                    'tenant_id' => null,
                    'lookup_item_id' => $item->id,
                    'locale' => 'en',
                ],
                [
                    'label' => $perm['label_en'],
                    'short_label' => $perm['code'],
                    'description' => "Permission granting {$perm['label_en']}",
                ]
            );
        }
    }
}
