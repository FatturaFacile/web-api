<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Seeding\Holding\HoldingGroupLinker;
use Tests\Support\SandboxProvisioning\DemoSeedScenario;

afterEach(fn () => app(TenantContext::class)->clear());

it('links the Swiss parent and the Italian subsidiary into a consolidation group with mirrored intercompany invoices', function (): void {
    $parent = DemoSeedScenario::seed('CH');
    $subsidiary = DemoSeedScenario::seed('IT', null, $parent['context']->personaUserIds);

    $holding = new DemoSeedBlueprint(collect(DemoBlueprintCatalog::definitions())->firstWhere('code', DemoBlueprintCatalog::CODE_HOLDING));
    $result = (new HoldingGroupLinker)->link($parent['tenant'], $subsidiary['tenant'], $holding, $parent['context']->anchorDate);

    $parentId = (string) $parent['tenant']->getKey();
    $subId = (string) $subsidiary['tenant']->getKey();

    expect($result['ownership_percent'])->toBe(100)
        ->and($result['intercompany_invoices'])->toBe(12)
        ->and($result['mirrored_invoices'])->toBe(12)
        ->and($result['mirror_failed'])->toBe(0)
        ->and($result['consolidation_periods'])->toBe(12);

    // Group structure: the parent owns 100 % of the subsidiary.
    $member = DB::table('gl_consolidation_members')->where('tenant_id', $parentId)->where('member_tenant_id', $subId)->first();
    expect((float) $member->ownership_percentage)->toBe(100.0)->and($member->consolidation_method)->toBe('full')->and($member->holder_tenant_id)->toBe($parentId);

    // Every intercompany invoice of the parent has its supplier invoice in the subsidiary books, posted, with the same amount.
    $links = DB::table('ic_transaction_links')->where('tenant_id', $parentId)->get();
    expect($links)->toHaveCount(12);
    foreach ($links as $link) {
        $sales = DB::table('invoices')->where('tenant_id', $parentId)->where('id', $link->source_document_id)->first();
        $purchase = DB::table('passive_invoices')->where('tenant_id', $subId)->where('id', $link->mirror_document_id)->first();
        expect($purchase)->not->toBeNull()
            ->and($purchase->gl_journal_entry_id)->not->toBeNull()
            ->and(round((float) $purchase->total_net, 2))->toBe(round((float) $sales->total_net, 2))
            ->and($link->status)->toBe('confirmed');
    }

    // Both ledgers stay balanced and the consolidated trial balance of every run balances.
    foreach ([$parentId, $subId] as $tenantId) {
        $unbalanced = DB::table('journal_lines')->where('tenant_id', $tenantId)->groupBy('journal_entry_id')
            ->havingRaw('abs(sum(debit_amount) - sum(credit_amount)) > 0.005')->pluck('journal_entry_id');
        expect($unbalanced)->toBeEmpty();
    }
    foreach (DB::table('gl_consolidation_runs')->where('tenant_id', $parentId)->pluck('totals') as $totals) {
        expect(json_decode((string) $totals, true)['trial_balance_is_balanced'])->toBeTrue();
    }
});
