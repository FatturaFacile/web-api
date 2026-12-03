<?php

declare(strict_types=1);

use Database\Seeders\Translations\EamTranslations;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Illuminate\Support\Str;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
});

afterEach(function (): void {
    eamThaw();
});

/**
 * The EAM.* texts of a locale as the seeders store them.
 *
 * @return array<string, string>
 */
function eamSeededTexts(string $locale): array
{
    return array_filter(EamTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, 'EAM.'), ARRAY_FILTER_USE_KEY);
}

/**
 * Switches the user (and the request language) to a locale.
 */
function eamSpeak(object $test, string $locale): void
{
    $test->actor->forceFill(['locale' => $locale])->save();
    $test->withHeader('X-Language-Code', $locale);
}

/**
 * Inserts a production operation of the manufacturing module (the foreign key to the production order is deferred and never checked: the test rolls back).
 */
function eamProductionSlot(object $test, string $workCenterId, string $date, string $name, string $status = 'pending'): string
{
    if (! Schema::hasTable('mfg_production_order_operations') || DB::getDriverName() !== 'sqlite') {
        $test->markTestSkipped('The manufacturing operations table is not available on this connection.');
    }

    $id = (string) Str::uuid();

    try {
        DB::statement('PRAGMA defer_foreign_keys = ON');
        DB::table('mfg_production_order_operations')->insert([
            'id' => $id,
            'tenant_id' => (string) $test->tenant->id,
            'production_order_id' => (string) Str::uuid(),
            'work_center_id' => $workCenterId,
            'operation_code' => 'OP-'.Str::upper(Str::random(3)),
            'name' => $name,
            'status' => $status,
            'scheduled_date' => $date,
            'created_at' => now(),
            'updated_at' => now(),
        ]);
    } catch (Throwable $exception) {
        $test->markTestSkipped('The production operations table cannot be filled with plain rows: '.$exception->getMessage());
    }

    return $id;
}

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Dictionary
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('serves the EAM dictionary in the language of the user', function (string $locale): void {
    eamSpeak($this, $locale);

    $response = $this->getJson(EAM_API.'/dictionary')->assertOk()->assertJsonPath('data.locale', $locale);
    $texts = $response->json('data.texts');

    expect($texts)->toEqual(eamSeededTexts($locale))
        ->and($texts['EAM.ERR.loto_permit_required'])->toBe(EamTranslations::all($locale)['EAM.ERR.loto_permit_required'])
        ->and(array_filter(array_keys($texts), static fn (string $key): bool => ! str_starts_with($key, 'EAM.')))->toBe([]);
})->with(['it', 'en', 'de', 'fr']);

it('falls back to English for a language the module does not translate', function (): void {
    $this->withHeader('X-Language-Code', 'es');
    $this->actor->forceFill(['locale' => 'es'])->save();

    $this->getJson(EAM_API.'/dictionary')->assertOk()->assertJsonPath('data.locale', 'en');
});

it('words the API messages and the problems in the language of the user', function (string $locale): void {
    eamSpeak($this, $locale);
    $texts = eamSeededTexts($locale);

    expect($this->getJson(EAM_API.'/assets')->assertOk()->json('message'))->toBe($texts['EAM.MSG.listed']);
    expect($this->getJson(EAM_API.'/dashboard')->assertOk()->json('message'))->toBe($texts['EAM.MSG.loaded']);

    $assetId = eamAsset($this, 'LOC-'.$locale);
    $workOrderId = eamBreakdown($this, $assetId);

    $problem = $this->postJson(EAM_API."/work-orders/{$workOrderId}/start");
    eamAssertProblem($problem, 422, 'loto_permit_required');
    expect($problem->json('detail'))->toBe($texts['EAM.ERR.loto_permit_required']);
})->with(['it', 'en', 'de', 'fr']);

