<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\Pattern;
use Modules\CuttingOptimizer\Models\RemnantLot;

require_once __DIR__.'/CuttingSupport.php';

uses(RefreshDatabase::class);

test('a job is created with its parameters and demand items and gets a code', function (): void {
    cutSetUp($this);

    $this->postJson(CUT_API.'/cutting-jobs', cutJobPayload(['demand_items' => cutBarItems()]))
        ->assertCreated()
        ->assertJsonPath('data.status', 'Draft')
        ->assertJsonPath('data.optimization_type', '1D_Linear')
        ->assertJsonPath('data.parameters.blade_kerf_mm', 3)
        ->assertJsonCount(2, 'data.demand_items');

    expect(OptimizationJob::query()->first()->job_code)->toStartWith('CUT-');
});

test('the job input is validated', function (): void {
    cutSetUp($this);

    $this->postJson(CUT_API.'/cutting-jobs', cutJobPayload(['optimization_type' => 'bogus']))->assertUnprocessable()->assertJsonValidationErrors(['optimization_type']);
    $this->postJson(CUT_API.'/cutting-jobs', cutJobPayload(['blade_kerf_mm' => -1]))->assertUnprocessable()->assertJsonValidationErrors(['blade_kerf_mm']);
    $this->postJson(CUT_API.'/cutting-jobs', cutJobPayload(['demand_items' => [['quantity' => 0, 'length_mm' => 100]]]))->assertUnprocessable();
    $this->postJson(CUT_API.'/cutting-jobs', cutJobPayload(['job_code' => 'DUP-1']))->assertCreated();
    $this->postJson(CUT_API.'/cutting-jobs', cutJobPayload(['job_code' => 'DUP-1']))->assertUnprocessable()->assertJsonPath('code', 'job_code_in_use');
});

test('solving uses the reusable remnants first and reserves them', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $remnant = cutRemnant($this, ['length_mm' => 2500]);
    $job = cutJob($this, cutBarItems());

    $response = $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk()->assertJsonPath('data.status', 'Solved');

    $patterns = $response->json('data.patterns');
    $sources = array_column($patterns, 'stock_source');

    expect($sources)->toContain('REMNANT')
        ->and($response->json('data.metrics.existing_remnants_used'))->toBe(1)
        ->and($response->json('data.metrics.total_stock_used'))->toBeGreaterThanOrEqual(1)
        ->and($response->json('data.metrics.unplaced_pieces'))->toBe(0)
        ->and($response->json('data.metrics.yield_percent'))->toBeGreaterThan(50)
        ->and($response->json('data.metrics.estimated_material_cost'))->toBeLessThan($response->json('data.metrics.baseline_material_cost'));

    $remnant->refresh();
    expect($remnant->status->value)->toBe('Reserved')->and($remnant->reserved_job_id)->toBe($job->id);

    foreach ($response->json('data.demand_items') as $item) {
        expect($item['allocated_quantity'])->toBe($item['quantity']);
    }
});

test('a simulation never locks stock', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $remnant = cutRemnant($this);
    $job = cutJob($this, cutBarItems(), ['source_type' => 'Quote', 'simulation' => true]);

    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk()->assertJsonPath('data.simulation', true);

    expect($remnant->refresh()->status->value)->toBe('Available');

    $pattern = Pattern::query()->where('job_id', $job->id)->first();
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/patterns/{$pattern->id}/confirm")->assertUnprocessable()->assertJsonPath('code', 'job_is_simulation');
});

test('solving again releases the previous reservation and rebuilds the patterns', function (): void {
    cutSetUp($this);
    cutProfile($this);
    cutRemnant($this);
    $job = cutJob($this, cutBarItems());

    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    expect(Pattern::query()->where('job_id', $job->id)->count())->toBe(RemnantLot::query()->where('reserved_job_id', $job->id)->count() + OptimizationJob::query()->find($job->id)->total_stock_used);
});

test('turning the remnant priority off ignores the remnants', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $remnant = cutRemnant($this);
    $job = cutJob($this, cutBarItems(), ['remnant_priority_enabled' => false]);

    $response = $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    expect(array_column($response->json('data.patterns'), 'stock_source'))->not->toContain('REMNANT')
        ->and($remnant->refresh()->status->value)->toBe('Available');
});

test('a job without stock or demand cannot be solved', function (): void {
    cutSetUp($this);
    $empty = cutJob($this);
    $noStock = cutJob($this, cutBarItems());

    $this->postJson(CUT_API."/cutting-jobs/{$empty->id}/solve")->assertUnprocessable()->assertJsonPath('code', 'no_demand');
    $this->postJson(CUT_API."/cutting-jobs/{$noStock->id}/solve")->assertUnprocessable()->assertJsonPath('code', 'no_stock');
});

