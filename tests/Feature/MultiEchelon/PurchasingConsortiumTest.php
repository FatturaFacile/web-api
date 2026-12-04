<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

require_once __DIR__.'/MultiEchelonSupport.php';

uses(RefreshDatabase::class);

/**
 * Demand: the first company (coordinator) needs to buy 100 FAST-1 at cost 10.00, the second one 60 at cost 12.00. The agreement gives 9.00 from 100 units.
 * Consolidated: 160 x 9.00 = 1440.00 against 1720.00 bought separately, 280.00 saved.
 */
beforeEach(function (): void {
    meioSetUp($this);

    [$otherWarehouse] = meioWarehouse($this->otherTenant, 'OTH', true);
    $otherItem = meioItem($this->otherTenant, 'FAST-1', 12.0);

    $this->calculation = pcCalculation($this->tenant, $this->fast->id, $this->branch->id, 100.0, 10.0);
    $this->otherCalculation = pcCalculation($this->otherTenant, $otherItem->id, $otherWarehouse->id, 60.0, 12.0);

    $this->consortiumId = $this->postJson(MEIO_API.'/consortia', ['code' => 'BUY-1', 'name' => 'Buying group', 'allocation_method' => 'quantity'])
        ->assertCreated()->json('data.id');
    $this->putJson(MEIO_API.'/consortia/'.$this->consortiumId.'/price-breaks', ['breaks' => [['min_quantity' => 100, 'unit_price' => 9.0]]])->assertOk();
});

function pcCalculation(object $tenant, string $itemId, string $warehouseId, float $quantity, float $cost): SafetyStockCalculation
{
    return billingInTenant($tenant, static fn (): SafetyStockCalculation => SafetyStockCalculation::create([
        'tenant_id' => $tenant->id,
        'stock_item_id' => $itemId,
        'warehouse_id' => $warehouseId,
        'calculation_date' => '2026-06-15',
        'unit_cost' => $cost,
        'needed_qty' => $quantity,
        'suggested_po_qty' => $quantity,
        'suggested_action' => 'EXTERNAL_PO',
    ]));
}

function pcInviteAndAccept(object $test): string
{
    $memberId = $test->postJson(MEIO_API.'/consortia/'.$test->consortiumId.'/members', ['member_tenant_id' => $test->otherTenant->id])
        ->assertCreated()->assertJsonPath('data.status', 'INVITED')->json('data.id');

    billingActor($test, 'admin', $test->otherTenant);
    $test->postJson(MEIO_API.'/consortium-invitations/'.$memberId.'/respond', ['decision' => 'accept'])->assertOk()->assertJsonPath('data.status', 'ACCEPTED');
    billingActAs($test, $test->admin);

    return $memberId;
}

it('creates the coordinator as first accepted member and refuses a duplicate code', function (): void {
    $consortium = $this->getJson(MEIO_API.'/consortia/'.$this->consortiumId)->assertOk()->json('data');

    expect($consortium['members'])->toHaveCount(1)
        ->and($consortium['members'][0]['is_coordinator'])->toBeTrue()
        ->and($consortium['members'][0]['status'])->toBe('ACCEPTED')
        ->and($consortium['price_breaks'])->toHaveCount(1);

    $this->postJson(MEIO_API.'/consortia', ['code' => 'BUY-1', 'name' => 'Again'])->assertUnprocessable()->assertJsonPath('code', 'consortium_code_taken');
});

it('takes only the demand of the members who consented', function (): void {
    $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/members', ['member_tenant_id' => $this->otherTenant->id])->assertCreated();

    $run = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data');

    expect($run['total_quantity'])->toEqual(100)
        ->and($run['members_count'])->toBe(1)
        ->and($run['total_amount'])->toEqual(900);
});

