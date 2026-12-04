<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Holding;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Database\Seeders\ChartOfAccountTemplateSeeder;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Support\Facades\DB;
use Modules\GeneralLedger\Models\ConsolidationGroup;
use Modules\GeneralLedger\Models\FiscalPeriod;
use Modules\GeneralLedger\Services\Consolidation\ConsolidationService;
use Modules\Intercompany\Models\TransactionLink;
use Modules\Intercompany\Services\MirrorPostingService;
use Modules\Intercompany\Services\PaymentSyncService;
use Modules\Intercompany\Services\ReciprocalReconciliationEngine;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoHoldingLinker;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\FoundationDemoSeeder;
use Modules\SandboxProvisioning\Seeding\Domains\Support\AccountMap;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;
use RuntimeException;

/**
 * Links the Swiss parent and the Italian subsidiary of the holding demo into the real group, intercompany and consolidation structures of the ERP.
 *
 * The parent owns 100 % of the subsidiary: consolidation group with its two members (full method, CHF as group currency), the intercompany relation,
 * the mapping of the Italian chart to the Swiss one, and the participation booked in the parent ledger. Every month the parent invoices the subsidiary
 * (engineering services and precision components, in EUR): the invoice and its journal entry are written in the parent books, then the real intercompany
 * mirror engine creates and posts the matching supplier invoice in the subsidiary books, the payments are synchronised, the reciprocal reconciliation is
 * run and the real consolidation service computes a run for every closed month of the history. The two sides are found by their natural keys (chart codes,
 * invoice numbers, contacts), never by the ids of the templates. Nothing is sent anywhere: the mirror is a ledger write.
 */
final class HoldingGroupLinker implements DemoHoldingLinker
{
    public function link(Tenant $parent, Tenant $subsidiary, DemoSeedBlueprint $holding, CarbonImmutable $anchorDate): array
    {
        return app(TenantContext::class)->runWithTenant($parent, fn (): array => $this->linkInContext($parent, $subsidiary, $holding, $anchorDate));
    }

