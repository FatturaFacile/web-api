<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Database\Seeders\SupplierMasterReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\Procurement\Contracts\SupplierEligibilityGuardInterface;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Models\SupplierProfile;
use Modules\SupplierMaster\Services\OnboardingService;
use Modules\SupplierMaster\Services\SupplierMasterGuard;

require_once dirname(__DIR__).'/Procurement/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

const SM_BASE = '/api/v1/procurement/supplier-master';

beforeEach(function (): void {
    $this->tenant = procTenant('Qualifica Fornitori');
    $this->admin = procMember($this->tenant, 'admin');
    procActAs($this->admin, $this->tenant);
    Cache::flush();
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function itProfile(array $overrides = []): array
{
    return [
        'country_code' => 'IT',
        'legal_name' => 'Alfa Forniture S.r.l.',
        'supplier_type' => 'goods',
        'partita_iva' => '12345678903',
        'codice_fiscale' => '12345678903',
        'sdi_code' => 'abcdefg',
        'pec_email' => 'alfa@pec.example.com',
        'regime_fiscale' => 'RF01',
        'split_payment' => true,
        'iban' => 'IT60X0542811101000000123456',
        'currency' => 'EUR',
        ...$overrides,
    ];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function chProfile(array $overrides = []): array
{
    return [
        'country_code' => 'CH',
        'legal_name' => 'Beta Metall AG',
        'supplier_type' => 'services',
        'uid_number' => 'che-123.456.788 mwst',
        'ch_vat_liable' => true,
        'ch_vat_rate' => 8.1,
        'suva_status' => 'insured',
        'avs_status' => 'registered',
        'iban' => 'CH4431999123000889012',
        'qr_reference_type' => 'QRR',
        'currency' => 'CHF',
        ...$overrides,
    ];
}

function smSupplier(): string
{
    return procSupplier('Fornitore Qualifica');
}

test('the Italian master data is validated, normalised and kept in step with the supplier', function (): void {
    $id = smSupplier();

    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile())->assertOk()
        ->assertJsonPath('data.profile.partita_iva', '12345678903')
        ->assertJsonPath('data.profile.sdi_code', 'ABCDEFG')
        ->assertJsonPath('data.profile.split_payment', true)
        ->assertJsonPath('data.vat_number', 'IT12345678903')
        ->assertJsonPath('data.currency', 'EUR');

    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile(['partita_iva' => '12345678904']))
        ->assertUnprocessable()->assertJsonPath('errors.partita_iva.0', 'supplier_master.validation.partita_iva_invalid');
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile(['codice_fiscale' => 'RSSMRA85T10A562X']))
        ->assertUnprocessable()->assertJsonValidationErrors('codice_fiscale');
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile(['sdi_code' => 'TOOLONG99']))->assertUnprocessable()->assertJsonValidationErrors('sdi_code');
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile(['withholding_enabled' => true]))
        ->assertUnprocessable()->assertJsonValidationErrors(['withholding_rate', 'withholding_reason_code']);
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile(['withholding_enabled' => true, 'withholding_rate' => 20, 'withholding_taxable_base_percent' => 100, 'withholding_reason_code' => 'A']))
        ->assertOk()->assertJsonPath('data.profile.withholding_reason_code', 'A');
});

test('the Swiss master data keeps the UID with its suffix and detects the QR-IBAN and its reference type', function (): void {
    $id = smSupplier();

    $this->putJson(SM_BASE."/suppliers/{$id}/profile", chProfile())->assertOk()
        ->assertJsonPath('data.profile.uid_number', 'CHE-123.456.788')
        ->assertJsonPath('data.profile.uid_vat_suffix', 'MWST')
        ->assertJsonPath('data.profile.is_qr_iban', true)
        ->assertJsonPath('data.profile.clearing_number', '31999')
        ->assertJsonPath('data.vat_number', 'CHE-123.456.788 MWST');

    $this->putJson(SM_BASE."/suppliers/{$id}/profile", chProfile(['qr_reference_type' => 'SCOR']))
        ->assertUnprocessable()->assertJsonPath('errors.qr_reference_type.0', 'supplier_master.validation.qr_reference_mismatch');
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", chProfile(['iban' => 'CH9300762011623852957', 'qr_reference_type' => 'QRR']))
        ->assertUnprocessable()->assertJsonValidationErrors('qr_reference_type');
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", chProfile(['uid_number' => 'CHE-123.456.789']))
        ->assertUnprocessable()->assertJsonPath('errors.uid_number.0', 'supplier_master.validation.uid_invalid');
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", chProfile(['uid_number' => null]))->assertUnprocessable()->assertJsonValidationErrors('uid_number');
});

