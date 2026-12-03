<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\QualityInspection\Models\QiInspection;
use Modules\QualityInspection\Models\QiNcr;

require_once __DIR__.'/QualityInspectionSupport.php';

uses(RefreshDatabase::class);

test('a manual trigger opens one pending inspection per plan with the sample size of the plan and holds the lot', function (): void {
    $gateway = qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);

    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 3);

    expect($inspection['status'])->toBe('pending')
        ->and($inspection['result'])->toBe('pending')
        ->and($inspection['sample_size'])->toBe(3)
        ->and($inspection['blocks_release'])->toBeTrue()
        ->and($inspection['number'])->toStartWith('QI-')
        ->and($gateway->called('hold'))->toBe(1);
});

test('the sample size follows the sampling method of the plan', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $periodic = qiCreatePlan($this, (string) $product->id, ['sampling_method' => 'periodic_every_n', 'sampling_every_n' => 10]);
    $aql = qiCreatePlan($this, (string) $product->id, ['sampling_method' => 'iso2859_aql', 'aql' => 1.0, 'inspection_level' => 'II']);

    expect(qiOpenInspection($this, $periodic, (string) $product->id, 95)['sample_size'])->toBe(10);

    $sampled = qiOpenInspection($this, $aql, (string) $product->id, 500);

    expect($sampled['sample_size'])->toBe(50)->and($sampled['accept_number'])->toBe(1)->and($sampled['reject_number'])->toBe(2);
});

test('a source document is inspected once per plan and lot', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $source = ['source_type' => 'purchase_receipt', 'source_id' => '77777777-7777-4777-8777-777777777777', 'lot_code' => 'L-1'];

    $first = qiOpenInspection($this, $plan, (string) $product->id, 2, $source);
    $again = qiOpenInspection($this, $plan, (string) $product->id, 2, $source);

    expect($again['id'])->toBe($first['id'])->and(QiInspection::query()->count())->toBe(1);

    $this->getJson(QI_API.'/release-check?source_type=purchase_receipt&source_id='.$source['source_id'])->assertOk()
        ->assertJsonPath('data.releasable', false)->assertJsonPath('data.blocking.0.id', $first['id']);
});

test('measurements inside the tolerance pass the inspection, release the lot and need no NCR', function (): void {
    $gateway = qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 2);

    $done = $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => qiMeasurements($plan, [10.0, 10.1]), 'complete' => true])
        ->assertOk()->json('data');

    expect($done['status'])->toBe('completed')
        ->and($done['result'])->toBe('pass')
        ->and($done['blocks_release'])->toBeFalse()
        ->and($done['ncr_id'])->toBeNull()
        ->and($gateway->called('release'))->toBe(1)
        ->and(QiNcr::query()->count())->toBe(0);

    $measure = collect($done['measurements'])->firstWhere('measured_value', 10.1);
    expect($measure['passed'])->toBeTrue();
});

test('a value out of tolerance fails the inspection, opens an NCR and quarantines the lot', function (): void {
    $gateway = qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 2);

    $done = $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => qiMeasurements($plan, [10.0, 10.3]), 'complete' => true])
        ->assertOk()->json('data');

    expect($done['result'])->toBe('fail')->and($done['blocks_release'])->toBeTrue()->and($done['ncr_id'])->not->toBeNull();

    $ncr = QiNcr::query()->findOrFail($done['ncr_id']);

    expect($ncr->severity)->toBe('critical')
        ->and($ncr->source_type)->toBe('supplier_defect')
        ->and($ncr->is_quarantined)->toBeTrue()
        ->and((float) $ncr->quantity)->toBe(2.0)
        ->and((float) $ncr->unit_cost)->toBe(12.5)
        ->and($ncr->number)->toStartWith('NCR-')
        ->and($gateway->called('quarantine'))->toBe(1)
        ->and($gateway->called('hold'))->toBe(2);
});

test('an AQL inspection accepts up to the acceptance number of failing units unless a critical parameter fails', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id, ['sampling_method' => 'iso2859_aql', 'aql' => 1.0]);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 500);
    $rows = [];

    foreach (range(1, 50) as $sample) {
        $rows[] = ['parameter_id' => $plan['parameters'][0]['id'], 'sample_index' => $sample, 'measured_value' => 10.0];
        $rows[] = ['parameter_id' => $plan['parameters'][1]['id'], 'sample_index' => $sample, 'passed' => $sample !== 7];
    }

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => $rows, 'complete' => true])
        ->assertOk()->assertJsonPath('data.result', 'pass');

    $second = qiOpenInspection($this, $plan, (string) $product->id, 500, ['lot_code' => 'LOT-002']);
    $rows[1]['passed'] = false;
    $rows[3]['passed'] = false;
    $this->postJson(QI_API.'/inspections/'.$second['id'].'/measurements', ['measurements' => $rows, 'complete' => true])
        ->assertOk()->assertJsonPath('data.result', 'fail');
});

