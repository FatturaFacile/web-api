<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/CuttingSupport.php';

uses(RefreshDatabase::class);

/**
 * A solved 1D job: two sills and two jambs on one remnant and one virgin bar.
 */
function cutSolvedBarJob(object $test): string
{
    cutProfile($test);
    cutRemnant($test, ['length_mm' => 2500]);
    $job = cutJob($test, cutBarItems());
    $test->postJson(CUT_API."/cutting-jobs/{$job->id}/solve")->assertOk();

    return $job->id;
}

test('exports need a solved job', function (): void {
    cutSetUp($this);
    $job = cutJob($this, cutBarItems());

    $this->get(CUT_API."/cutting-jobs/{$job->id}/export/csv")->assertUnprocessable()->assertJsonPath('code', 'job_not_solved');
});

test('the csv cut list has one row per piece', function (): void {
    cutSetUp($this);
    $id = cutSolvedBarJob($this);

    $response = $this->get(CUT_API."/cutting-jobs/{$id}/export/csv")->assertOk();
    $lines = array_values(array_filter(explode("\n", trim($response->streamedContent() ?: $response->getContent()))));

    expect($response->headers->get('Content-Type'))->toContain('text/csv')
        ->and($response->headers->get('Content-Disposition'))->toContain('.csv')
        ->and($lines[0])->toStartWith('job_code,pattern,stock_source')
        ->and($lines)->toHaveCount(5)
        ->and($response->getContent())->toContain('Frame sill')->toContain('Rossi');
});

test('the xml schema is well formed and lists patterns, pieces, cuts and remnants', function (): void {
    cutSetUp($this);
    $id = cutSolvedBarJob($this);

    $xml = simplexml_load_string($this->get(CUT_API."/cutting-jobs/{$id}/export/xml")->assertOk()->getContent());

    expect($xml)->not->toBeFalse()
        ->and((string) $xml['type'])->toBe('1D_Linear')
        ->and(count($xml->Pattern))->toBeGreaterThanOrEqual(2)
        ->and(count($xml->xpath('//Piece')))->toBe(4)
        ->and(count($xml->xpath('//Cut')))->toBeGreaterThanOrEqual(4)
        ->and(count($xml->xpath('//NewRemnantLot')))->toBeGreaterThanOrEqual(1);
});

test('the dxf layout separates stock, parts, cut lines and remnants into layers', function (): void {
    cutSetUp($this);
    $id = cutSolvedBarJob($this);

    $dxf = $this->get(CUT_API."/cutting-jobs/{$id}/export/dxf")->assertOk()->getContent();

    expect($dxf)->toContain('SECTION')->toContain('ENTITIES')->toContain('EOF');

    foreach (['STOCK_BOUNDARY', 'PARTS', 'CUT_LINES', 'DEFECT_ZONES', 'REUSABLE_REMNANTS', 'SCRAP'] as $layer) {
        expect($dxf)->toContain($layer);
    }

    expect(substr_count($dxf, 'LWPOLYLINE'))->toBeGreaterThanOrEqual(8);
});

test('the g-code program rapids, cuts and switches the tool on and off', function (): void {
    cutSetUp($this);
    $id = cutSolvedBarJob($this);

    $nc = $this->get(CUT_API."/cutting-jobs/{$id}/export/gcode")->assertOk()->getContent();

    expect($nc)->toStartWith("%\n")->toContain('G21')->toContain('G90')->toContain('G00 X')->toContain('G01 Y')->toContain('M03')->toContain('M05')->toContain('M30')
        ->and(substr_count($nc, 'M03'))->toBe(substr_count($nc, 'M05'));
});

test('the nesting exports carry the contours as closed paths', function (): void {
    cutSetUp($this);
    cutProfile($this, ['code' => 'STEEL-3000', 'name' => 'Steel sheet', 'kind' => 'SHEET', 'material' => 'Steel', 'alloy' => null, 'thickness_mm' => 2, 'length_mm' => 3000, 'width_mm' => 1500, 'unit_cost' => 120]);
    $job = cutJob($this, [
        ['label' => 'Bracket', 'quantity' => 3, 'length_mm' => 300, 'width_mm' => 200, 'contour_json' => [[0, 0], [300, 0], [300, 100], [100, 100], [100, 200], [0, 200]]],
    ], ['optimization_type' => '2D_TrueShapeDxf', 'material' => 'Steel', 'alloy' => null, 'thickness_mm' => 2, 'part_spacing_mm' => 6]);
    $this->postJson(CUT_API."/cutting-jobs/{$job->id}/solve", ['seed' => 7])->assertOk();

    $nc = $this->get(CUT_API."/cutting-jobs/{$job->id}/export/gcode")->assertOk()->getContent();
    $dxf = $this->get(CUT_API."/cutting-jobs/{$job->id}/export/dxf")->assertOk()->getContent();

    expect(substr_count($nc, 'M03'))->toBe(3)->and(substr_count($dxf, 'CUT_LINES'))->toBeGreaterThanOrEqual(3);
});

test('the label pdf is generated', function (): void {
    cutSetUp($this);
    $id = cutSolvedBarJob($this);

    $response = $this->get(CUT_API."/cutting-jobs/{$id}/labels/pdf")->assertOk();

    expect($response->headers->get('Content-Type'))->toBe('application/pdf')->and(substr($response->getContent(), 0, 4))->toBe('%PDF');
});

test('another company cannot export the job', function (): void {
    cutSetUp($this);
    $id = cutSolvedBarJob($this);
    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->get(CUT_API."/cutting-jobs/{$id}/export/csv")->assertNotFound();
});
