<?php

declare(strict_types=1);

use App\Models\DocumentSequence;
use App\Services\Sales\DocumentNumberingService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    $this->other = complianceTenant('Beta');
});

test('a series is opened with its prefix, width and first number, and previews the next document number', function (): void {
    actingAsMember($this->tenant);

    $created = $this->postJson('/api/v1/invoicing/numbering-series', [
        'document_type' => 'invoice', 'fiscal_year' => 2027, 'prefix' => 'FT/A-', 'padding' => 5, 'next_number' => 10,
    ])->assertCreated()->json('data');

    expect($created['prefix'])->toBe('FT/A-')
        ->and($created['padding'])->toBe(5)
        ->and($created['last_number'])->toBe(9)
        ->and($created['next_number'])->toBe(10)
        ->and($created['next_document_number'])->toBe('FT/A-2027-00010')
        ->and($created['in_use'])->toBeTrue();
});

test('a series without choices gets the default prefix, width 4 and starts at 1', function (): void {
    actingAsMember($this->tenant);

    $created = $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'credit_note', 'fiscal_year' => 2027])->assertCreated()->json('data');

    expect($created['prefix'])->toBe('CN-')->and($created['padding'])->toBe(4)->and($created['next_document_number'])->toBe('CN-2027-0001')->and($created['in_use'])->toBeFalse();
});

test('the numbering service issues the next numbers of the series that was opened', function (): void {
    actingAsMember($this->tenant);
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027, 'prefix' => 'FT/B-', 'next_number' => 41])->assertCreated();

    $service = app(DocumentNumberingService::class);
    $first = app(TenantContext::class)->runWithTenant($this->tenant, fn (): array => $service->next('invoice', 2027));
    $second = app(TenantContext::class)->runWithTenant($this->tenant, fn (): array => $service->next('invoice', 2027));

    expect($first['number'])->toBe('FT/B-2027-0041')->and($second['number'])->toBe('FT/B-2027-0042');
});

test('there is one series per document type and fiscal year', function (): void {
    actingAsMember($this->tenant);
    $payload = ['document_type' => 'invoice', 'fiscal_year' => 2027];

    $this->postJson('/api/v1/invoicing/numbering-series', $payload)->assertCreated();
    $this->postJson('/api/v1/invoicing/numbering-series', $payload)->assertUnprocessable()->assertJsonValidationErrors(['document_type']);
    $this->postJson('/api/v1/invoicing/numbering-series', [...$payload, 'fiscal_year' => 2028])->assertCreated();
});

test('invalid series are refused', function (): void {
    actingAsMember($this->tenant);

    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'nope', 'fiscal_year' => 1999, 'prefix' => 'bad prefix!', 'padding' => 0, 'next_number' => 0])
        ->assertUnprocessable()->assertJsonValidationErrors(['document_type', 'fiscal_year', 'prefix', 'padding', 'next_number']);
});

test('the series are listed newest year first and can be filtered', function (): void {
    actingAsMember($this->tenant);
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2026])->assertCreated();
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027])->assertCreated();
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'proforma', 'fiscal_year' => 2027])->assertCreated();

    $all = $this->getJson('/api/v1/invoicing/numbering-series')->assertOk()->json('data');
    expect(collect($all)->map(fn (array $s): string => $s['fiscal_year'].$s['document_type'])->all())->toBe(['2027invoice', '2027proforma', '2026invoice']);

    expect($this->getJson('/api/v1/invoicing/numbering-series?document_type=proforma')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/invoicing/numbering-series?fiscal_year=2026')->json('data'))->toHaveCount(1);
});

test('an unused series can change its prefix, width and next number', function (): void {
    actingAsMember($this->tenant);
    $id = $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027])->json('data.id');

    $updated = $this->putJson("/api/v1/invoicing/numbering-series/{$id}", ['prefix' => 'FT-', 'padding' => 6, 'next_number' => 100])->assertOk()->json('data');

    expect($updated['next_document_number'])->toBe('FT-2027-000100');
});

test('a series that issued numbers keeps its prefix and next number, and its width can only grow', function (): void {
    actingAsMember($this->tenant);
    $id = $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027])->json('data.id');
    DocumentSequence::query()->whereKey($id)->update(['last_number' => 7]);

    $this->putJson("/api/v1/invoicing/numbering-series/{$id}", ['prefix' => 'XX-'])->assertUnprocessable()->assertJsonValidationErrors(['prefix']);
    $this->putJson("/api/v1/invoicing/numbering-series/{$id}", ['next_number' => 50])->assertUnprocessable()->assertJsonValidationErrors(['next_number']);
    $this->putJson("/api/v1/invoicing/numbering-series/{$id}", ['padding' => 2])->assertUnprocessable()->assertJsonValidationErrors(['padding']);

    $this->putJson("/api/v1/invoicing/numbering-series/{$id}", ['padding' => 6, 'next_number' => 8, 'prefix' => 'INV-'])->assertOk()
        ->assertJsonPath('data.next_document_number', 'INV-2027-000008');
});

test('the document types are listed with their default prefix', function (): void {
    actingAsMember($this->tenant);

    $types = collect($this->getJson('/api/v1/invoicing/numbering-series/document-types')->assertOk()->json('data'));

    expect($types->firstWhere('document_type', 'invoice')['default_prefix'])->toBe('INV-')
        ->and($types->firstWhere('document_type', 'proforma')['default_prefix'])->toBe('PF-')
        ->and($types->firstWhere('document_type', 'self_invoice')['default_prefix'])->toBe('AF-');
});

test('a tenant never sees or changes the series of another tenant', function (): void {
    actingAsMember($this->other);
    $foreign = $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027, 'prefix' => 'BETA-'])->json('data.id');

    actingAsMember($this->tenant);
    expect($this->getJson('/api/v1/invoicing/numbering-series')->json('data'))->toBe([]);
    $this->putJson("/api/v1/invoicing/numbering-series/{$foreign}", ['padding' => 8])->assertNotFound();
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027])->assertCreated();
});

test('everyone reads the series but only owners, admins and accountants change them', function (): void {
    actingAsMember($this->tenant, 'sales');

    $this->getJson('/api/v1/invoicing/numbering-series')->assertOk();
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027])->assertForbidden();

    actingAsMember($this->tenant, 'accountant');
    $this->postJson('/api/v1/invoicing/numbering-series', ['document_type' => 'invoice', 'fiscal_year' => 2027])->assertCreated();
});