    /**
     * @return array<string, mixed>
     */
    private function linkInContext(Tenant $parent, Tenant $subsidiary, DemoSeedBlueprint $holding, CarbonImmutable $anchorDate): array
    {
        $pc = new DemoSeedContext($parent, $holding, $anchorDate);
        $sc = new DemoSeedContext($subsidiary, $holding, $anchorDate);
        $parentId = (string) $parent->getKey();
        $subId = (string) $subsidiary->getKey();
        $user = $this->actor($parentId, $subId);

        // 1. Group structure
        $groupId = $pc->id('group');
        DemoDb::insert($pc, 'gl_consolidation_groups', [[
            'id' => $groupId,
            'tenant_id' => $parentId,
            'name' => 'Gruppo '.$parent->name,
            'group_currency' => 'CHF',
            'is_active' => true,
            'notes' => 'Holding bipaesano: la società svizzera controlla al 100% la società italiana.',
            'elimination_difference_policy' => 'keep_difference',
            'goodwill_method' => 'none',
            'synthetic_accounts' => [],
        ]]);
        DemoDb::insert($pc, 'gl_consolidation_members', [
            ['id' => $pc->id('member-parent'), 'tenant_id' => $parentId, 'group_id' => $groupId, 'member_tenant_id' => $parentId, 'ownership_percentage' => 100, 'consolidation_method' => 'full', 'is_parent' => true],
            ['id' => $pc->id('member-subsidiary'), 'tenant_id' => $parentId, 'group_id' => $groupId, 'member_tenant_id' => $subId, 'ownership_percentage' => 100, 'consolidation_method' => 'full', 'is_parent' => false, 'holder_tenant_id' => $parentId, 'consolidation_basis' => 'own_year'],
        ]);
        DemoDb::insert($pc, 'gl_intercompany_relations', [[
            'id' => $pc->id('relation'), 'tenant_id' => $parentId, 'group_id' => $groupId, 'entity_a_tenant_id' => $parentId, 'entity_b_tenant_id' => $subId,
            'tolerance_amount' => 1.00, 'description' => 'Fornitura di servizi di engineering e componenti dalla capogruppo alla controllata', 'currency' => 'EUR',
        ]]);
        DemoDb::insert($pc, 'ic_group_settings', [[
            'id' => $pc->id('ic-settings'), 'tenant_id' => $parentId, 'group_id' => $groupId, 'mirror_mode' => 'confirmed', 'auto_mirror' => true, 'sync_payments' => true,
            'netting_enabled' => true, 'amount_tolerance' => 1, 'date_tolerance_days' => 5, 'default_standard' => 'fer30',
        ]]);
        $mappings = $this->accountMappings($pc, $sc, $groupId, $parentId, $subId);

        // 2. The counterpart contacts and the party links
        $customerContactId = $this->contact($pc, 'subsidiary-as-customer', $subsidiary, 'customer');
        $supplierContactId = $this->contact($sc, 'parent-as-supplier', $parent, 'supplier');
        DemoDb::insert($pc, 'ic_party_links', [
            ['id' => $pc->id('party-customer'), 'tenant_id' => $parentId, 'group_id' => $groupId, 'entity_tenant_id' => $parentId, 'counterparty_tenant_id' => $subId, 'contact_id' => $customerContactId, 'role' => 'customer'],
            ['id' => $pc->id('party-supplier'), 'tenant_id' => $parentId, 'group_id' => $groupId, 'entity_tenant_id' => $subId, 'counterparty_tenant_id' => $parentId, 'contact_id' => $supplierContactId, 'role' => 'supplier'],
        ]);

        // 3. Participation in the parent ledger
        $ledger = DemoLedger::of($pc);
        $ledger->loadAccounts();
        $ledger->registerPeriods();
        $start = $pc->historyStart();
        $ledger->post($start, 'Partecipazione al 100% in '.$subsidiary->name, [
            ['account' => AccountMap::codeFor('CH', 'participations'), 'debit' => 190_000.0, 'description' => 'Partecipazione in società controllata'],
            ['account' => AccountMap::codeFor('CH', 'reserves'), 'credit' => 190_000.0, 'description' => 'Apporto della partecipazione'],
        ], 'participation', $pc->id('participation'), 'PART-'.$start->format('Y'));

        // 4. Intercompany invoices in the parent books
        $invoices = $this->parentInvoices($pc, $parent, $customerContactId, $ledger, $anchorDate);

        // 5. The real mirror engine, payment sync, reconciliation, consolidation
        $group = ConsolidationGroup::withoutGlobalScopes()->findOrFail($groupId);
        $mirror = app(MirrorPostingService::class)->scan($user, $group, $start, $anchorDate);
        $synced = 0;
        $payments = app(PaymentSyncService::class);
        foreach (TransactionLink::withoutGlobalScopes()->where('tenant_id', $parentId)->where('group_id', $groupId)->get() as $link) {
            if ($link->status === 'failed') {
                continue;
            }
            $payments->sync($group, $link, $user);
            $synced++;
        }
        $batch = app(ReciprocalReconciliationEngine::class)->run($user, $group, $anchorDate, true);

        $runs = 0;
        $consolidation = app(ConsolidationService::class);
        $periods = FiscalPeriod::withoutGlobalScopes()->where('tenant_id', $parentId)
            ->whereDate('start_date', '>=', $start->toDateString())->whereDate('end_date', '<=', $anchorDate->toDateString())
            ->orderBy('start_date')->get();
        foreach ($periods as $period) {
            $consolidation->run($user, $group, $period);
            $runs++;
        }

        return [
            'group_id' => $groupId,
            'ownership_percent' => 100,
            'consolidation_method' => 'full',
            'account_mappings' => $mappings,
            'intercompany_invoices' => count($invoices),
            'intercompany_invoices_paid' => count(array_filter($invoices, static fn (array $i): bool => $i['paid'])),
            'mirrored_invoices' => (int) $mirror['created'],
            'mirror_failed' => (int) $mirror['failed'],
            'payments_synced' => $synced,
            'reconciliation_batch_id' => (string) $batch->getKey(),
            'consolidation_periods' => $runs,
        ];
    }