test('an inspection cannot be completed with a parameter without measurement and a quantitative value is mandatory', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 1);
    $diameter = $plan['parameters'][0]['id'];

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => [['parameter_id' => $diameter, 'sample_index' => 1]]])
        ->assertStatus(422)->assertJsonPath('code', 'measured_value_required');
    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => [['parameter_id' => $diameter, 'sample_index' => 1, 'measured_value' => 10]], 'complete' => true])
        ->assertStatus(422)->assertJsonPath('code', 'measurements_incomplete');
    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => [['parameter_id' => $diameter, 'sample_index' => 5, 'measured_value' => 10]]])
        ->assertStatus(422)->assertJsonPath('code', 'sample_index_out_of_range');
});

test('a failed inspection is let through only by a concession with a reason, which also dispositions its NCR as use-as-is', function (): void {
    $gateway = qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 1);
    $failed = $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => qiMeasurements($plan, [10.4]), 'complete' => true])->assertOk()->json('data');

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/concede', ['concession_notes' => ''])->assertStatus(422);

    $conceded = $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/concede', ['concession_notes' => 'Customer accepted the deviation'])->assertOk()->json('data');

    expect($conceded['result'])->toBe('conditional_pass')
        ->and($conceded['blocks_release'])->toBeFalse()
        ->and($conceded['concession_notes'])->toBe('Customer accepted the deviation');

    $ncr = QiNcr::query()->findOrFail($failed['ncr_id']);
    expect($ncr->disposition)->toBe('use_as_is')->and($ncr->concession_granted)->toBeTrue()->and($ncr->status)->toBe('dispositioned')
        ->and($gateway->called('release'))->toBe(1);

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/concede', ['concession_notes' => 'again'])->assertStatus(422)->assertJsonPath('code', 'only_failed_can_be_conceded');
});

test('only owners, administrators and quality approvers can concede', function (): void {
    qiSetUp($this, 'member');
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 1);
    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => qiMeasurements($plan, [10.4]), 'complete' => true])->assertOk();

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/concede', ['concession_notes' => 'ok'])->assertForbidden();
});

test('photo evidence needs a file and the file makes the parameter pass', function (): void {
    Storage::fake(config('filesystems.private_disk', config('filesystems.default', 'local')));
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id, ['parameters' => [['name' => 'Label photo', 'check_type' => 'photo_evidence']]]);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 1);
    $parameter = $plan['parameters'][0]['id'];

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => [['parameter_id' => $parameter, 'sample_index' => 1, 'passed' => true]]])
        ->assertStatus(422)->assertJsonPath('code', 'evidence_file_required');

    $this->post(QI_API.'/inspections/'.$inspection['id'].'/evidence', ['parameter_id' => $parameter, 'file' => UploadedFile::fake()->image('label.jpg')], ['Accept' => 'application/json'])
        ->assertCreated()->assertJsonPath('data.measurements.0.has_attachment', true);

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => [], 'complete' => true])->assertStatus(422);
    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => [['parameter_id' => $parameter, 'sample_index' => 1, 'note' => 'ok']], 'complete' => true])
        ->assertOk()->assertJsonPath('data.result', 'pass');
});

test('an open inspection can be cancelled and then no longer blocks', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $plan = qiCreatePlan($this, (string) $product->id);
    $inspection = qiOpenInspection($this, $plan, (string) $product->id, 1, ['source_type' => 'pick_list', 'source_id' => '88888888-8888-4888-8888-888888888888']);

    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/cancel')->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->getJson(QI_API.'/release-check?source_type=pick_list&source_id=88888888-8888-4888-8888-888888888888')->assertOk()->assertJsonPath('data.releasable', true);
    $this->postJson(QI_API.'/inspections/'.$inspection['id'].'/measurements', ['measurements' => qiMeasurements($plan, [10.0])])->assertStatus(422)->assertJsonPath('code', 'inspection_closed');
});

test('the inspection queue filters by stage and status', function (): void {
    qiSetUp($this);
    $product = qiProduct($this);
    $inbound = qiCreatePlan($this, (string) $product->id);
    $shipping = qiCreatePlan($this, (string) $product->id, ['trigger_stage' => 'pre_shipment']);
    qiOpenInspection($this, $inbound, (string) $product->id);
    qiOpenInspection($this, $shipping, (string) $product->id);

    $this->getJson(QI_API.'/inspections?stage=pre_shipment')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.trigger_stage', 'pre_shipment');
    $this->getJson(QI_API.'/inspections?status=pending')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(QI_API.'/inspections?status=completed')->assertOk()->assertJsonPath('meta.total', 0);
});
