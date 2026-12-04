<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/TransferPricingSupport.php';

uses(RefreshDatabase::class);

function rcCreate(object $test, array $payload): string
{
    return (string) $test->postJson(RC_API, $payload + ['currency' => 'CHF'])->assertCreated()->json('data.id');
}

test('the hierarchy is a tree: a center cannot become the child of its own descendant and a center with children is not deleted', function (): void {
    tpSetUp($this);
    $group = rcCreate($this, ['code' => 'HQ', 'name' => 'Headquarters', 'center_type' => 'PROFIT']);
    $child = rcCreate($this, ['code' => 'HQ-IT', 'name' => 'IT services', 'center_type' => 'COST', 'parent_id' => $group]);

    $this->putJson(RC_API.'/'.$group, ['parent_id' => $child])->assertUnprocessable()->assertJsonPath('code', 'center_cycle');
    $this->deleteJson(RC_API.'/'.$group)->assertUnprocessable()->assertJsonPath('code', 'center_has_children');

    $tree = $this->getJson(RC_API.'/tree')->assertOk()->json('data');
    expect($tree)->toHaveCount(1)->and($tree[0]['children'][0]['code'])->toBe('HQ-IT');

    $this->postJson(RC_API, ['code' => 'HQ', 'name' => 'Duplicate', 'center_type' => 'COST'])->assertUnprocessable();
});

test('an internal transfer is priced at standard cost, transfer price or cost plus', function (): void {
    tpSetUp($this);
    $supplier = rcCreate($this, ['code' => 'IT', 'name' => 'IT services', 'center_type' => 'COST', 'internal_transfer_pricing_rule' => 'COST_PLUS', 'internal_markup_pct' => 10]);
    $client = rcCreate($this, ['code' => 'SALES', 'name' => 'Sales', 'center_type' => 'PROFIT']);
    $base = ['from_center_id' => $supplier, 'to_center_id' => $client, 'transfer_date' => '2027-03-10', 'description' => 'Helpdesk hours', 'quantity' => 10, 'unit_cost' => 50];

    $this->postJson(RC_API.'/internal-transfers', $base)->assertCreated()
        ->assertJsonPath('data.pricing_rule', 'COST_PLUS')
        ->assertJsonPath('data.standard_cost_amount', '500.00')
        ->assertJsonPath('data.amount', '550.00');

    $this->postJson(RC_API.'/internal-transfers', $base + ['pricing_rule' => 'STANDARD_COST'])->assertCreated()->assertJsonPath('data.amount', '500.00');
    $this->postJson(RC_API.'/internal-transfers', $base + ['pricing_rule' => 'TRANSFER_PRICE'])->assertUnprocessable()->assertJsonPath('code', 'transfer_price_required');
    $this->postJson(RC_API.'/internal-transfers', $base + ['pricing_rule' => 'TRANSFER_PRICE', 'transfer_price' => 70])->assertCreated()->assertJsonPath('data.amount', '700.00');
    $this->postJson(RC_API.'/internal-transfers', array_merge($base, ['to_center_id' => $supplier]))->assertUnprocessable();
});

test('the P&L rolls the children up, nets the internal transfers and computes EBIT, ROCE and ROI on the invested capital', function (): void {
    tpSetUp($this);
    $analyticalA = tpCostCenter($this->provider, 'CC-A', 'production');
    $analyticalB = tpCostCenter($this->provider, 'CC-B', 'production');
    tpLedger($this->provider, $analyticalA, '10000.00', 'Sales', 'revenue');
    tpLedger($this->provider, $analyticalA, '3000.00', 'Materials', 'direct_material');
    tpLedger($this->provider, $analyticalA, '1000.00', 'Rent', 'fixed_overhead');
    tpLedger($this->provider, $analyticalB, '2000.00', 'Services', 'revenue');

    $parent = rcCreate($this, ['code' => 'DIV', 'name' => 'Division', 'center_type' => 'INVESTMENT', 'invested_capital' => 20000]);
    $a = rcCreate($this, ['code' => 'DIV-A', 'name' => 'Line A', 'center_type' => 'PROFIT', 'parent_id' => $parent, 'analytical_cost_center_id' => $analyticalA->id, 'invested_capital' => 30000]);
    $b = rcCreate($this, ['code' => 'DIV-B', 'name' => 'Line B', 'center_type' => 'PROFIT', 'parent_id' => $parent, 'analytical_cost_center_id' => $analyticalB->id]);
    $outside = rcCreate($this, ['code' => 'OUT', 'name' => 'Outside', 'center_type' => 'COST']);

    // Inside the division: nets out. From the outside center to Line A: an internal charge for the division.
    $this->postJson(RC_API.'/internal-transfers', ['from_center_id' => $a, 'to_center_id' => $b, 'transfer_date' => '2027-03-11', 'description' => 'Semi-finished', 'unit_cost' => 500, 'pricing_rule' => 'STANDARD_COST'])->assertCreated();
    $this->postJson(RC_API.'/internal-transfers', ['from_center_id' => $outside, 'to_center_id' => $a, 'transfer_date' => '2027-03-12', 'description' => 'Maintenance', 'unit_cost' => 1000, 'pricing_rule' => 'STANDARD_COST'])->assertCreated();

    $pnl = $this->getJson(RC_API.'/'.$parent.'/pnl?from=2027-01-01&to=2027-12-31')->assertOk()->json('data');
    $card = $pnl['scorecard'];

    expect($card['external_revenue'])->toBe('12000.00')
        ->and($card['direct_costs'])->toBe('3000.00')
        ->and($card['indirect_costs'])->toBe('1000.00')
        ->and($card['internal_transfers_in'])->toBe('0.00')
        ->and($card['internal_transfers_out'])->toBe('1000.00')
        ->and($card['contribution_margin'])->toBe('8000.00')
        ->and($card['ebit'])->toBe('7000.00')
        ->and($card['capital_employed'])->toBe('50000.00')
        ->and($card['roce_pct'])->toBe(14.0)
        ->and($card['roi_pct'])->toBe(14.0)
        ->and($pnl['children'])->toHaveCount(2);

    $this->getJson(RC_API.'/pnl-overview?from=2027-01-01&to=2027-12-31')->assertOk()->assertJsonCount(4, 'data');
});

test('a read only role consults the centers but cannot write', function (): void {
    tpSetUp($this, 'accountant_readonly');

    $this->getJson(RC_API)->assertOk();
    $this->postJson(RC_API, ['code' => 'X', 'name' => 'X', 'center_type' => 'COST'])->assertForbidden();
});

test('the centers of another company are never visible', function (): void {
    tpSetUp($this);
    $id = rcCreate($this, ['code' => 'HQ', 'name' => 'Headquarters', 'center_type' => 'PROFIT']);

    icActAs($this->outsiderAccountant, $this->outsider);
    $this->getJson(RC_API.'/'.$id)->assertNotFound();
    $this->getJson(RC_API)->assertOk()->assertJsonCount(0, 'data');
});