it('has the same keys in the four languages, with the same placeholders', function (): void {
    $definitions = EamTranslations::definitions();
    expect($definitions)->not->toBe([]);

    foreach ($definitions as $key => $tuple) {
        $this->assertCount(4, $tuple, "The key {$key} must carry it, en, de and fr.");

        $placeholders = [];
        foreach ($tuple as $index => $text) {
            $this->assertNotSame('', trim($text), "The key {$key} has an empty text at position {$index}.");
            preg_match_all('/\{(\w+)\}/', $text, $found);
            sort($found[1]);
            $placeholders[] = $found[1];
        }

        $this->assertCount(1, array_unique(array_map('json_encode', $placeholders)), "The placeholders of {$key} differ between the languages.");
    }

    $keys = [];
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        eamSpeak($this, $locale);
        $served = array_keys($this->getJson(EAM_API.'/dictionary')->assertOk()->json('data.texts'));
        sort($served);
        $keys[$locale] = $served;
    }

    expect($keys['en'])->toBe($keys['it'])->and($keys['de'])->toBe($keys['it'])->and($keys['fr'])->toBe($keys['it'])->and(count($keys['it']))->toBeGreaterThan(100);
});

it('translates every business error code of the module', function (): void {
    $texts = eamSeededTexts('en');

    foreach ([
        'asset_not_found', 'parent_not_found', 'parent_level_invalid', 'parent_cycle', 'asset_has_children', 'asset_has_open_work_orders', 'asset_decommissioned', 'asset_required',
        'counter_decrease', 'breakdown_already_open', 'failure_code_unknown', 'failure_code_required', 'invalid_transition', 'loto_not_required', 'loto_steps_incomplete',
        'loto_permit_required', 'assignee_required', 'work_order_closed', 'work_order_not_in_progress', 'restart_before_stop', 'trigger_parameters_missing',
        'plan_has_open_work_orders', 'spare_not_found', 'spare_already_configured', 'interval_required', 'schedule_exists',
    ] as $code) {
        expect($texts)->toHaveKey('EAM.ERR.'.$code);
    }
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Catalogs
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('serves the ISO 14224 taxonomy with labels in the language of the user', function (string $locale): void {
    eamSpeak($this, $locale);
    $texts = eamSeededTexts($locale);

    $codes = $this->getJson(EAM_API.'/catalogs')->assertOk()->json('data.failure_codes');
    $byCode = collect($codes)->keyBy('code');
    $byLevel = collect($codes)->groupBy('level')->map->count()->all();

    expect($byLevel)->toBe(['equipment_class' => 12, 'failure_mode' => 20, 'failure_mechanism' => 25, 'failure_cause' => 11])
        ->and($byCode['FM-BRD']['label'])->toBe($texts['EAM.FC.FM-BRD'])
        ->and($byCode['FMC-LEAKAGE']['parent_code'])->toBe('FMC-MECHANICAL')
        ->and($byCode['FMC-MECHANICAL']['parent_code'])->toBeNull()
        ->and($byCode['FM-BRD']['level'])->toBe('failure_mode');

    foreach ($codes as $code) {
        $this->assertSame($texts['EAM.FC.'.$code['code']] ?? null, $code['label'], "The code {$code['code']} has no label in {$locale}.");
    }
})->with(['it', 'en', 'de', 'fr']);

it('labels the ISO 14224 codes differently in each language', function (): void {
    $labels = [];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        eamSpeak($this, $locale);
        $labels[$locale] = collect($this->getJson(EAM_API.'/catalogs')->assertOk()->json('data.failure_codes'))->firstWhere('code', 'FM-BRD')['label'];
    }

    expect(array_unique($labels))->toHaveCount(4);
});

it('serves the LOTO and inspection templates with their steps', function (string $locale): void {
    eamSpeak($this, $locale);
    $texts = eamSeededTexts($locale);

    $templates = collect($this->getJson(EAM_API.'/catalogs')->assertOk()->json('data.checklist_templates'))->keyBy('code');

    expect($templates->keys()->sort()->values()->all())->toBe(['INSP_CH_OMACCH', 'INSP_IT_ALLEGATO_VI', 'LOTO_CH_SUVA', 'LOTO_IT_DLGS81'])
        ->and($templates['LOTO_CH_SUVA']['steps'])->toHaveCount(8)
        ->and($templates['LOTO_IT_DLGS81']['steps'])->toHaveCount(8)
        ->and($templates['INSP_CH_OMACCH']['steps'])->toHaveCount(6)
        ->and($templates['INSP_IT_ALLEGATO_VI']['steps'])->toHaveCount(6)
        ->and($templates['LOTO_CH_SUVA']['jurisdiction'])->toBe('CH_SUVA')
        ->and($templates['LOTO_IT_DLGS81']['jurisdiction'])->toBe('IT_DLGS81')
        ->and($templates['INSP_CH_OMACCH']['jurisdiction'])->toBe('CH_SUVA')
        ->and($templates['INSP_IT_ALLEGATO_VI']['jurisdiction'])->toBe('IT_DLGS81')
        ->and($templates['LOTO_CH_SUVA']['kind'])->toBe('loto')
        ->and($templates['INSP_IT_ALLEGATO_VI']['kind'])->toBe('inspection');

    foreach ($templates as $code => $template) {
        expect($template['title'])->toBe($texts["EAM.TPL.{$code}.TITLE"]);

        foreach ($template['steps'] as $index => $step) {
            expect($step['step'])->toBe($index + 1)->and($step['text'])->toBe($texts["EAM.TPL.{$code}.S".($index + 1)]);
        }
    }
})->with(['it', 'en', 'de', 'fr']);

it('serves the jurisdictions with their competent bodies', function (): void {
    $jurisdictions = collect($this->getJson(EAM_API.'/catalogs')->assertOk()->json('data.jurisdictions'))->keyBy('code');

    expect($jurisdictions->keys()->all())->toBe(['CH_SUVA', 'IT_DLGS81'])
        ->and($jurisdictions['CH_SUVA']['authority_bodies'])->toBe(['SUVA', 'CFSL / EKAS', 'SVTI', 'SECO'])
        ->and($jurisdictions['CH_SUVA']['regulation'])->toContain('SUVA')->toContain('OMacch')
        ->and($jurisdictions['CH_SUVA']['label'])->toBe(eamText($this, 'EAM.ENUM.JURISDICTION.CH_SUVA'))
        ->and($jurisdictions['IT_DLGS81']['authority_bodies'])->toBe(['INAIL', 'ARPA', 'ASL', 'Organismo notificato'])
        ->and($jurisdictions['IT_DLGS81']['regulation'])->toContain('Art. 71')->toContain('Allegato VI')
        ->and($jurisdictions['IT_DLGS81']['label'])->toBe(eamText($this, 'EAM.ENUM.JURISDICTION.IT_DLGS81'));
});

it('serves the enumerations with localized labels', function (string $locale): void {
    eamSpeak($this, $locale);
    $texts = eamSeededTexts($locale);

    $enums = $this->getJson(EAM_API.'/catalogs')->assertOk()->json('data.enums');

    expect(array_map('count', $enums))->toBe([
        'assetStatus' => 4, 'criticalityClass' => 3, 'hierarchyLevel' => 5, 'triggerType' => 4, 'maintenanceType' => 4, 'priority' => 4, 'workOrderStatus' => 8,
        'jurisdiction' => 2, 'outcome' => 3, 'taxCreditProgram' => 3, 'counterSource' => 4, 'spareHealth' => 3,
    ]);

    $values = static fn (string $name): array => array_column($enums[$name], 'value');
    expect($values('assetStatus'))->toBe(['operational', 'under_maintenance', 'breakdown_stopped', 'decommissioned'])
        ->and($values('criticalityClass'))->toBe(['A_CriticalBottleneck', 'B_Important', 'C_Standard'])
        ->and($values('hierarchyLevel'))->toBe(['plant', 'department', 'line', 'machine', 'subassembly'])
        ->and($values('triggerType'))->toBe(['CalendarDays', 'RunningHoursInterval', 'ProductionStrokesInterval', 'IoTThreshold_Mod163'])
        ->and($values('workOrderStatus'))->toBe(['Open', 'Assigned', 'LotoLocked', 'InProgress', 'PendingParts', 'Completed', 'VerifiedClosed', 'Cancelled'])
        ->and($values('outcome'))->toBe(['Compliant', 'CompliantWithNotes', 'NonCompliantBlocked']);

    expect($enums['assetStatus'][0]['label'])->toBe($texts['EAM.ENUM.ASSET_STATUS.operational'])
        ->and($enums['workOrderStatus'][2]['label'])->toBe($texts['EAM.ENUM.WO_STATUS.LotoLocked'])
        ->and($enums['priority'][3]['label'])->toBe($texts['EAM.ENUM.PRIORITY.CriticalLineStop'])
        ->and($enums['outcome'][2]['label'])->toBe($texts['EAM.ENUM.OUTCOME.NonCompliantBlocked']);

    foreach ($enums as $list) {
        foreach ($list as $option) {
            expect($option['label'])->not->toBe('')->and($option['label'])->not->toStartWith('EAM.');
        }
    }
})->with(['it', 'en', 'de', 'fr']);

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Lookups
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

it('lists the work centers of the company and of the shared master data', function (): void {
    if (! Schema::hasTable('mfg_work_centers')) {
        $this->markTestSkipped('The manufacturing work centers table is not available.');
    }

    $row = static fn (string $code, string $name, ?string $tenantId): array => [
        'id' => (string) Str::uuid(), 'tenant_id' => $tenantId, 'work_center_code' => $code, 'name' => $name, 'created_at' => now(), 'updated_at' => now(),
    ];
    $mine = $row('WC-02', 'Assembly', (string) $this->tenant->id);
    $shared = $row('WC-00', 'Shared hall', null);
    $milling = $row('WC-01', 'Milling', (string) $this->tenant->id);
    $foreign = $row('WC-99', 'Foreign', (string) Str::uuid());
    DB::table('mfg_work_centers')->insert([$mine, $shared, $milling, $foreign]);

    $labels = array_column($this->getJson(EAM_API.'/lookups/work-centers')->assertOk()->json('data'), 'label');
    expect($labels)->toBe(['WC-00 · Shared hall', 'WC-01 · Milling', 'WC-02 · Assembly']);

    // The name of the work center of an asset is served with the asset.
    $assetId = eamAsset($this, 'LK-1', 'machine', null, ['work_center_id' => $milling['id']]);
    $this->getJson(EAM_API."/assets/{$assetId}")->assertOk()->assertJsonPath('data.work_center_id', $milling['id'])->assertJsonPath('data.work_center_name', 'WC-01 · Milling');
});

it('lists the warehouses, items, users and suppliers for the pick lists', function (): void {
    $warehouse = collect($this->getJson(EAM_API.'/lookups/warehouses')->assertOk()->json('data'))->firstWhere('id', (string) $this->warehouse->id);
    expect($warehouse['label'])->toBe('Warehouse MAIN');

    $item = collect($this->getJson(EAM_API.'/lookups/items?q=eam-bearing')->assertOk()->json('data'))->firstWhere('id', (string) $this->product->id);
    expect($item['sku'])->toBe('EAM-BEARING')
        ->and($item['name'])->toBe('Product EAM-BEARING')
        ->and($item['label'])->toBe('EAM-BEARING · Product EAM-BEARING')
        ->and($item['unit_cost'])->toBe(12.5);
    $this->getJson(EAM_API.'/lookups/items?q=NOTHING-LIKE-THIS')->assertOk()->assertJsonCount(0, 'data');
    expect(array_column($this->getJson(EAM_API.'/lookups/items')->assertOk()->json('data'), 'id'))->toContain((string) $this->product->id);

    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $users = collect($this->getJson(EAM_API.'/lookups/users')->assertOk()->json('data'))->keyBy('id');
    expect($users->keys()->sort()->values()->all())->toBe(collect([(string) $this->actor->id, (string) $technician->id])->sort()->values()->all())
        ->and($users[(string) $technician->id]['label'])->toBe($technician->name);

    $this->getJson(EAM_API.'/lookups/suppliers')->assertOk()->assertJson(['success' => true]);
    $this->getJson(EAM_API.'/lookups/suppliers?q=nobody')->assertOk()->assertJsonCount(0, 'data');
});

it('keeps the pick lists of another company out', function (): void {
    eamOtherCompany('Altra Spa');

    expect(array_column($this->getJson(EAM_API.'/lookups/warehouses')->assertOk()->json('data'), 'id'))->not->toContain((string) $this->warehouse->id);
    expect(array_column($this->getJson(EAM_API.'/lookups/items')->assertOk()->json('data'), 'id'))->not->toContain((string) $this->product->id);
    $this->getJson(EAM_API.'/lookups/users')->assertOk()->assertJsonCount(1, 'data');
});

// ---------------------------------------------------------------------------------------------------------------------------------------------------------
// Schedule calendar
// ---------------------------------------------------------------------------------------------------------------------------------------------------------

/**
 * A fleet with maintenance on two work centers: a plan generated preventive order and a manual one on the first, a running breakdown on the second, and a
 * breakdown that was cancelled; plus production operations that do or do not collide with them.
 *
 * @return array{wc1: string, wc2: string, preventive: string, manual: string, breakdown: string, cancelled: string}
 */
function eamCalendarFleet(object $test): array
{
    $wc1 = (string) Str::uuid();
    $wc2 = (string) Str::uuid();

    eamFreeze('2027-04-12 08:00:00');
    $a1 = eamAsset($test, 'CAL-1', 'machine', null, ['work_center_id' => $wc1]);
    $a2 = eamAsset($test, 'CAL-2', 'machine', null, ['work_center_id' => $wc2]);
    $a3 = eamAsset($test, 'CAL-3', 'machine', null, ['work_center_id' => $wc1]);
    eamPlan($test, $a1, ['calendar_interval_days' => 1, 'estimated_downtime_minutes' => 90]);

    // The plan is due the next morning: the order is scheduled 24 hours later (14 April, 08:00) with a block of 90 minutes.
    eamFreeze('2027-04-13 08:00:00');
    $generated = $test->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated')->json('data.generated.0.id');
    $manual = eamManualOrder($test, $a1, ['scheduled_for' => '2027-04-20T08:00:00+00:00']);

    eamFreeze('2027-04-13 08:30:00');
    $breakdown = eamBreakdown($test, $a2);

    eamFreeze('2027-04-13 08:40:00');
    $cancelled = eamBreakdown($test, $a3);
    eamFreeze('2027-04-13 08:50:00');
    $test->postJson(EAM_API."/work-orders/{$cancelled}/cancel")->assertOk();

    return ['wc1' => $wc1, 'wc2' => $wc2, 'preventive' => (string) $generated, 'manual' => $manual, 'breakdown' => $breakdown, 'cancelled' => $cancelled];
}

it('shows maintenance, running breakdowns and capacity blocks on the shared calendar', function (): void {
    $fleet = eamCalendarFleet($this);

    $items = collect($this->getJson(EAM_API.'/schedule-calendar?from=2027-04-12&to=2027-04-30')->assertOk()
        ->assertJsonPath('data.from', '2027-04-12')
        ->assertJsonPath('data.to', '2027-04-30')
        ->json('data.items'));

    expect($items)->toHaveCount(4);

    $byKind = $items->groupBy('kind');
    expect($byKind->keys()->sort()->values()->all())->toBe(['breakdown', 'capacity_block', 'preventive'])
        ->and($byKind['preventive'])->toHaveCount(2)
        ->and($byKind['breakdown'])->toHaveCount(1)
        ->and($byKind['capacity_block'])->toHaveCount(1);

    // The preventive order of the plan: the 90 minute block, not the one hour minimum.
    $planned = $items->firstWhere('work_order_id', $fleet['preventive']);
    expect($planned['kind'])->toBe('preventive')
        ->and($planned['starts_at'])->toBe('2027-04-14T08:00:00+00:00')
        ->and($planned['ends_at'])->toBe('2027-04-14T09:30:00+00:00')
        ->and($planned['work_center_id'])->toBe($fleet['wc1'])
        ->and($planned['status'])->toBe('Open')
        ->and($planned['conflict'])->toBeFalse();

    // A manual order has no estimate: one hour.
    $manual = $items->firstWhere('work_order_id', $fleet['manual']);
    expect($manual['starts_at'])->toBe('2027-04-20T08:00:00+00:00')->and($manual['ends_at'])->toBe('2027-04-20T09:00:00+00:00');

    // The breakdown is still running: no end.
    $running = $items->firstWhere('work_order_id', $fleet['breakdown']);
    expect($running['kind'])->toBe('breakdown')
        ->and($running['starts_at'])->toBe('2027-04-13T08:30:00+00:00')
        ->and($running['ends_at'])->toBeNull()
        ->and($running['work_center_id'])->toBe($fleet['wc2'])
        ->and($running['status'])->toBe('Open');

    // The cancelled breakdown left a released block, shown as a block of its own, not as a work order.
    $block = $byKind['capacity_block']->first();
    expect($block['title'])->toBe('breakdown')
        ->and($block['status'])->toBe('released')
        ->and($block['work_order_id'])->toBe($fleet['cancelled'])
        ->and($block['starts_at'])->toBe('2027-04-13T08:40:00+00:00')
        ->and($block['ends_at'])->toBe('2027-04-13T08:50:00+00:00')
        ->and($items->firstWhere('work_order_id', $fleet['cancelled'])['kind'])->toBe('capacity_block');

    // Chronological order.
    $starts = $items->pluck('starts_at')->all();
    $sorted = $starts;
    sort($sorted);
    expect($starts)->toBe($sorted);
});

it('lists an active capacity block of a running order only once', function (): void {
    $fleet = eamCalendarFleet($this);

    $items = collect($this->getJson(EAM_API.'/schedule-calendar?from=2027-04-12&to=2027-04-30')->assertOk()->json('data.items'));

    // The block of the breakdown and the block of the planned order are the work orders themselves.
    expect($items->where('work_order_id', $fleet['breakdown'])->count())->toBe(1)
        ->and($items->where('work_order_id', $fleet['preventive'])->count())->toBe(1)
        ->and($items->where('kind', 'capacity_block')->where('status', 'active')->count())->toBe(0);
});

it('flags the production slots that overlap a maintenance slot of the same work center', function (): void {
    $fleet = eamCalendarFleet($this);

    $collides = eamProductionSlot($this, $fleet['wc1'], '2027-04-14', 'Milling job');
    $clear = eamProductionSlot($this, $fleet['wc1'], '2027-04-16', 'Turning job');
    $underBreakdown = eamProductionSlot($this, $fleet['wc2'], '2027-04-15', 'Welding job');
    $finished = eamProductionSlot($this, $fleet['wc1'], '2027-04-14', 'Finished job', 'completed');
    eamProductionSlot($this, $fleet['wc1'], '2027-06-01', 'Outside the period');

    $items = collect($this->getJson(EAM_API.'/schedule-calendar?from=2027-04-12&to=2027-04-30')->assertOk()->json('data.items'));
    $production = $items->where('kind', 'production')->keyBy('id');

    expect($production->keys()->sort()->values()->all())->toBe(collect([$collides, $clear, $underBreakdown])->sort()->values()->all())
        ->and($production[$collides]['conflict'])->toBeTrue()
        ->and($production[$collides]['title'])->toBe('Milling job')
        ->and($production[$collides]['work_center_id'])->toBe($fleet['wc1'])
        ->and($production[$collides]['starts_at'])->toBe('2027-04-14T00:00:00+00:00')
        ->and($production[$clear]['conflict'])->toBeFalse()
        // A breakdown that has not been restarted blocks the work center until the end of the period.
        ->and($production[$underBreakdown]['conflict'])->toBeTrue()
        ->and($production->has($finished))->toBeFalse();
});

it('filters the calendar by work center', function (): void {
    $fleet = eamCalendarFleet($this);
    eamProductionSlot($this, $fleet['wc1'], '2027-04-16', 'Turning job');
    eamProductionSlot($this, $fleet['wc2'], '2027-04-15', 'Welding job');

    $second = collect($this->getJson(EAM_API."/schedule-calendar?from=2027-04-12&to=2027-04-30&work_center_id={$fleet['wc2']}")->assertOk()->json('data.items'));
    expect($second->pluck('kind')->sort()->values()->all())->toBe(['breakdown', 'production'])
        ->and($second->pluck('work_center_id')->unique()->values()->all())->toBe([$fleet['wc2']]);

    $first = collect($this->getJson(EAM_API."/schedule-calendar?from=2027-04-12&to=2027-04-30&work_center_id={$fleet['wc1']}")->assertOk()->json('data.items'));
    expect($first->pluck('work_order_id')->filter()->sort()->values()->all())->toBe(collect([$fleet['preventive'], $fleet['manual'], $fleet['cancelled']])->sort()->values()->all())
        ->and($first->where('kind', 'breakdown')->count())->toBe(0);

    $this->getJson(EAM_API.'/schedule-calendar?from=2027-04-12&to=2027-04-30&work_center_id=not-a-uuid')->assertStatus(422)->assertJsonValidationErrors(['work_center_id']);
});

it('limits the calendar to the requested days', function (): void {
    $fleet = eamCalendarFleet($this);
    eamProductionSlot($this, $fleet['wc1'], '2027-04-16', 'Turning job');
    eamProductionSlot($this, $fleet['wc2'], '2027-04-15', 'Welding job');

    $items = collect($this->getJson(EAM_API.'/schedule-calendar?from=2027-04-15&to=2027-04-16')->assertOk()->json('data.items'));

    // The planned order of 14 April and the manual one of 20 April are out; the breakdown, still running, is in.
    expect($items->pluck('kind')->sort()->values()->all())->toBe(['breakdown', 'production', 'production'])
        ->and($items->where('work_order_id', $fleet['preventive'])->count())->toBe(0)
        ->and($items->where('work_order_id', $fleet['manual'])->count())->toBe(0)
        ->and($items->where('work_order_id', $fleet['breakdown'])->count())->toBe(1);
});

it('closes the end of a breakdown on the calendar once the machine restarts', function (): void {
    $fleet = eamCalendarFleet($this);

    eamFreeze('2027-04-13 09:00:00');
    eamSignLoto($this, $fleet['breakdown']);
    $this->postJson(EAM_API."/work-orders/{$fleet['breakdown']}/start")->assertOk();
    eamFreeze('2027-04-13 11:30:00');
    eamComplete($this, $fleet['breakdown'])->assertOk();

    $items = collect($this->getJson(EAM_API.'/schedule-calendar?from=2027-04-12&to=2027-04-30')->assertOk()->json('data.items'));
    $breakdown = $items->firstWhere('work_order_id', $fleet['breakdown']);

    expect($breakdown['ends_at'])->toBe('2027-04-13T11:30:00+00:00')->and($breakdown['status'])->toBe('Completed');
});

it('refuses a calendar longer than 92 days or malformed', function (): void {
    $this->getJson(EAM_API.'/schedule-calendar?from=2027-04-01&to=2027-07-02')->assertOk()->assertJsonPath('data.from', '2027-04-01')->assertJsonPath('data.to', '2027-07-02');
    $this->getJson(EAM_API.'/schedule-calendar?from=2027-04-01&to=2027-07-03')->assertStatus(422)->assertJsonValidationErrors(['to']);
    $this->getJson(EAM_API.'/schedule-calendar?from=2027-04-10&to=2027-04-09')->assertStatus(422)->assertJsonValidationErrors(['to']);
    $this->getJson(EAM_API.'/schedule-calendar')->assertStatus(422)->assertJsonValidationErrors(['from', 'to']);
    $this->getJson(EAM_API.'/schedule-calendar?from=12/04/2027&to=2027-04-30')->assertStatus(422)->assertJsonValidationErrors(['from']);
});

it('shows a single day', function (): void {
    eamCalendarFleet($this);

    $items = collect($this->getJson(EAM_API.'/schedule-calendar?from=2027-04-14&to=2027-04-14')->assertOk()->json('data.items'));

    // The planned order of the day, and the breakdown that has been running since the day before.
    expect($items->pluck('kind')->all())->toBe(['breakdown', 'preventive']);
});

it('keeps the calendar of another company out', function (): void {
    eamCalendarFleet($this);
    eamOtherCompany('Altra Spa');

    $this->getJson(EAM_API.'/schedule-calendar?from=2027-04-12&to=2027-04-30')->assertOk()->assertJsonCount(0, 'data.items');
});
