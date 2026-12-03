<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/GrantsSupport.php';

uses(RefreshDatabase::class);

test('a Transizione 5.0 project needs the CUP and takes the statutory clause of its scheme', function (): void {
    grSetUp($this);

    $this->postJson(GR_API.'/projects', grProjectPayload(['cup_code' => null]))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'cup_required')
        ->assertJsonPath('detail', 'The CUP is mandatory for projects of type Transition50_IT.');

    $project = $this->postJson(GR_API.'/projects', grProjectPayload(['cup_code' => 'j12f24000010001']))
        ->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.cup_code', GR_TEST_CUP)
        ->assertJsonPath('data.currency', 'EUR')
        ->json('data');

    expect($project['statutory_clause_template'])->toBe(GR_TEST_CLAUSE)
        ->and($project['double_dipping_strict_lock'])->toBeTrue();
});

test('a Swiss project needs no CUP, works in francs and keeps its own clause when given', function (): void {
    grSetUp($this);

    $project = grSwissProject($this, ['statutory_clause_template' => 'Projekt Innosuisse 55.21']);

    expect($project['currency'])->toBe('CHF')
        ->and($project['cup_code'])->toBeNull()
        ->and($project['statutory_clause_template'])->toBe('Projekt Innosuisse 55.21')
        ->and((float) $project['cash_contribution_budget'])->toBe(50000.0);

    $default = grSwissProject($this);
    expect($default['statutory_clause_template'])->toContain('Innosuisse');
});

test('the project code is unique in the company and a CUP must have the official shape', function (): void {
    grSetUp($this);
    grProject($this, ['code' => 'DUP-1']);

    $this->postJson(GR_API.'/projects', grProjectPayload(['code' => 'DUP-1']))->assertUnprocessable()->assertJsonPath('code', 'project_code_taken');
    $this->postJson(GR_API.'/projects', grProjectPayload(['cup_code' => 'SHORT']))->assertUnprocessable()->assertJsonValidationErrors(['cup_code']);
});

test('the validation messages and the field names come from the seeded dictionary', function (): void {
    grSetUp($this);

    $response = $this->postJson(GR_API.'/projects', ['project_type' => 'unknown'])->assertUnprocessable();

    expect($response->json('errors.code.0'))->toBe('The code field is required.')
        ->and($response->json('errors.title.0'))->toBe('The title field is required.')
        ->and($response->json('errors.project_type.0'))->toBe('The selected project type is not allowed.');
});

test('a project is changed, listed with filters and deleted unless it is closed', function (): void {
    grSetUp($this);
    $t50 = grProject($this, ['code' => 'A-1', 'title' => 'Line alpha']);
    $swiss = grSwissProject($this, ['code' => 'B-1', 'title' => 'Vision beta']);

    $this->putJson(GR_API.'/projects/'.$t50['id'], ['title' => 'Line alpha 2', 'status' => 'approved'])
        ->assertOk()->assertJsonPath('data.title', 'Line alpha 2')->assertJsonPath('data.status', 'approved')->assertJsonPath('data.cup_code', GR_TEST_CUP);

    expect(collect($this->getJson(GR_API.'/projects')->assertOk()->json('data'))->pluck('code')->sort()->values()->all())->toBe(['A-1', 'B-1']);
    expect(collect($this->getJson(GR_API.'/projects?project_type=Innosuisse_CH')->json('data'))->pluck('id')->all())->toBe([$swiss['id']]);
    expect(collect($this->getJson(GR_API.'/projects?search=alpha')->json('data'))->pluck('id')->all())->toBe([$t50['id']]);
    expect(collect($this->getJson(GR_API.'/projects?search='.strtolower(GR_TEST_CUP))->json('data'))->pluck('id')->all())->toBe([$t50['id']]);

    $this->putJson(GR_API.'/projects/'.$swiss['id'], ['status' => 'closed'])->assertOk();
    $this->deleteJson(GR_API.'/projects/'.$swiss['id'])->assertUnprocessable()->assertJsonPath('code', 'project_closed');
    $this->deleteJson(GR_API.'/projects/'.$t50['id'])->assertOk();
    $this->getJson(GR_API.'/projects/'.$t50['id'])->assertNotFound()->assertJsonPath('code', 'project_not_found');
});

