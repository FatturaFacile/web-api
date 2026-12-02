<?php

declare(strict_types=1);

use Database\Seeders\BankStatementImportPresetSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use Modules\UniversalBankStatementImporter\Models\ImportedStatementLine;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

/*
 * End to end flow of the universal statement importer through the HTTP API: preview (nothing is stored), commit
 * (batch, lines, hand-off to the reconciliation of Mod 012), duplicates, balance and account checks, direct postings
 * and tenant isolation.
 */

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2026-02-10');
    treasurySetUp($this);
    (new BankStatementImportPresetSeeder)->run();
    $this->bank = treasuryBank($this->tenant, 'CH9300762011623852957', $this->accounts['1002'], ['currency' => 'CHF', 'opening_balance' => '1000.00', 'current_balance' => '1000.00']);
});

function importMt940(bool $withFee = false, string $closing = '2250,50'): string
{
    return ":20:STMT0001\n:25:CH9300762011623852957\n:28C:00001/001\n:60F:C260101CHF1000,00\n"
        .":61:2601020102D250,00NTRFNONREF//BANKREF1\n:86:?00Ueberweisung?20EREF+E2E123?21SVWZ+Rechnung 2026-001?32Mustermann AG\n"
        .":61:2601050105C1500,50NTRFINV55//BR2\n:86:SVWZ+Payment invoice INV-77 EREF+X1\n"
        .($withFee ? ":61:2601060106D12,50NCHGFEE1//BR3\n:86:Kontogebuehr Januar\n" : '')
        .":62F:C260131CHF{$closing}\n";
}

