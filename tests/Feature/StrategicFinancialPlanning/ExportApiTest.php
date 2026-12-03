<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use PhpOffice\PhpSpreadsheet\IOFactory;

require_once __DIR__.'/PlanningFeatureSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    sfpfSetUp($this);
    $this->plan = sfpfCreatePlan($this);
    $this->base = sfpfScenarioId($this->plan, 'base');
    $this->url = SFPF_API.'/'.$this->plan['id'].'/scenarios/'.$this->base.'/export';
});

test('the bank model is an xlsx workbook with several sheets and live formulas', function (): void {
    $response = $this->get($this->url.'/excel')->assertOk();
    $content = $response->streamedContent() ?: $response->getContent();

    expect(substr($content, 0, 2))->toBe('PK')->and($response->headers->get('Content-Type'))->toContain('spreadsheetml')
        ->and($response->headers->get('Content-Disposition'))->toContain('attachment')->and($response->headers->get('Content-Disposition'))->toContain('.xlsx');

    $book = IOFactory::load(sfpfTempFile($content));
    $formulas = 0;

    foreach ($book->getAllSheets() as $sheet) {
        foreach ($sheet->getCellCollection()->getCoordinates() as $coordinate) {
            if ($sheet->getCell($coordinate)->isFormula()) {
                $formulas++;
            }
        }
    }

    expect($book->getSheetCount())->toBeGreaterThan(2)->and($formulas)->toBeGreaterThan(0);
});

test('the board pack is a pdf document', function (): void {
    $response = $this->get($this->url.'/pdf')->assertOk();
    $content = $response->streamedContent() ?: $response->getContent();

    expect(substr($content, 0, 4))->toBe('%PDF')->and($response->headers->get('Content-Type'))->toContain('pdf')->and($response->headers->get('Content-Disposition'))->toContain('.pdf');
});

test('the read-only roles can download the exports', function (): void {
    treasuryActor($this, 'accountant_readonly');

    $this->get($this->url.'/excel')->assertOk();
    $this->get($this->url.'/pdf')->assertOk();
});

test('an export of a scenario of another plan or another company is not found', function (): void {
    $other = sfpfCreatePlan($this, ['name' => 'Other plan']);

    $this->get(SFPF_API.'/'.$this->plan['id'].'/scenarios/'.sfpfScenarioId($other, 'base').'/export/excel')->assertNotFound();

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->get($this->url.'/excel')->assertNotFound();
    $this->get($this->url.'/pdf')->assertNotFound();
});