    private function actor(string $parentId, string $subId): User
    {
        $gate = app(ModuleAccessGate::class);
        $ids = DB::table('tenant_user')->where('tenant_id', $parentId)->orderByRaw("case role when 'owner' then 0 when 'admin' then 1 else 2 end")->pluck('user_id');
        foreach ($ids as $id) {
            $user = User::query()->find($id);
            if ($user instanceof User && $gate->allows($user, $parentId, 'ledger', 'read') && $gate->allows($user, $subId, 'ledger', 'read')) {
                return $user;
            }
        }

        throw new RuntimeException('No user of the parent tenant can read the ledger of both group entities: the persona users must be members of both tenants.');
    }

    /**
     * Creates the contact that stands for the other group company in the books of $context: the subsidiary as a customer of the parent, the parent as a
     * supplier of the subsidiary. Returns its id.
     */
    private function contact(DemoSeedContext $context, string $key, Tenant $company, string $type): string
    {
        $id = $context->id('ic-contact-'.$key);
        $slug = $context->slug((string) $company->name);
        DemoDb::insert($context, 'contacts', [[
            'id' => $id,
            'tenant_id' => $context->tenantId(),
            'type' => $type,
            'country' => $company->country,
            'company_name' => $company->legal_name ?: $company->name,
            'email' => 'amministrazione@'.$slug.'.sandbox.invalid',
            'vat_number' => $company->vat_number ?: ($company->uid_number ? $company->uid_number.' MWST' : null),
            'fiscal_code' => $company->fiscal_code,
            'uid_number' => $company->uid_number,
            'sdi_code' => $company->country === 'IT' ? $company->sdi_code : null,
            'pec' => $company->country === 'IT' ? $company->pec_email : null,
            'iban' => $company->iban,
            'payment_terms_days' => 30,
            'document_language' => 'it',
            'legal_type' => 'corporation',
            'is_public_administration' => false,
        ]]);
        DemoDb::insert($context, 'contact_addresses', [[
            'id' => $context->id('ic-contact-address-'.$key),
            'tenant_id' => $context->tenantId(),
            'contact_id' => $id,
            'type' => 'billing',
            'street' => $company->country === 'CH' ? 'Via Industria' : 'Via Gaetano De Castillia',
            'house_number' => $company->country === 'CH' ? '14' : '8',
            'postal_code' => $company->country === 'CH' ? '6900' : '20124',
            'city' => $company->country === 'CH' ? 'Lugano' : 'Milano',
            'state_canton' => $company->country === 'CH' ? 'TI' : 'MI',
            'country' => $company->country,
            'recipient_name' => $company->legal_name ?: $company->name,
            'is_default' => true,
        ]]);

        return $id;
    }

    /**
     * Maps the accounts of the Italian chart to the Swiss group chart (the default mappings of the chart templates), found by account code.
     */
    private function accountMappings(DemoSeedContext $pc, DemoSeedContext $sc, string $groupId, string $parentId, string $subId): int
    {
        $templates = ChartOfAccountTemplateSeeder::definitions();
        $itToCh = [];
        foreach ((array) ($templates['it_general_ledger']['default_mappings'] ?? []) as $m) {
            $itToCh[(string) $m['source_code']] = (string) $m['target_code'];
        }
        $subAccounts = DB::table('chart_of_accounts')->where('tenant_id', $subId)->pluck('id', 'account_code')->all();
        $parentNames = DB::table('chart_of_accounts')->where('tenant_id', $parentId)->pluck('name', 'account_code')->all();

        $rows = [];
        foreach ($itToCh as $itCode => $chCode) {
            if (! isset($subAccounts[$itCode], $parentNames[$chCode])) {
                continue;
            }
            $rows[] = [
                'id' => $pc->id('consolidation-mapping-'.$itCode),
                'tenant_id' => $parentId,
                'group_id' => $groupId,
                'member_tenant_id' => $subId,
                'account_id' => $subAccounts[$itCode],
                'group_account_code' => $chCode,
                'group_account_name' => $parentNames[$chCode],
            ];
        }

        return DemoDb::insert($pc, 'gl_consolidation_account_mappings', $rows);
    }