/**
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function importPayload(object $test, string $content, array $extra = [], string $name = 'stmt.sta'): array
{
    return array_merge(['file' => UploadedFile::fake()->createWithContent($name, $content), 'bank_account_id' => $test->bank->id], $extra);
}

test('the preview analyses the file and stores nothing', function (): void {
    $response = $this->post('/api/v1/treasury/bank-statements/preview', importPayload($this, importMt940()), ['Accept' => 'application/json']);

    $response->assertOk()
        ->assertJsonPath('data.batch.file_format', 'mt940')
        ->assertJsonPath('data.batch.account_matches', true)
        ->assertJsonPath('data.balance.status', 'verified')
        ->assertJsonPath('data.balance.verified', true)
        ->assertJsonPath('data.totals.all', 2)
        ->assertJsonPath('data.totals.importable', 2)
        ->assertJsonPath('data.lines.0.amount', '-250.0000')
        ->assertJsonPath('data.lines.1.extracted_invoice_ref', 'INV-77');

    expect(BankStatementImportBatch::withoutGlobalScopes()->count())->toBe(0)
        ->and(ImportedStatementLine::withoutGlobalScopes()->count())->toBe(0);
});

test('the commit stores the batch and the lines and hands them to the reconciliation', function (): void {
    $response = $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, importMt940()), ['Accept' => 'application/json']);

    $response->assertCreated()
        ->assertJsonPath('data.status', 'imported')
        ->assertJsonPath('data.balance_verified', true)
        ->assertJsonPath('data.imported_lines_count', 2)
        ->assertJsonPath('data.duplicate_lines_count', 0);

    $lines = ImportedStatementLine::withoutGlobalScopes()->where('batch_id', $response->json('data.id'))->orderBy('line_number')->get();

    expect($lines)->toHaveCount(2)
        ->and($lines[0]->reconciliation_ref_id)->not->toBeNull()
        ->and($lines[1]->reconciliation_ref_id)->not->toBeNull()
        ->and($lines[1]->extracted_invoice_ref)->toBe('INV-77');

    $this->getJson('/api/v1/treasury/bank-import-batches/'.$response->json('data.id').'/lines')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/treasury/bank-import-batches')->assertOk()->assertJsonCount(1, 'data');
});

test('the same file imported twice is refused because every line is a duplicate', function (): void {
    $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, importMt940()), ['Accept' => 'application/json'])->assertCreated();

    $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, importMt940()), ['Accept' => 'application/json'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'all_lines_duplicate');

    expect(ImportedStatementLine::withoutGlobalScopes()->count())->toBe(2);
});

test('an overlapping file flags the lines already imported and stores only the new ones', function (): void {
    $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, importMt940()), ['Accept' => 'application/json'])->assertCreated();

    $overlap = importMt940(true, '2238,00');
    $preview = $this->post('/api/v1/treasury/bank-statements/preview', importPayload($this, $overlap), ['Accept' => 'application/json']);

    $preview->assertOk()
        ->assertJsonPath('data.totals.duplicates', 2)
        ->assertJsonPath('data.lines.0.is_duplicate', true)
        ->assertJsonPath('data.lines.2.is_duplicate', false);

    $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, $overlap), ['Accept' => 'application/json'])
        ->assertCreated()
        ->assertJsonPath('data.imported_lines_count', 1)
        ->assertJsonPath('data.duplicate_lines_count', 2);

    expect(ImportedStatementLine::withoutGlobalScopes()->count())->toBe(3);
});

test('a closing balance that does not match the lines blocks the commit unless the user accepts the discrepancy', function (): void {
    $wrong = importMt940(false, '2999,00');

    $this->post('/api/v1/treasury/bank-statements/preview', importPayload($this, $wrong), ['Accept' => 'application/json'])
        ->assertOk()
        ->assertJsonPath('data.balance.status', 'mismatch')
        ->assertJsonPath('data.balance.verified', false);

    $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, $wrong), ['Accept' => 'application/json'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'balance_mismatch');

    $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, $wrong, ['allow_balance_discrepancy' => '1']), ['Accept' => 'application/json'])
        ->assertCreated()
        ->assertJsonPath('data.balance_verified', false);
});

test('a statement of another account is refused unless the user accepts it', function (): void {
    $other = treasuryBank($this->tenant, 'IT60X0542811101000000123456', $this->accounts['1001']);
    $payload = importPayload($this, importMt940());
    $payload['bank_account_id'] = $other->id;

    $this->post('/api/v1/treasury/bank-statements/preview', $payload, ['Accept' => 'application/json'])
        ->assertOk()
        ->assertJsonPath('data.batch.account_matches', false);

    $this->post('/api/v1/treasury/bank-statements/commit', $payload, ['Accept' => 'application/json'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'account_mismatch');
});

test('a rule with a ledger account posts the matching lines directly and the learn endpoint remembers a choice', function (): void {
    $rule = $this->postJson('/api/v1/treasury/bank-regex-rules', [
        'name' => 'Account fees', 'match_field' => 'description', 'pattern' => 'Kontogebuehr', 'action_type' => 'direct_gl_posting',
        'target_gl_account_id' => $this->accounts['6220']->id, 'priority' => 10,
    ])->assertCreated()->json('data');

    $response = $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, importMt940(true, '2238,00')), ['Accept' => 'application/json']);
    $response->assertCreated();

    $fee = ImportedStatementLine::withoutGlobalScopes()->where('batch_id', $response->json('data.id'))->where('line_number', 3)->firstOrFail();

    expect($fee->posting_mode->value)->toBe('direct_gl')
        ->and($fee->matched_rule_id)->toBe($rule['id'])
        ->and($fee->target_gl_account_id)->toBe((string) $this->accounts['6220']->id)
        ->and($fee->reconciliation_status->value)->toBe('posted_direct');

    $first = ImportedStatementLine::withoutGlobalScopes()->where('batch_id', $response->json('data.id'))->where('line_number', 1)->firstOrFail();

    $learned = $this->postJson('/api/v1/treasury/bank-regex-rules/learn', [
        'line_id' => $first->id, 'posting_mode' => 'direct_gl', 'target_gl_account_id' => $this->accounts['6900']->id,
        'rule' => ['name' => 'Mustermann', 'match_field' => 'counterparty_name', 'pattern' => 'Mustermann', 'action_type' => 'direct_gl_posting', 'target_gl_account_id' => $this->accounts['6900']->id],
    ])->assertCreated();

    $learned->assertJsonPath('data.is_learned', true)->assertJsonPath('data.learned_from_count', 1);
});

test('the module is closed to non finance members and to the other company', function (): void {
    $batchId = $this->post('/api/v1/treasury/bank-statements/commit', importPayload($this, importMt940()), ['Accept' => 'application/json'])->assertCreated()->json('data.id');

    treasuryActor($this, 'sales');
    $this->getJson('/api/v1/treasury/bank-import-batches')->assertForbidden();
    $this->postJson('/api/v1/treasury/bank-regex-rules', ['name' => 'x', 'match_field' => 'description', 'pattern' => 'x', 'action_type' => 'ignore_line'])->assertForbidden();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson('/api/v1/treasury/bank-import-batches/'.$batchId)->assertNotFound();
    $this->getJson('/api/v1/treasury/bank-import-batches')->assertOk()->assertJsonCount(0, 'data');
});