it('consolidates the demand, applies the price break and allocates the cost to the cent', function (): void {
    pcInviteAndAccept($this);

    $run = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data');

    expect($run['status'])->toBe('DRAFT')
        ->and($run['total_quantity'])->toEqual(160)
        ->and($run['base_amount'])->toEqual(1720)
        ->and($run['total_amount'])->toEqual(1440)
        ->and($run['savings_amount'])->toEqual(280)
        ->and($run['lines'])->toHaveCount(1)
        ->and($run['lines'][0]['unit_price'])->toEqual(9)
        ->and($run['lines'][0]['price_break_min_quantity'])->toEqual(100);

    $statements = collect($this->getJson(MEIO_API.'/consortium-runs/'.$run['id'].'/statements')->assertOk()->json('data'))->keyBy('member_tenant_id');

    expect($statements[$this->tenant->id]['amount'])->toEqual(900)
        ->and($statements[$this->otherTenant->id]['amount'])->toEqual(540)
        ->and($statements[$this->otherTenant->id]['base_amount'])->toEqual(720)
        ->and(round($statements->sum('amount'), 2))->toEqual(1440.0);
});

it('allocates by value and by fixed share, always adding up to the total', function (): void {
    pcInviteAndAccept($this);

    $this->putJson(MEIO_API.'/consortia/'.$this->consortiumId, ['allocation_method' => 'value'])->assertOk();
    $byValue = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data');
    $statements = collect($this->getJson(MEIO_API.'/consortium-runs/'.$byValue['id'].'/statements')->json('data'))->keyBy('member_tenant_id');
    // 1000 : 720 of value on 1440.00 -> 837.21 and 602.79
    expect($statements[$this->tenant->id]['amount'])->toEqual(837.21)
        ->and($statements[$this->otherTenant->id]['amount'])->toEqual(602.79);

    $this->putJson(MEIO_API.'/consortia/'.$this->consortiumId, ['allocation_method' => 'fixed_share'])->assertOk();
    $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertUnprocessable()->assertJsonPath('code', 'consortium_shares_invalid');

    $members = collect($this->getJson(MEIO_API.'/consortia/'.$this->consortiumId)->json('data.members'))->keyBy('member_tenant_id');
    $this->putJson(MEIO_API.'/consortia/'.$this->consortiumId.'/members/'.$members[$this->tenant->id]['id'], ['share_pct' => 33.3333])->assertOk();
    $this->putJson(MEIO_API.'/consortia/'.$this->consortiumId.'/members/'.$members[$this->otherTenant->id]['id'], ['share_pct' => 66.6667])->assertOk();

    $fixed = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data');
    $statements = collect($this->getJson(MEIO_API.'/consortium-runs/'.$fixed['id'].'/statements')->json('data'));

    expect(round($statements->sum('amount'), 2))->toEqual(1440.0)
        ->and(DB::table('purchasing_consortium_allocations')->where('run_id', $fixed['id'])->count())->toBe(2);
});

it('approves a run and creates the purchase requisition draft once', function (): void {
    pcInviteAndAccept($this);
    $runId = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data.id');

    $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/order')->assertStatus(409)->assertJsonPath('code', 'consortium_run_state_invalid');
    $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/approve')->assertOk()->assertJsonPath('data.status', 'APPROVED');

    $ordered = $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/order')->assertOk()->json('data');

    expect($ordered['status'])->toBe('ORDERED')
        ->and($ordered['purchase_requisition_number'])->not->toBeNull()
        ->and(DB::table('purchase_requisitions')->where('id', $ordered['purchase_requisition_id'])->where('tenant_id', $this->tenant->id)->value('status'))->toBe('draft');

    $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/order')->assertStatus(409);
    $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/cancel')->assertStatus(409);
});