    /**
     * Twelve monthly invoices of the parent to the subsidiary (EUR) with their journal entries and, for the older ones, the collection.
     *
     * @return list<array{id: string, number: string, paid: bool}>
     */
    private function parentInvoices(DemoSeedContext $pc, Tenant $parent, string $contactId, DemoLedger $ledger, CarbonImmutable $anchor): array
    {
        $tenantId = $pc->tenantId();
        $vat = DB::table('vat_codes')->whereNull('tenant_id')->where('code', 'CH_EXEMPT_EXPORT_0')->value('id');
        $lastSeq = [];
        foreach (DB::table('invoices')->where('tenant_id', $tenantId)->selectRaw('fiscal_year, max(sequential_number) as m')->groupBy('fiscal_year')->get() as $row) {
            $lastSeq[(int) $row->fiscal_year] = (int) $row->m;
        }
        $start = $pc->historyStart();
        $eurBank = DB::table('bank_accounts')->where('tenant_id', $tenantId)->where('currency', 'EUR')->value('id');
        $random = $pc->random();

        $invoices = [];
        $month = $start;
        $index = 0;
        while ($month->endOfMonth() <= $anchor || $month->addDays(24) <= $anchor) {
            $index++;
            $date = $month->addDays(24);
            while ($date->isWeekend()) {
                $date = $date->subDay();
            }
            if ($date > $anchor) {
                break;
            }
            $year = (int) $date->format('Y');
            $lastSeq[$year] = ($lastSeq[$year] ?? 0) + 1;
            $seq = $lastSeq[$year];
            $number = sprintf('FA-%d-%04d', $year, $seq);
            $id = $pc->id('ic-invoice-'.$index);
            $services = round($random->money(9_000, 16_000), 2);
            $components = $index % 2 === 0 ? round($random->money(6_000, 14_000), 2) : 0.0;
            $net = round($services + $components, 2);
            $rate = FoundationDemoSeeder::eurChf((int) $start->diffInDays($date));
            $due = $date->addDays(45);

            $payDate = $due->addDays($random->int(-5, 8));
            while ($payDate->isWeekend()) {
                $payDate = $payDate->addDay();
            }
            $paid = $payDate <= $anchor;

            $items = [];
            $revenueLines = [];
            $servicesBase = round($services * $rate, 2);
            $componentsBase = round($components * $rate, 2);
            $items[] = ['Servizi di engineering e programmazione CAM per la controllata', 'H', round($services / 120, 2), 120.0, $services, '3400', $servicesBase];
            if ($components > 0) {
                $items[] = ['Componenti di precisione forniti alla controllata', 'PZ', 100, round($components / 100, 4), $components, '3000', $componentsBase];
            }
            $totalBase = round($net * $rate, 2);
            foreach ($items as $item) {
                $revenueLines[] = ['account' => $item[5], 'credit' => $item[6], 'description' => 'Ricavi intercompany '.$number];
            }
            $diff = round($totalBase - $servicesBase - $componentsBase, 2);
            if (abs($diff) > 0.001) {
                $revenueLines[0]['credit'] = round($revenueLines[0]['credit'] + $diff, 2);
            }
            $entryId = $ledger->post($date, 'Fattura intercompany '.$number, array_merge(
                [['account' => AccountMap::codeFor('CH', 'intercompany_ar'), 'debit' => $totalBase, 'description' => 'Fattura intercompany '.$number, 'partner_type' => 'customer', 'partner_id' => $contactId]],
                $revenueLines,
            ), 'sales_invoice', $id, $number);

            DemoDb::insert($pc, 'invoices', [[
                'id' => $id,
                'tenant_id' => $tenantId,
                'contact_id' => $contactId,
                'invoice_type' => 'standard',
                'invoice_number' => $number,
                'date' => $date->toDateString(),
                'due_date' => $due->toDateString(),
                'currency' => 'EUR',
                'exchange_rate' => $rate,
                'total_net' => $net,
                'total_tax' => 0,
                'total_gross' => $net,
                'payment_status' => $paid ? 'paid' : ($due < $anchor ? 'overdue' : 'unpaid'),
                'jurisdiction' => 'CH',
                'fiscal_year' => $year,
                'sequential_number' => $seq,
                'total_paid' => $paid ? $net : 0,
                'payment_method' => 'bank_transfer',
                'payment_terms' => '45 giorni',
                'status' => 'posted',
                'subtotal' => $net,
                'gl_journal_entry_id' => $entryId,
                'posted_at' => $date->setTime(10, 0)->toDateTimeString(),
                'receivable_amount' => $net,
                'total_due' => $net,
                'notes' => 'Fattura intercompany verso la controllata (prestazione di servizi tra società del gruppo)',
                'locale' => 'it-CH',
            ]]);
            DemoDb::insert($pc, 'invoice_items', array_map(static fn (array $item, int $n): array => [
                'id' => $pc->id('ic-invoice-item-'.$index.'-'.($n + 1)),
                'invoice_id' => $id,
                'tenant_id' => $tenantId,
                'description' => $item[0],
                'quantity' => $item[2],
                'unit_price' => $item[3],
                'tax_rate' => 0,
                'line_total' => $item[4],
                'uom' => $item[1],
                'tax_code_id' => $vat,
            ], $items, array_keys($items)));
            DemoDb::insert($pc, 'receivable_items', [[
                'id' => $pc->id('ic-receivable-'.$index),
                'tenant_id' => $tenantId,
                'customer_id' => $contactId,
                'invoice_id' => $id,
                'sequence' => 1,
                'document_type' => 'invoice',
                'document_number' => $number,
                'currency' => 'EUR',
                'original_amount' => $net,
                'open_amount' => $paid ? 0 : $net,
                'issue_date' => $date->toDateString(),
                'due_date' => $due->toDateString(),
                'value_date' => $paid ? $payDate->toDateString() : null,
                'status' => $paid ? 'paid' : ($due < $anchor ? 'overdue' : 'open'),
            ]]);

            if ($paid) {
                $paymentId = $pc->id('ic-payment-'.$index);
                $payRate = FoundationDemoSeeder::eurChf((int) $start->diffInDays($payDate));
                $bankBase = round($net * $payRate, 2);
                $diffFx = round($totalBase - $bankBase, 2);
                $lines = [
                    ['account' => AccountMap::codeFor('CH', 'bank_fx'), 'debit' => $bankBase, 'description' => 'Incasso '.$number],
                ];
                if (abs($diffFx) > 0.001) {
                    $lines[] = $diffFx > 0
                        ? ['account' => AccountMap::codeFor('CH', 'fx_loss'), 'debit' => $diffFx, 'description' => 'Differenza cambio '.$number]
                        : ['account' => AccountMap::codeFor('CH', 'fx_gain'), 'credit' => -$diffFx, 'description' => 'Differenza cambio '.$number];
                }
                $lines[] = ['account' => AccountMap::codeFor('CH', 'intercompany_ar'), 'credit' => $totalBase, 'description' => 'Incasso '.$number, 'partner_type' => 'customer', 'partner_id' => $contactId];
                $ledger->post($payDate, 'Incasso fattura intercompany '.$number, $lines, 'customer_payment', $paymentId, $number);
                DemoDb::insert($pc, 'payments', [[
                    'id' => $paymentId, 'tenant_id' => $tenantId, 'invoice_id' => $id, 'amount' => $net, 'paid_at' => $payDate->toDateString(),
                    'payment_method' => 'bank_transfer', 'reference' => 'Incasso '.$number, 'type' => 'payment', 'bank_account_id' => $eurBank,
                ]]);
            }

            $invoices[] = ['id' => $id, 'number' => $number, 'paid' => $paid];
            $month = $month->addMonthNoOverflow()->startOfMonth();
            if ($month > $anchor) {
                break;
            }
        }

        return $invoices;
    }
}