test('changing a solved job puts it back to draft and frees its remnants', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $remnant = cutRemnant($this);
    $job = cutJob($this, cutBarItems());
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    $this->putJson(CUT_API."/cutting-jobs/{$job->id}", ['name' => 'Renamed', 'blade_kerf_mm' => 4])->assertOk()->assertJsonPath('data.status', 'Draft')->assertJsonPath('data.parameters.blade_kerf_mm', 4);

    expect($remnant->refresh()->status->value)->toBe('Available')->and(Pattern::query()->where('job_id', $job->id)->count())->toBe(0);
});

test('executing a pattern deducts the stock and registers the reusable remnants with barcodes', function (): void {
    cutSetUp($this);
    $profile = cutProfile($this, ['available_quantity' => 5]);
    $job = cutJob($this, [['label' => 'Rail', 'quantity' => 2, 'length_mm' => 1000, 'width_mm' => 40, 'assembly_position' => 'R1', 'customer_reference' => 'Bianchi']]);
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();
    $pattern = Pattern::query()->where('job_id', $job->id)->firstOrFail();

    $response = $this->postJson(CUT_API."/cutting-jobs/{$job->id}/patterns/{$pattern->id}/confirm", ['location' => 'RACK-B2'])
        ->assertOk()
        ->assertJsonPath('data.pattern.execution_status', 'Executed')
        ->assertJsonCount(2, 'data.piece_labels')
        ->assertJsonCount(1, 'data.created_remnants')
        ->assertJsonPath('data.created_remnants.0.location', 'RACK-B2')
        ->assertJsonPath('data.created_remnants.0.status', 'Available');

    $barcode = $response->json('data.created_remnants.0.barcode');
    expect($barcode)->toStartWith('RM-')
        ->and($response->json('data.piece_labels.0.barcode.type'))->toBe('code128')
        ->and($response->json('data.piece_labels.0.customer'))->toBe('Bianchi')
        ->and($profile->refresh()->available_quantity)->toBe(4)
        ->and(OptimizationJob::query()->find($job->id)->status->value)->toBe('Executed')
        ->and(RemnantLot::query()->where('barcode', $barcode)->first()->parent_pattern_id)->toBe($pattern->id);

    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/patterns/{$pattern->id}/confirm")->assertUnprocessable();
    $this->deleteJson(CUT_API."/cutting-jobs/{$job->id}")->assertUnprocessable()->assertJsonPath('code', 'job_executed');
});

test('a consumed remnant stays consumed and the job is partially executed until every pattern is done', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $remnant = cutRemnant($this, ['length_mm' => 2500]);
    $job = cutJob($this, cutBarItems());
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();
    $patterns = Pattern::query()->where('job_id', $job->id)->orderBy('sequence')->get();

    expect($patterns->count())->toBeGreaterThan(1);

    $remnantPattern = $patterns->firstWhere('stock_source', 'REMNANT');
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/patterns/{$remnantPattern->id}/confirm")->assertOk();

    expect($remnant->refresh()->status->value)->toBe('Consumed')->and(OptimizationJob::query()->find($job->id)->status->value)->toBe('PartiallyExecuted');

    $this->putJson(CUT_API."/cutting-jobs/{$job->id}", ['name' => 'Too late'])->assertUnprocessable()->assertJsonPath('code', 'job_not_open');
});

test('cuts are confirmed one by one in order and return the thermal labels', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $job = cutJob($this, [['label' => 'Rail', 'quantity' => 3, 'length_mm' => 1000, 'width_mm' => 40, 'assembly_position' => 'R1']]);
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();
    $pattern = Pattern::query()->where('job_id', $job->id)->firstOrFail();
    $base = CUT_API."/cutting-jobs/{$job->id}/patterns/{$pattern->id}/steps";

    $this->postJson("{$base}/2/confirm")->assertUnprocessable()->assertJsonPath('code', 'previous_step_pending');
    $this->postJson("{$base}/99/confirm")->assertNotFound()->assertJsonPath('code', 'step_not_found');

    $first = $this->postJson("{$base}/1/confirm")->assertOk()->assertJsonPath('data.execution_status', 'InProgress')->assertJsonPath('data.remaining_pieces', 2);
    expect($first->json('data.labels'))->toHaveCount(1)
        ->and($first->json('data.labels.0.job_code'))->toBe($job->job_code)
        ->and($first->json('data.labels.0.assembly_position'))->toBe('R1')
        ->and($first->json('data.labels.0.barcode.value'))->toContain($job->job_code);

    $this->postJson("{$base}/1/confirm")->assertUnprocessable()->assertJsonPath('code', 'step_already_confirmed');
    $this->postJson("{$base}/2/confirm")->assertOk();
    $this->postJson("{$base}/3/confirm")->assertOk()->assertJsonPath('data.remaining_pieces', 0);
});