it('lets a member see only its own statement and lets it withdraw', function (): void {
    $memberId = pcInviteAndAccept($this);
    $runId = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data.id');
    $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/approve')->assertOk();

    billingActor($this, 'admin', $this->otherTenant);

    $own = $this->getJson(MEIO_API.'/consortium-statements')->assertOk()->json('data');
    expect($own)->toHaveCount(1)
        ->and($own[0]['amount'])->toEqual(540)
        ->and($own[0]['consortium_code'])->toBe('BUY-1');

    $this->getJson(MEIO_API.'/consortium-invitations')->assertOk()->assertJsonCount(1, 'data');
    $this->postJson(MEIO_API.'/consortium-invitations/'.$memberId.'/respond', ['decision' => 'withdraw'])->assertOk()->assertJsonPath('data.status', 'WITHDRAWN');
    $this->postJson(MEIO_API.'/consortium-invitations/'.$memberId.'/respond', ['decision' => 'accept'])->assertStatus(409);
});

it('never shows or lets one company change the consortium of another', function (): void {
    pcInviteAndAccept($this);
    $runId = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data.id');

    billingActor($this, 'admin', $this->otherTenant);

    $this->getJson(MEIO_API.'/consortia')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(MEIO_API.'/consortia/'.$this->consortiumId)->assertNotFound();
    $this->putJson(MEIO_API.'/consortia/'.$this->consortiumId, ['name' => 'Hijacked'])->assertNotFound();
    $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertNotFound();
    $this->getJson(MEIO_API.'/consortium-runs/'.$runId)->assertNotFound();
    $this->getJson(MEIO_API.'/consortium-runs/'.$runId.'/statements')->assertNotFound();
    $this->postJson(MEIO_API.'/consortium-runs/'.$runId.'/approve')->assertNotFound();
    $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/members', ['member_tenant_id' => $this->tenant->id])->assertNotFound();

    expect(DB::table('purchasing_consortia')->where('id', $this->consortiumId)->value('name'))->toBe('Buying group');
});

it('does not let a company answer the invitation of another company', function (): void {
    $memberId = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/members', ['member_tenant_id' => $this->otherTenant->id])->assertCreated()->json('data.id');

    $this->postJson(MEIO_API.'/consortium-invitations/'.$memberId.'/respond', ['decision' => 'accept'])->assertNotFound();

    expect(DB::table('purchasing_consortium_members')->where('id', $memberId)->value('status'))->toBe('INVITED');
});

it('does not take the demand a member already turned into a requisition draft', function (): void {
    pcInviteAndAccept($this);
    billingActAs($this, billingActor($this, 'admin', $this->otherTenant), $this->otherTenant);
    $this->postJson(MEIO_API.'/purchase-drafts', ['calculation_ids' => [$this->otherCalculation->id]])->assertCreated();
    billingActAs($this, $this->admin);

    $run = $this->postJson(MEIO_API.'/consortia/'.$this->consortiumId.'/runs')->assertCreated()->json('data');

    expect($run['total_quantity'])->toEqual(100);
});

it('turns suggested purchase quantities into one requisition draft and does it once', function (): void {
    $response = $this->postJson(MEIO_API.'/purchase-drafts', ['calculation_ids' => [$this->calculation->id]])->assertCreated()->json('data');

    expect($response['lines'])->toBe(1)
        ->and($response['quantity'])->toEqual(100)
        ->and($response['estimated_amount'])->toEqual(1000)
        ->and($response['requisition_number'])->not->toBe('');

    $this->getJson(MEIO_API.'/purchase-drafts')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.sku', 'FAST-1');
    $this->postJson(MEIO_API.'/purchase-drafts', ['calculation_ids' => [$this->calculation->id]])->assertStatus(409)->assertJsonPath('code', 'purchase_draft_not_available');
    $this->postJson(MEIO_API.'/purchase-drafts', ['calculation_ids' => [$this->otherCalculation->id]])->assertNotFound();
});

it('refuses the consortium and draft writes without the inventory manager right', function (): void {
    billingActAs($this, $this->accountant);

    $this->getJson(MEIO_API.'/consortia')->assertOk();
    $this->postJson(MEIO_API.'/consortia', ['code' => 'NOPE', 'name' => 'No'])->assertForbidden();
    $this->postJson(MEIO_API.'/purchase-drafts', ['calculation_ids' => [$this->calculation->id]])->assertForbidden();
});
