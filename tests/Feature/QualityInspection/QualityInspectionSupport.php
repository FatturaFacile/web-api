<?php

declare(strict_types=1);

use App\Models\Product;
use App\Models\Tenant;
use Modules\QualityInspection\Contracts\ErpGateway;
use Modules\QualityInspection\Models\QiNcr;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const QI_API = '/api/v1/quality';

/**
 * ERP gateway double: records what the quality module asks of inventory, manufacturing and procurement and returns fixed document ids.
 */
final class FakeErpGateway implements ErpGateway
{
    /** @var list<array{0: string, 1: array<string, mixed>}> */
    public array $calls = [];

    public ?string $category = null;

    public function holdLot(string $lotId, string $reason, ?string $actorId): bool
    {
        $this->calls[] = ['hold', ['lot' => $lotId]];

        return true;
    }

    public function releaseLot(string $lotId, string $reason, ?string $actorId): bool
    {
        $this->calls[] = ['release', ['lot' => $lotId]];

        return true;
    }

    public function moveToQuarantine(QiNcr $ncr, ?string $actorId): ?string
    {
        $this->calls[] = ['quarantine', ['ncr' => $ncr->number]];

        return '11111111-1111-4111-8111-111111111111';
    }

    public function createReworkOrder(QiNcr $ncr, ?string $actorId): string
    {
        $this->calls[] = ['rework', ['ncr' => $ncr->number]];

        return '22222222-2222-4222-8222-222222222222';
    }

    public function writeOffScrap(QiNcr $ncr, ?string $actorId): string
    {
        $this->calls[] = ['scrap', ['ncr' => $ncr->number]];

        return '33333333-3333-4333-8333-333333333333';
    }

    public function createSupplierReturn(QiNcr $ncr, ?string $actorId): string
    {
        $this->calls[] = ['return', ['ncr' => $ncr->number]];

        return '44444444-4444-4444-8444-444444444444';
    }

    public function findLotId(?string $productId, string $lotCode): ?string
    {
        return null;
    }

    public function productCategoryId(string $productId): ?string
    {
        return $this->category;
    }

    public function attachToDeliveryNote(string $deliveryNoteId, string $path, string $originalName, string $mime, int $size, ?string $actorId): bool
    {
        $this->calls[] = ['attach', ['delivery_note' => $deliveryNoteId]];

        return true;
    }

    public function called(string $name): int
    {
        return count(array_filter($this->calls, static fn (array $call): bool => $call[0] === $name));
    }
}

/**
 * A company, an owner signed in (sign-off rights) and the ERP gateway double bound in the container.
 */