test('complementary mitres nest on one bar', function (): void {
    cutSetUp($this);
    cutProfile($this, ['width_mm' => 50]);
    $job = cutJob($this, [['label' => 'Miter', 'quantity' => 6, 'length_mm' => 1000, 'width_mm' => 50, 'left_angle_deg' => 45, 'right_angle_deg' => 45]], ['head_trim_mm' => 0, 'tail_trim_mm' => 0]);

    $response = $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    expect($response->json('data.patterns'))->toHaveCount(1)->and($response->json('data.patterns.0.placements.0.left_angle_deg'))->toBe(45);
});

test('a 2D guillotine job returns numbered stage cuts and classifies the leftovers', function (): void {
    cutSetUp($this);
    cutProfile($this, ['code' => 'MDF-2800', 'name' => 'MDF sheet', 'kind' => 'SHEET', 'material' => 'MDF', 'alloy' => null, 'thickness_mm' => 18, 'length_mm' => 2800, 'width_mm' => 2070, 'unit_cost' => 90]);
    $job = cutJob($this, [
        ['label' => 'Side', 'quantity' => 4, 'length_mm' => 800, 'width_mm' => 600],
        ['label' => 'Shelf', 'quantity' => 6, 'length_mm' => 500, 'width_mm' => 400, 'grain_direction' => 'Horizontal'],
    ], ['optimization_type' => '2D_Guillotine', 'material' => 'MDF', 'alloy' => null, 'thickness_mm' => 18, 'blade_kerf_mm' => 4, 'min_reusable_remnant_length_mm' => 500, 'min_reusable_remnant_width_mm' => 400, 'enforce_grain_direction' => true]);

    $response = $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();
    $pattern = $response->json('data.patterns.0');

    expect(array_column($pattern['cut_sequence'], 'sequence'))->toBe(range(1, count($pattern['cut_sequence'])))
        ->and(array_unique(array_column($pattern['cut_sequence'], 'stage')))->toContain(1)->toContain(2)
        ->and($pattern['created_remnant_specs'])->not->toBe([])
        ->and($pattern['created_remnant_specs'][0]['barcode'])->toStartWith('RM-')
        ->and($response->json('data.metrics.reusable_remnant_percent'))->toBeGreaterThan(0);
});

test('the cut lines of production orders and quotes are imported in batch', function (): void {
    cutSetUp($this);
    $job = cutJob($this);
    $quote = cutQuote($this->tenant);

    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/demand-items/import", [
        'sources' => [['type' => 'Quote', 'id' => $quote->id, 'lines' => [['label' => 'Quoted frame', 'quantity' => 4, 'length_mm' => 1500, 'width_mm' => 40]]]],
    ])->assertCreated()->assertJsonPath('data.0.source_reference', 'Q-2027-001')->assertJsonPath('data.0.source_type', 'Quote');

    expect($job->refresh()->simulation)->toBeTrue()->and($job->source_references)->toBe(['Q-2027-001']);

    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/demand-items/import", [
        'sources' => [['type' => 'Quote', 'id' => (string) Str::uuid(), 'lines' => [['quantity' => 1, 'length_mm' => 100]]]],
    ])->assertNotFound()->assertJsonPath('code', 'source_not_found');
});

test('demand items can be changed and deleted while the job is open', function (): void {
    cutSetUp($this);
    $job = cutJob($this, cutBarItems());
    $itemId = $job->demandItems()->first()->id;

    $this->putJson(CUT_API."/cutting-jobs/{$job->id}/demand-items/{$itemId}", ['quantity' => 7])->assertOk()->assertJsonPath('data.quantity', 7);
    $this->deleteJson(CUT_API."/cutting-jobs/{$job->id}/demand-items/{$itemId}")->assertOk();
    $this->getJson(CUT_API."/cutting-jobs/{$job->id}/demand-items")->assertOk()->assertJsonCount(1, 'data');
});

test('another company never sees the jobs of this one', function (): void {
    cutSetUp($this);
    $job = cutJob($this, cutBarItems());
    $other = treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(CUT_API.'/cutting-jobs')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(CUT_API."/cutting-jobs/{$job->id}")->assertNotFound();
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertNotFound();

    expect($other)->not->toBeNull();
});

test('a cancelled job releases its remnants', function (): void {
    cutSetUp($this);
    cutProfile($this);
    $remnant = cutRemnant($this);
    $job = cutJob($this, cutBarItems());
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/cancel")->assertOk()->assertJsonPath('data.status', 'Cancelled');

    expect($remnant->refresh()->status->value)->toBe('Available');
});

test('the dictionary serves the texts of the request language and the catalogues', function (): void {
    cutSetUp($this);

    $this->getJson(CUT_API.'/cutting-dictionary')->assertOk()->assertJsonPath('data.locale', 'en')
        ->assertJsonPath('data.catalogs.optimization_types', ['1D_Linear', '2D_Guillotine', '2D_TrueShapeDxf'])
        ->assertJsonStructure(['data' => ['texts']]);
});