test('addresses, contacts and the qualification status are saved with the profile', function (): void {
    $id = smSupplier();

    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile([
        'qualification_status' => 'pending_review',
        'addresses' => [['address_type' => 'headquarters', 'street' => 'Via Roma 1', 'postal_code' => '22100', 'city' => 'Como', 'province' => 'CO', 'country_code' => 'IT', 'is_primary' => true]],
        'contacts' => [['contact_type' => 'accounting', 'name' => 'Anna Conti', 'email' => 'anna@example.com', 'is_primary' => true]],
    ]))->assertOk()
        ->assertJsonPath('data.master_status', 'pending_review')
        ->assertJsonPath('data.addresses.0.city', 'Como')
        ->assertJsonPath('data.contacts.0.contact_type', 'accounting');

    expect(Supplier::query()->findOrFail($id)->qualification_status)->toBe('in_qualification');

    // Replacing the lists removes the rows that are no longer sent.
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile(['addresses' => [], 'contacts' => []]))->assertOk()->assertJsonCount(0, 'data.addresses');
    expect(SupplierProfile::query()->where('supplier_id', $id)->count())->toBe(1);
});

test('the live identifier check normalises the value and tells a QR-IBAN', function (): void {
    $this->postJson(SM_BASE.'/validate-identifier', ['type' => 'iban', 'value' => 'ch44 3199 9123 0008 8901 2'])->assertOk()
        ->assertJsonPath('data.valid', true)->assertJsonPath('data.is_qr_iban', true);
    $this->postJson(SM_BASE.'/validate-identifier', ['type' => 'uid', 'value' => 'CHE-123.456.789'])->assertOk()
        ->assertJsonPath('data.valid', false)->assertJsonPath('data.message_key', 'supplier_master.validation.uid_invalid');
    $this->postJson(SM_BASE.'/validate-identifier', ['type' => 'partita_iva', 'value' => 'IT12345678903'])->assertOk()->assertJsonPath('data.normalized', '12345678903');
    $this->postJson(SM_BASE.'/validate-identifier', ['type' => 'bogus', 'value' => 'x'])->assertUnprocessable();
});

test('VIES validates a VAT number and stores the answer on the master data, with the formal check as the fallback', function (): void {
    $id = smSupplier();
    $this->putJson(SM_BASE."/suppliers/{$id}/profile", itProfile())->assertOk();

    Http::fake(['*vies*' => Http::response(['isValid' => true, 'name' => 'ALFA FORNITURE SRL', 'address' => 'VIA ROMA 1 COMO', 'userError' => 'VALID'])]);

    $this->postJson(SM_BASE.'/lookups/vies', ['country_code' => 'IT', 'vat_number' => 'IT12345678903', 'supplier_id' => $id])->assertOk()
        ->assertJsonPath('data.status', 'ok')->assertJsonPath('data.valid', true)->assertJsonPath('data.name', 'ALFA FORNITURE SRL');
    expect(SupplierProfile::query()->where('supplier_id', $id)->first()->vies_verified_at)->not->toBeNull();

    $this->postJson(SM_BASE.'/lookups/vies', ['country_code' => 'IT', 'vat_number' => '12345678904'])->assertOk()
        ->assertJsonPath('data.status', 'invalid_format')->assertJsonPath('data.formal_valid', false);

    Cache::flush();
    Http::fake(['*vies*' => Http::response('down', 503)]);
    $this->postJson(SM_BASE.'/lookups/vies', ['country_code' => 'IT', 'vat_number' => '12345678903'])->assertOk()
        ->assertJsonPath('data.status', 'unavailable')->assertJsonPath('data.formal_valid', true)->assertJsonPath('data.valid', null);
});

