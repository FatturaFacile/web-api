<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\MultiBranch\Application\Commands\AllocateChronologicalBranchDocumentNumberCommand;
use Modules\MultiBranch\Application\Handlers\AllocateChronologicalBranchDocumentNumberHandler;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;

require_once __DIR__.'/MultiBranchSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mbSetUp($this);
    $this->milan = mbBranch($this->tenant, 'MI', ['rea_office_province' => 'MI', 'rea_local_unit_number' => '1']);
    $this->rome = mbBranch($this->tenant, 'RM', ['rea_office_province' => 'RM', 'rea_local_unit_number' => '2']);
    $this->milanSequence = mbSequence($this->tenant, $this->milan);
    $this->romeSequence = mbSequence($this->tenant, $this->rome);
    $this->handler = app(AllocateChronologicalBranchDocumentNumberHandler::class);
});

/** Allocates the next number of a sequence through the handler. */
function mbAllocate(SectionalDocumentSequence $sequence, string $date): array
{
    return app(AllocateChronologicalBranchDocumentNumberHandler::class)->handle(new AllocateChronologicalBranchDocumentNumberCommand(documentDate: $date, sequenceId: (string) $sequence->id))->toArray();
}

test('the numbers of a sectional register are progressive and rendered from the prefix pattern', function (): void {
    expect(mbAllocate($this->milanSequence, '2026-01-10')['formatted_number'])->toBe('2026/MI/0001')
        ->and(mbAllocate($this->milanSequence, '2026-01-11')['formatted_number'])->toBe('2026/MI/0002');

    $sequence = $this->milanSequence->fresh();

    expect($sequence->current_last_number)->toBe(2)
        ->and($sequence->last_issued_document_date->format('Y-m-d'))->toBe('2026-01-11');
});

test('a document dated before the last one of the same register is refused with a conflict', function (): void {
    $this->milanSequence->update(['current_last_number' => 54, 'last_issued_document_date' => '2026-05-20']);

    expect(fn () => mbAllocate($this->milanSequence, '2026-05-19'))->toThrow(function (MultiBranchRuleViolation $violation): void {
        expect($violation->errorCode())->toBe('chronological_order_violated')
            ->and($violation->httpStatus())->toBe(409)
            ->and($violation->context()['last_number'])->toBe('2026/MI/0054');
    });

    // The refused attempt did not consume a number.
    expect($this->milanSequence->fresh()->current_last_number)->toBe(54);
});

test('the same date as the last document is allowed', function (): void {
    $this->milanSequence->update(['current_last_number' => 54, 'last_issued_document_date' => '2026-05-20']);

    expect(mbAllocate($this->milanSequence, '2026-05-20')['formatted_number'])->toBe('2026/MI/0055');
});

test('another branch keeps its own numbering and its own chronology', function (): void {
    $this->milanSequence->update(['current_last_number' => 54, 'last_issued_document_date' => '2026-05-20']);
    $this->romeSequence->update(['current_last_number' => 11, 'last_issued_document_date' => '2026-02-01']);

    // Rome may still issue a document dated before the last one of Milan.
    expect(mbAllocate($this->romeSequence, '2026-03-01')['formatted_number'])->toBe('2026/RM/0012')
        ->and(mbAllocate($this->milanSequence, '2026-05-21')['formatted_number'])->toBe('2026/MI/0055');
});

test('without the strict chronological lock an earlier date is accepted and the last date is kept', function (): void {
    $this->milanSequence->update(['strict_chronological_lock' => false, 'current_last_number' => 3, 'last_issued_document_date' => '2026-05-20']);

    expect(mbAllocate($this->milanSequence, '2026-05-01')['formatted_number'])->toBe('2026/MI/0004')
        ->and($this->milanSequence->fresh()->last_issued_document_date->format('Y-m-d'))->toBe('2026-05-20');
});

test('a date outside the fiscal year of the sequence is refused', function (): void {
    expect(fn () => mbAllocate($this->milanSequence, '2027-01-02'))->toThrow(MultiBranchRuleViolation::class);
});

test('fifty allocations leave no gap and no duplicate', function (): void {
    $numbers = [];

    for ($day = 1; $day <= 50; $day++) {
        $numbers[] = mbAllocate($this->milanSequence, '2026-03-'.str_pad((string) min($day, 28), 2, '0', STR_PAD_LEFT))['number'];
    }

    expect($numbers)->toBe(range(1, 50))
        ->and($this->milanSequence->fresh()->current_last_number)->toBe(50);
});

test('the sequence can be found by branch, document type and year, with the activity code in the pattern', function (): void {
    $activity = mbActivity($this->tenant, 'ATT-B');
    mbSequence($this->tenant, $this->milan, [
        'document_type' => 'InternalTransferInvoice_Art36',
        'prefix_pattern' => '{{Year}}/{{ActivityCode}}/{{BranchCode}}/',
        'separate_vat_activity_art36_id' => $activity->id,
        'sdi_series_code' => 'MI-TD27',
    ]);

    $number = $this->handler->handle(new AllocateChronologicalBranchDocumentNumberCommand(
        documentDate: '2026-04-02',
        branchId: (string) $this->milan->id,
        documentType: 'InternalTransferInvoice_Art36',
        fiscalYear: 2026,
        activityId: (string) $activity->id,
    ));

    expect($number->formattedNumber)->toBe('2026/ATT-B/MI/0001')
        ->and($number->documentTypeCode)->toBe('TD27')
        ->and($number->sdiSeriesCode)->toBe('MI-TD27')
        ->and($number->activityCode)->toBe('ATT-B');
});

test('an unknown sequence and an inactive branch are refused', function (): void {
    expect(fn () => $this->handler->handle(new AllocateChronologicalBranchDocumentNumberCommand(documentDate: '2026-04-02', branchId: (string) $this->milan->id, documentType: 'PosReceipt', fiscalYear: 2026)))
        ->toThrow(MultiBranchRuleViolation::class);

    $this->rome->update(['is_active' => false]);

    expect(fn () => mbAllocate($this->romeSequence, '2026-04-02'))->toThrow(MultiBranchRuleViolation::class);
});

test('the allocation endpoint answers 201 with the number and 409 for a date out of order', function (): void {
    $this->postJson(MB_API.'/sequences/allocate', ['sequence_id' => (string) $this->milanSequence->id, 'document_date' => '2026-06-10'])
        ->assertCreated()
        ->assertJsonPath('data.formatted_number', '2026/MI/0001')
        ->assertJsonPath('data.document_type_code', 'TD01')
        ->assertJsonPath('data.sdi_series_code', 'MI');

    $this->postJson(MB_API.'/sequences/allocate', ['sequence_id' => (string) $this->milanSequence->id, 'document_date' => '2026-06-09'])
        ->assertStatus(409)
        ->assertJsonPath('code', 'chronological_order_violated');
});