function qiSetUp(object $test, string $role = 'owner'): FakeErpGateway
{
    $test->tenant = Tenant::create([
        'name' => 'Qualita '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Qualita SA',
        'country' => 'CH',
        'default_currency' => 'CHF',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Azienda', 'legal_name' => 'Altra Azienda SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->actor = treasuryActor($test, $role);

    $gateway = new FakeErpGateway;
    app()->instance(ErpGateway::class, $gateway);

    return $gateway;
}

function qiProduct(object $test, string $sku = 'SHAFT-1'): Product
{
    return treasuryInTenant($test->tenant, fn (): Product => Product::create([
        'tenant_id' => $test->tenant->id, 'sku' => $sku, 'name' => 'Shaft '.$sku, 'sale_price' => '40', 'cost_price' => '12.5000', 'unit_measure' => 'PZ', 'tax_rate' => '8.1',
    ]));
}

/**
 * Payload of a plan with one critical quantitative parameter (9.9 - 10.1 mm) and one visual check.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function qiPlanPayload(string $productId, array $overrides = []): array
{
    return array_merge([
        'code' => 'PLAN-'.strtoupper(substr(md5((string) microtime(true).random_int(0, 99999)), 0, 6)),
        'name' => 'Shaft goods receipt',
        'product_id' => $productId,
        'trigger_stage' => 'inbound_goods_receipt',
        'sampling_method' => 'every_unit',
        'is_mandatory' => true,
        'parameters' => [
            ['name' => 'Diameter', 'check_type' => 'quantitative_measurement', 'nominal_value' => 10, 'lower_limit' => 9.9, 'upper_limit' => 10.1, 'unit' => 'mm', 'is_critical' => true],
            ['name' => 'Surface', 'check_type' => 'pass_fail_visual'],
        ],
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function qiCreatePlan(object $test, string $productId, array $overrides = []): array
{
    return $test->postJson(QI_API.'/control-plans', qiPlanPayload($productId, $overrides))->assertCreated()->json('data');
}

/**
 * Opens the inspection of a plan on a lot of the given size.
 *
 * @param  array<string, mixed>  $overrides
 */
function qiOpenInspection(object $test, array $plan, string $productId, float $quantity = 2, array $overrides = []): array
{
    $response = $test->postJson(QI_API.'/inspections', array_merge([
        'trigger_stage' => $plan['trigger_stage'], 'control_plan_id' => $plan['id'], 'product_id' => $productId, 'quantity' => $quantity,
        'lot_id' => '55555555-5555-4555-8555-555555555555', 'lot_code' => 'LOT-001',
    ], $overrides))->assertCreated();

    return $response->json('data.0');
}

/**
 * Measurements for every sample of an inspection: the diameter and the visual check.
 *
 * @param  list<float>  $diameters
 * @return list<array<string, mixed>>
 */
function qiMeasurements(array $plan, array $diameters, bool $visualOk = true): array
{
    $diameter = collect($plan['parameters'])->firstWhere('name', 'Diameter')['id'];
    $surface = collect($plan['parameters'])->firstWhere('name', 'Surface')['id'];
    $rows = [];

    foreach ($diameters as $index => $value) {
        $rows[] = ['parameter_id' => $diameter, 'sample_index' => $index + 1, 'measured_value' => $value];
        $rows[] = ['parameter_id' => $surface, 'sample_index' => $index + 1, 'passed' => $visualOk];
    }

    return $rows;
}

/**
 * Opens an NCR of 40 housings of a lot through the API (the lot goes to quarantine in the gateway double).
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function qiOpenNcr(object $test, array $overrides = []): array
{
    return $test->postJson(QI_API.'/ncrs', array_merge([
        'title' => 'Cracked housings', 'source_type' => 'supplier_defect', 'severity' => 'major', 'quantity' => 40, 'unit' => 'PZ', 'unit_cost' => 12.5,
        'lot_id' => '55555555-5555-4555-8555-555555555555', 'lot_code' => 'LOT-9', 'origin_location_id' => '99999999-9999-4999-8999-999999999999',
    ], $overrides))->assertCreated()->json('data');
}

/**
 * Drives an open 8D investigation through D1..D8 and signs it off as effective.
 */
function qiCloseEightD(object $test, string $id): void
{
    $base = QI_API.'/eight-d/'.$id;
    $lead = (string) $test->actor->id;
    $due = now()->addDays(10)->toDateString();

    $test->putJson($base, ['lead_owner_id' => $lead])->assertOk();
    $test->postJson($base.'/advance')->assertOk();
    $test->putJson($base, ['problem_description' => ['what' => 'Cracked housings', 'where' => 'Incoming inspection', 'how_many' => '40 of 500']])->assertOk();
    $test->postJson($base.'/advance')->assertOk();
    $test->postJson($base.'/actions', ['kind' => 'containment', 'description' => 'Sort the stock', 'assignee_id' => $lead, 'due_date' => $due])->assertOk();
    $test->postJson($base.'/advance')->assertOk();
    $test->putJson($base, ['five_whys' => [['why' => 'Why cracked?', 'answer' => 'Brittle resin']], 'ishikawa' => ['material' => ['Wrong resin batch']]])->assertOk();
    $test->postJson($base.'/advance')->assertOk();
    $action = $test->postJson($base.'/actions', ['kind' => 'corrective', 'description' => 'Change resin supplier', 'assignee_id' => $lead, 'due_date' => $due])->assertOk()
        ->json('data.actions');
    $test->postJson($base.'/advance')->assertOk();
    $correctiveId = collect($action)->firstWhere('kind', 'corrective')['id'];
    $test->putJson($base.'/actions/'.$correctiveId, ['status' => 'completed'])->assertOk();
    $test->putJson($base, ['validation_notes' => 'Ten lots without cracks'])->assertOk();
    $test->postJson($base.'/advance')->assertOk();
    $test->postJson($base.'/actions', ['kind' => 'preventive', 'description' => 'Add resin certificate to the control plan', 'due_date' => $due])->assertOk();
    $test->putJson($base, ['effectiveness_check_date' => now()->addMonths(3)->toDateString()])->assertOk();
    $test->postJson($base.'/advance')->assertOk();
    $test->postJson($base.'/verify', ['outcome' => 'effective', 'notes' => 'No recurrence'])->assertOk()->assertJsonPath('data.status', 'closed');
}