test('Zefix returns the legal seat and form of a UID and degrades to the formal check without credentials', function (): void {
    $this->postJson(SM_BASE.'/lookups/zefix', ['uid' => 'CHE-123.456.788'])->assertOk()
        ->assertJsonPath('data.status', 'unavailable')->assertJsonPath('data.formal_valid', true);
    $this->postJson(SM_BASE.'/lookups/zefix', ['uid' => 'CHE-123.456.789'])->assertOk()->assertJsonPath('data.status', 'invalid_uid');

    config(['supplier_master.lookups.zefix.username' => 'user', 'supplier_master.lookups.zefix.password' => 'secret']);
    Http::fake(['*zefix*' => Http::response([[
        'name' => 'Beta Metall AG', 'uid' => 'CHE123456788', 'legalSeat' => 'Lugano', 'status' => 'ACTIVE',
        'legalForm' => ['name' => ['it' => 'Società anonima']],
    ]])]);

    $this->postJson(SM_BASE.'/lookups/zefix', ['uid' => 'CHE-123.456.788'])->assertOk()
        ->assertJsonPath('data.status', 'ok')
        ->assertJsonPath('data.company.legal_seat', 'Lugano')
        ->assertJsonPath('data.company.legal_form', 'Società anonima')
        ->assertJsonPath('data.company.uid', 'CHE-123.456.788')
        ->assertJsonPath('data.company.active', true);

    Http::assertSentCount(1);
    $this->postJson(SM_BASE.'/lookups/zefix', ['uid' => 'CHE-123.456.788'])->assertOk(); // cached
    Http::assertSentCount(1);

    $this->postJson(SM_BASE.'/lookups/zefix', [])->assertUnprocessable();
});

test('the registry filters by country, status, tier, certificates and block flag and the export carries the audit trail', function (): void {
    $it = smSupplier();
    $ch = smSupplier();
    $this->putJson(SM_BASE."/suppliers/{$it}/profile", itProfile())->assertOk();
    $this->putJson(SM_BASE."/suppliers/{$ch}/profile", chProfile())->assertOk();
    Supplier::query()->whereKey($ch)->update(['rating' => 'A', 'rating_score' => 93]);

    $this->getJson(SM_BASE.'/suppliers?country=CH')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $ch)->assertJsonPath('data.0.country_code', 'CH');
    $this->getJson(SM_BASE.'/suppliers?rating_tier=A')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.rating_tier', 'A');
    $this->getJson(SM_BASE.'/suppliers?qualification_status=qualified')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(SM_BASE.'/suppliers?qualification_status=blacklisted')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SM_BASE.'/suppliers?sort=rating_score&direction=desc&per_page=1')->assertOk()->assertJsonPath('meta.total', 2)->assertJsonCount(1, 'data');
    $this->getJson(SM_BASE.'/suppliers?country=FR')->assertUnprocessable();

    $this->postJson(SM_BASE."/suppliers/{$it}/certifications", ['document_type' => 'durc', 'certificate_number' => 'D-1', 'expires_at' => now()->subDay()->toDateString()])->assertCreated();
    $this->getJson(SM_BASE.'/suppliers?certification=expired')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $it)->assertJsonPath('data.0.expired_certifications', 1);

    $csv = $this->get(SM_BASE.'/export?format=csv&country=IT')->assertOk();
    expect($csv->headers->get('Content-Disposition'))->toContain('supplier-registry-')
        ->and($csv->getContent())->toContain('admin')
        ->and($csv->getContent())->toContain('""country"":""IT""')
        ->and($csv->getContent())->toContain('12345678903')
        ->and($csv->getContent())->not->toContain('CHE-123.456.788');

    $this->get(SM_BASE.'/export?format=xlsx')->assertOk()->assertHeader('Content-Type', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
    $this->get(SM_BASE.'/export?format=pdf')->assertOk()->assertHeader('Content-Type', 'application/pdf');
    $this->get(SM_BASE.'/export?format=docx')->assertUnprocessable();
});

test('the supplier master reference questionnaire is global and idempotent', function (): void {
    $this->seed(SupplierMasterReferenceSeeder::class);
    $this->seed(SupplierMasterReferenceSeeder::class);

    $questionnaire = app(OnboardingService::class)->activeQuestionnaire();

    expect($questionnaire->tenant_id)->toBeNull()
        ->and($questionnaire->questions)->toHaveCount(count(SupplierMasterReferenceSeeder::questions()))
        ->and($questionnaire->questions->pluck('pillar.value')->unique()->sort()->values()->all())->toBe(['C', 'E', 'G', 'S']);
});

test('the supplier master guard is the bound eligibility guard of procurement', function (): void {
    expect(app(SupplierEligibilityGuardInterface::class))
        ->toBeInstanceOf(SupplierMasterGuard::class);
});
