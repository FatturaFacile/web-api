<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\QualityInspection\Models\QiNcr;

require_once __DIR__.'/QualityInspectionSupport.php';

uses(RefreshDatabase::class);

test('opening an NCR numbers it, moves the lot to quarantine and starts the cost of poor quality at zero', function (): void {
    $gateway = qiSetUp($this);

    $ncr = qiOpenNcr($this);

    expect($ncr['number'])->toMatch('/^NCR-\d{4}-0001$/')
        ->and($ncr['status'])->toBe('open')
        ->and($ncr['disposition'])->toBe('pending')
        ->and($ncr['is_quarantined'])->toBeTrue()
        ->and($ncr['quarantine_location_id'])->toBe('11111111-1111-4111-8111-111111111111')
        ->and($ncr['copq']['total'])->toBe(0.0)
        ->and($gateway->called('quarantine'))->toBe(1);

    expect(qiOpenNcr($this)['number'])->toEndWith('-0002');
});

test('the cost of poor quality adds up scrap, rework labor and material, administration and return costs', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $updated = $this->putJson(QI_API.'/ncrs/'.$ncr['id'], ['scrap_cost' => 100.5, 'rework_labor_cost' => 50, 'rework_material_cost' => 20.25, 'admin_cost' => 10, 'return_cost' => 5])
        ->assertOk()->json('data.copq');

    expect($updated['total'])->toBe(185.75)->and($updated['rework_labor_cost'])->toBe(50.0);
});

test('use as is releases the lot with a concession and needs a reason', function (): void {
    $gateway = qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'use_as_is'])->assertStatus(422);

    $done = $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'use_as_is', 'disposition_notes' => 'Cosmetic only'])->assertOk()->json('data');

    expect($done['status'])->toBe('dispositioned')
        ->and($done['disposition'])->toBe('use_as_is')
        ->and($done['concession_granted'])->toBeTrue()
        ->and($done['is_quarantined'])->toBeFalse()
        ->and($gateway->called('release'))->toBe(1);
});

test('rework creates a production order and keeps the lot in quarantine', function (): void {
    $gateway = qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $done = $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'rework', 'rework_labor_cost' => 120, 'rework_material_cost' => 30])->assertOk()->json('data');

    expect($done['documents']['rework_order_id'])->toBe('22222222-2222-4222-8222-222222222222')
        ->and($done['copq']['total'])->toBe(150.0)
        ->and($done['is_quarantined'])->toBeTrue()
        ->and($gateway->called('rework'))->toBe(1);
});

test('scrap writes the stock off and records the scrap cost from quantity and unit cost when not given', function (): void {
    $gateway = qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $done = $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'scrap'])->assertOk()->json('data');

    expect($done['documents']['scrap_writeoff_id'])->toBe('33333333-3333-4333-8333-333333333333')
        ->and($done['copq']['scrap_cost'])->toBe(500.0)
        ->and($done['copq']['total'])->toBe(500.0)
        ->and($gateway->called('scrap'))->toBe(1);
});

test('return to vendor creates the supplier return and adds the return cost', function (): void {
    $gateway = qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $done = $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'return_to_vendor', 'return_cost' => 35, 'admin_cost' => 15])->assertOk()->json('data');

    expect($done['documents']['supplier_return_id'])->toBe('44444444-4444-4444-8444-444444444444')
        ->and($done['copq']['total'])->toBe(50.0)
        ->and($gateway->called('return'))->toBe(1);
});

test('a disposition is executed once and an NCR cannot be changed after it is closed', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this);

    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/close')->assertStatus(422)->assertJsonPath('code', 'ncr_not_dispositioned');
    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'scrap'])->assertOk();
    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'rework'])->assertStatus(422)->assertJsonPath('code', 'ncr_already_dispositioned');
    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/close')->assertOk()->assertJsonPath('data.status', 'closed');
    $this->putJson(QI_API.'/ncrs/'.$ncr['id'], ['title' => 'Changed'])->assertStatus(422)->assertJsonPath('code', 'ncr_closed');
});

test('a critical NCR is closed only after its 8D investigation is closed', function (): void {
    qiSetUp($this);
    $ncr = qiOpenNcr($this, ['severity' => 'critical']);
    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'scrap'])->assertOk();

    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/close')->assertStatus(422)->assertJsonPath('code', 'critical_ncr_requires_closed_8d');

    $eightD = $this->postJson(QI_API.'/eight-d', ['title' => 'Crack investigation', 'ncr_ids' => [$ncr['id']]])->assertCreated()->json('data');
    qiCloseEightD($this, $eightD['id']);

    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/close')->assertOk();
});

test('only owners, administrators and quality approvers execute a disposition', function (): void {
    qiSetUp($this, 'member');
    $ncr = qiOpenNcr($this);

    $this->postJson(QI_API.'/ncrs/'.$ncr['id'].'/disposition', ['disposition' => 'scrap'])->assertForbidden();
    expect(QiNcr::query()->findOrFail($ncr['id'])->disposition)->toBe('pending');
});

test('the NCR list filters by status, severity, source type and text and the other company sees nothing', function (): void {
    qiSetUp($this);
    qiOpenNcr($this, ['title' => 'Cracked housings']);
    qiOpenNcr($this, ['title' => 'Wrong colour', 'severity' => 'minor', 'source_type' => 'internal_production']);

    $this->getJson(QI_API.'/ncrs?severity=minor')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.title', 'Wrong colour');
    $this->getJson(QI_API.'/ncrs?source_type=supplier_defect')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(QI_API.'/ncrs?q=crack')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(QI_API.'/ncrs?status=closed')->assertOk()->assertJsonPath('meta.total', 0);

    treasuryActAs($this, treasuryActor($this, 'owner', $this->otherTenant), $this->otherTenant);
    $this->getJson(QI_API.'/ncrs')->assertOk()->assertJsonPath('meta.total', 0);
});
