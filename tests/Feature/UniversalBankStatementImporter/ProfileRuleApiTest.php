<?php

declare(strict_types=1);

use Database\Seeders\BankStatementImportPresetSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

/*
 * Profiles (system presets and company profiles), the rule CRUD, the live regex tester and the profile exchange format.
 */

uses(RefreshDatabase::class);

beforeEach(function (): void {
    treasurySetUp($this);
    (new BankStatementImportPresetSeeder)->run();
});

function profilePayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'MY_CSV', 'name' => 'My bank CSV', 'provider_type' => 'bank', 'file_format' => 'csv',
        'parser_config' => ['delimiter' => ';', 'date_format' => 'dd.MM.yyyy', 'column_mappings' => ['booking_date' => 'Datum', 'amount' => 'Betrag', 'description' => 'Text']],
    ], $overrides);
}

test('the ten system presets are visible, read only and cloneable into the company', function (): void {
    $index = $this->getJson('/api/v1/treasury/bank-import-profiles')->assertOk();
    $codes = collect($index->json('data'))->pluck('code');

    expect($codes)->toContain('VISECA', 'CORNERCARD', 'SWISSCARD', 'TWINT_ACQUIRING', 'NEXI', 'AMERICAN_EXPRESS', 'PAYPAL', 'STRIPE', 'WISE_BUSINESS', 'REVOLUT_BUSINESS');

    $presetId = collect($index->json('data'))->firstWhere('code', 'STRIPE')['id'];

    $this->putJson('/api/v1/treasury/bank-import-profiles/'.$presetId, ['name' => 'Hacked'])->assertForbidden();
    $this->deleteJson('/api/v1/treasury/bank-import-profiles/'.$presetId)->assertForbidden();

    $copy = $this->postJson('/api/v1/treasury/bank-import-profiles/'.$presetId.'/clone', ['name' => 'Stripe EU'])->assertCreated();

    $copy->assertJsonPath('data.name', 'Stripe EU')->assertJsonPath('data.is_system_preset', false);
    expect(BankImportProfile::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);
});

test('a company profile is created, changed and deleted, with a unique code', function (): void {
    $id = $this->postJson('/api/v1/treasury/bank-import-profiles', profilePayload())->assertCreated()->assertJsonPath('data.code', 'MY_CSV')->json('data.id');

    $this->postJson('/api/v1/treasury/bank-import-profiles', profilePayload())->assertStatus(422)->assertJsonPath('code', 'profile_code_taken');
    $this->postJson('/api/v1/treasury/bank-import-profiles', profilePayload(['code' => 'X', 'file_format' => 'nope']))->assertStatus(422);

    $this->putJson('/api/v1/treasury/bank-import-profiles/'.$id, ['name' => 'Renamed'])->assertOk()->assertJsonPath('data.name', 'Renamed');
    $this->deleteJson('/api/v1/treasury/bank-import-profiles/'.$id)->assertOk();
    $this->getJson('/api/v1/treasury/bank-import-profiles/'.$id)->assertNotFound();
});

test('a profile with its rules is exported and imported again under a free code', function (): void {
    $id = $this->postJson('/api/v1/treasury/bank-import-profiles', profilePayload())->assertCreated()->json('data.id');
    $this->postJson('/api/v1/treasury/bank-regex-rules', [
        'bank_import_profile_id' => $id, 'name' => 'Invoice', 'match_field' => 'description', 'pattern' => 'INV-(?<ref>\d+)', 'action_type' => 'extract_invoice_ref', 'extraction_group' => 'ref',
    ])->assertCreated();

    $document = $this->getJson('/api/v1/treasury/bank-import-profiles/'.$id.'/export')->assertOk()->assertJsonPath('data.version', 1)->assertJsonCount(1, 'data.rules')->json('data');

    $imported = $this->postJson('/api/v1/treasury/bank-import-profiles/import', $document)->assertCreated();

    expect($imported->json('data.code'))->not->toBe('MY_CSV')
        ->and($imported->json('data.rules_count'))->toBe(1);
});

test('rules are created, validated, reordered and deleted, and a dangerous pattern is refused', function (): void {
    $payload = ['name' => 'Fees', 'match_field' => 'description', 'pattern' => 'fee', 'action_type' => 'extract_bank_fee'];

    $first = $this->postJson('/api/v1/treasury/bank-regex-rules', $payload + ['priority' => 5])->assertCreated()->json('data.id');
    $second = $this->postJson('/api/v1/treasury/bank-regex-rules', ['name' => 'Second'] + $payload + ['priority' => 6])->assertCreated()->json('data.id');

    $this->postJson('/api/v1/treasury/bank-regex-rules', ['pattern' => '(unclosed'] + $payload)->assertStatus(422);
    $this->postJson('/api/v1/treasury/bank-regex-rules', ['match_field' => 'nope'] + $payload)->assertStatus(422);

    $this->postJson('/api/v1/treasury/bank-regex-rules/reorder', ['ids' => [$second, $first]])->assertOk();
    $this->putJson('/api/v1/treasury/bank-regex-rules/'.$first, ['is_active' => false])->assertOk()->assertJsonPath('data.is_active', false);
    $this->deleteJson('/api/v1/treasury/bank-regex-rules/'.$second)->assertOk();

    expect(collect($this->getJson('/api/v1/treasury/bank-regex-rules')->json('data'))->pluck('id'))->toContain($first)->not->toContain($second);
});

test('the live tester reports matches, groups and extracted references on sample lines without saving anything', function (): void {
    $response = $this->postJson('/api/v1/treasury/bank-regex-rules/test', [
        'rule' => ['match_field' => 'description', 'pattern' => 'INV-(?<ref>\d+)', 'action_type' => 'extract_invoice_ref', 'extraction_group' => 'ref'],
        'samples' => [['index' => 0, 'description' => 'Payment invoice INV-77 thanks'], ['index' => 1, 'description' => 'Coffee']],
    ])->assertOk();

    $results = $response->json('data.results') ?? $response->json('data');

    expect(json_encode($results))->toContain('INV-77')->and(json_encode($results))->toContain('77');
    $this->getJson('/api/v1/treasury/bank-regex-rules')->assertOk()->assertJsonCount(0, 'data');

    $this->postJson('/api/v1/treasury/bank-regex-rules/test', ['rule' => ['match_field' => 'description', 'pattern' => '(broken', 'action_type' => 'ignore_line'], 'samples' => [['description' => 'x']]])->assertOk()->assertJsonPath('data.valid', false)->assertJsonPath('data.results', []);
});

test('the meta endpoint lists the formats, enumerations and the reader options the wizard needs', function (): void {
    $this->getJson('/api/v1/treasury/bank-statements/meta')->assertOk()
        ->assertJsonStructure(['data' => ['provider_types', 'amount_modes', 'match_fields', 'action_types', 'posting_modes', 'statement_fields', 'encodings', 'delimiters', 'date_formats', 'number_formats']]);
});

test('profiles and rules of another company are not reachable', function (): void {
    $id = $this->postJson('/api/v1/treasury/bank-import-profiles', profilePayload())->assertCreated()->json('data.id');

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson('/api/v1/treasury/bank-import-profiles/'.$id)->assertNotFound();
    $this->putJson('/api/v1/treasury/bank-import-profiles/'.$id, ['name' => 'x'])->assertNotFound();
    expect(collect($this->getJson('/api/v1/treasury/bank-import-profiles')->json('data'))->pluck('id'))->not->toContain($id);
});