test('the projects of another company are never visible', function (): void {
    grSetUp($this);
    $project = grProject($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(GR_API.'/projects/'.$project['id'])->assertNotFound();
    $this->putJson(GR_API.'/projects/'.$project['id'], ['title' => 'Hijack'])->assertNotFound();
    expect($this->getJson(GR_API.'/projects')->json('data'))->toBe([]);
});

test('a reader without write access cannot create a project', function (): void {
    grSetUp($this, 'member');

    $this->getJson(GR_API.'/projects')->assertForbidden();
    $this->postJson(GR_API.'/projects', grProjectPayload())->assertForbidden();
});

test('the dictionary serves the texts and the catalogues of the module', function (): void {
    grSetUp($this);

    $response = $this->getJson(GR_API.'/dictionary')->assertOk();
    $texts = $response->json('data.texts');
    $catalogs = $response->json('data.catalogs');

    expect($response->json('data.locale'))->toBe('en')
        ->and($texts['GRANTS.V.PROJECT_TYPE.Innosuisse_CH'])->toBe('Innosuisse project (CH)')
        ->and($texts['GRANTS.ERR.f24_locked'])->toContain('F24 quota locked')
        ->and(collect($catalogs['innosuisse_caps'])->pluck('value', 'code')->all())->toBe(['senior_researcher' => 140.0, 'researcher' => 110.0, 'engineer' => 100.0, 'technician' => 80.0, 'project_manager' => 120.0])
        ->and(collect($catalogs['f24_tax_codes'])->pluck('code')->all())->toBe(['7072', '6936', '6938'])
        ->and(collect($catalogs['academic_partners'])->pluck('code')->all())->toBe(['ETH', 'EPFL', 'SUPSI', 'ZHAW'])
        ->and(collect($catalogs['project_types'])->firstWhere('code', 'Transition50_IT'))->toMatchArray(['requires_cup' => true, 'f24_tax_code' => '7072', 'installments' => 5])
        ->and($catalogs['enums']['pv_tier'])->toBe(['none', 'tier_130', 'tier_140', 'tier_150']);
});

test('a company row overrides the global Innosuisse cap of a role', function (): void {
    grSetUp($this);

    DB::table('grants_lookup_values')->insert([
        'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'kind' => 'innosuisse_cap', 'code' => 'researcher', 'jurisdiction' => 'CH', 'numeric_value' => 95, 'currency' => 'CHF',
        'label_key' => 'GRANTS.CAP.researcher', 'sort_order' => 1, 'is_active' => true, 'created_at' => now(), 'updated_at' => now(),
    ]);

    $caps = collect($this->getJson(GR_API.'/dictionary')->json('data.catalogs.innosuisse_caps'));

    expect($caps->where('code', 'researcher'))->toHaveCount(1)->and((float) $caps->firstWhere('code', 'researcher')['value'])->toBe(95.0)->and($caps)->toHaveCount(5);
});

test('milestones and academic partner payments feed the cash versus in-kind balance of a Swiss project', function (): void {
    grSetUp($this);
    $project = grSwissProject($this);
    $path = GR_API.'/projects/'.$project['id'];

    $milestone = $this->postJson($path.'/milestones', ['code' => 'M1', 'title' => 'Prototype', 'due_date' => '2027-06-30', 'cash_budget' => 20000, 'in_kind_budget' => 40000])
        ->assertCreated()->json('data');
    $this->postJson($path.'/milestones', ['code' => 'M1', 'title' => 'Duplicate'])->assertUnprocessable()->assertJsonPath('code', 'milestone_code_taken');
    $this->putJson($path.'/milestones/'.$milestone['id'], ['code' => 'M1', 'title' => 'Prototype v2', 'status' => 'reached'])->assertOk()->assertJsonPath('data.status', 'reached');

    $this->postJson($path.'/partner-payments', ['milestone_id' => $milestone['id'], 'partner_code' => 'ETH', 'invoice_ref' => 'ETH-2027-04', 'amount' => 12000, 'paid_at' => '2027-03-01'])->assertCreated();
    $this->postJson($path.'/partner-payments', ['partner_code' => 'SUPSI', 'amount' => 3000])->assertCreated();

    $balance = $this->getJson($path.'/balance')->assertOk()->json('data');
    expect($balance['cash_budget'])->toEqual(50000)->and($balance['cash_paid'])->toEqual(15000)->and($balance['cash_balance'])->toEqual(35000)
        ->and($balance['in_kind_budget'])->toEqual(100000)->and($balance['in_kind_booked'])->toEqual(0);

    $rows = $this->getJson($path.'/milestones')->assertOk()->json('data');
    expect($rows)->toHaveCount(1)->and($rows[0]['cash_paid'])->toEqual(12000);
    expect($this->getJson($path.'/partner-payments')->json('data'))->toHaveCount(2);
});

test('partner payments only exist on Swiss projects', function (): void {
    grSetUp($this);
    $project = grProject($this);

    $this->postJson(GR_API.'/projects/'.$project['id'].'/partner-payments', ['partner_code' => 'ETH', 'amount' => 1000])
        ->assertUnprocessable()->assertJsonPath('code', 'partner_payments_swiss_only');
});

test('a purchase order linked to a project carries its CUP and clause and marks the order as annotated', function (): void {
    grSetUp($this);
    $project = grProject($this);
    $other = grProject($this, ['code' => 'OTHER-1']);
    $orderId = (string) Str::uuid();

    expect($this->getJson(GR_API.'/purchase-orders/'.$orderId.'/annotation')->assertOk()->json('data'))->toBeNull();

    $link = $this->postJson(GR_API.'/projects/'.$project['id'].'/purchase-orders', ['purchase_order_id' => $orderId])->assertCreated()->json('data');
    $again = $this->postJson(GR_API.'/projects/'.$project['id'].'/purchase-orders', ['purchase_order_id' => $orderId])->assertCreated()->json('data');
    expect($again['id'])->toBe($link['id']);

    $this->postJson(GR_API.'/projects/'.$other['id'].'/purchase-orders', ['purchase_order_id' => $orderId])->assertUnprocessable()->assertJsonPath('code', 'order_linked_elsewhere');

    expect(DB::table('grants_purchase_order_links')->where('purchase_order_id', $orderId)->value('annotated_at'))->toBeNull();

    $annotation = $this->getJson(GR_API.'/purchase-orders/'.$orderId.'/annotation')->assertOk()->json('data');

    expect($annotation['cup_code'])->toBe(GR_TEST_CUP)
        ->and($annotation['statutory_clause'])->toBe(GR_TEST_CLAUSE)
        ->and($annotation['project_code'])->toBe($project['code'])
        ->and(DB::table('grants_purchase_order_links')->where('purchase_order_id', $orderId)->value('annotated_at'))->not->toBeNull();
});
