<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Request as HttpRequest;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Http;
use Modules\PublicAdministration\Application\Services\IpaRegistry;
use Modules\PublicAdministration\Application\Services\IpaRegistryImporter;
use Modules\PublicAdministration\Domain\Enums\IpaLookupStatus;
use Modules\PublicAdministration\Models\IpaOffice;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * The record the IPA open data service answers for an office (the columns of its datastore).
 *
 * @param  array<string, string>  $overrides
 * @return array<string, string>
 */
function paxIpaRecord(array $overrides = []): array
{
    return array_merge([
        '_id' => '1', 'Cod_uni_ou' => 'UFABCD', 'Des_ou' => 'Servizio fatturazione', 'cod_amm' => 'c_h501', 'Des_amm' => 'ASL Roma 1',
        'Cf' => '02438750586', 'Comune' => 'Roma', 'Provincia' => 'RM', 'Mail1' => 'fatture@pec.aslroma1.it',
    ], $overrides);
}

function paxEnableRemote(): void
{
    config([
        'public_administration.ipa.remote_enabled' => true,
        'public_administration.ipa.resource_id' => 'resource-1',
        'public_administration.ipa.base_url' => 'https://ipa.example.test/api/3/action',
    ]);
}

// ------------------------------------------------------------ The lookup of the registry

it('verifies an office of the local registry', function (): void {
    Http::fake();
    paxOffice();

    $result = app(IpaRegistry::class)->lookup('ufabcd');

    expect($result->status)->toBe(IpaLookupStatus::Verified)
        ->and($result->isVerified())->toBeTrue()
        ->and($result->source)->toBe('local')
        ->and($result->office?->office_code)->toBe('UFABCD');
    Http::assertNothingSent();
});

it('tells an office that is not active from one that is not listed', function (): void {
    paxOffice(['office_code' => 'UFOLD1', 'status' => 'inactive']);
    paxOffice(['office_code' => 'UFOFF1', 'e_invoicing_active' => false]);
    $registry = app(IpaRegistry::class);

    expect($registry->lookup('UFOLD1')->status)->toBe(IpaLookupStatus::Inactive)
        ->and($registry->lookup('UFOFF1')->status)->toBe(IpaLookupStatus::Inactive)
        ->and($registry->lookup('NOPE12')->status)->toBe(IpaLookupStatus::NotFound)
        ->and($registry->lookup('NOPE12')->source)->toBe('local');
});

it('cannot verify anything while the registry was never loaded', function (): void {
    $result = app(IpaRegistry::class)->lookup('UFABCD');

    expect($result->status)->toBe(IpaLookupStatus::Unavailable)->and($result->reason)->toBe('empty_registry')->and($result->office)->toBeNull();
});

it('refuses a code that is not formally an office code without asking anyone', function (): void {
    Http::fake();
    paxEnableRemote();

    $result = app(IpaRegistry::class)->lookup('ABC1234');

    expect($result->status)->toBe(IpaLookupStatus::NotFound)->and($result->reason)->toBe('format');
    Http::assertNothingSent();
});

it('asks the online registry for an office it does not know and keeps the answer in the cache of the company', function (): void {
    paxEnableRemote();
    Http::fake(['ipa.example.test/*' => Http::response(['result' => ['records' => [paxIpaRecord()]]])]);

    $result = app(IpaRegistry::class)->lookup('UFABCD');

    expect($result->status)->toBe(IpaLookupStatus::Verified)
        ->and($result->source)->toBe('remote')
        ->and($result->office?->administration_name)->toBe('ASL Roma 1');

    $cached = IpaOffice::query()->where('office_code', 'UFABCD')->firstOrFail();
    expect($cached->office_name)->toBe('Servizio fatturazione')
        ->and($cached->province)->toBe('RM')
        ->and($cached->source)->toBe('api')
        ->and($cached->tenant_id)->toBe($this->tenant->id)
        ->and($cached->synced_at)->not->toBeNull();

    Http::assertSent(fn (HttpRequest $request): bool => str_contains($request->url(), '/datastore_search')
        && $request['resource_id'] === 'resource-1'
        && $request['q'] === 'UFABCD');

    // The fresh cache answers the next lookup.
    expect(app(IpaRegistry::class)->lookup('UFABCD')->source)->toBe('local');
    Http::assertSentCount(1);
});

it('asks the online registry again when the refresh is requested, and updates the cache', function (): void {
    paxEnableRemote();
    paxOffice();
    Http::fake(['ipa.example.test/*' => Http::response(['result' => ['records' => [paxIpaRecord(['Des_ou' => 'Nuovo nome'])]]])]);

    $result = app(IpaRegistry::class)->lookup('UFABCD', refresh: true);

    expect($result->source)->toBe('remote')
        ->and(IpaOffice::query()->where('office_code', 'UFABCD')->count())->toBe(1)
        ->and(IpaOffice::query()->where('office_code', 'UFABCD')->value('office_name'))->toBe('Nuovo nome');
});

it('asks the online registry again when the cached data is stale', function (): void {
    paxEnableRemote();
    paxOffice(['synced_at' => now()->subDays(45)]);
    Http::fake(['ipa.example.test/*' => Http::response(['result' => ['records' => [paxIpaRecord()]]])]);

    expect(app(IpaRegistry::class)->lookup('UFABCD')->source)->toBe('remote');
    Http::assertSentCount(1);
});

it('reports a code the online registry does not know as not found', function (): void {
    paxEnableRemote();
    Http::fake(['ipa.example.test/*' => Http::response(['result' => ['records' => []]])]);

    $result = app(IpaRegistry::class)->lookup('UFABCD');

    expect($result->status)->toBe(IpaLookupStatus::NotFound)->and($result->source)->toBe('remote')
        ->and(IpaOffice::query()->count())->toBe(0);
});

it('ignores a record of the online registry that belongs to another office', function (): void {
    paxEnableRemote();
    Http::fake(['ipa.example.test/*' => Http::response(['result' => ['records' => [paxIpaRecord(['Cod_uni_ou' => 'UFZZZZ'])]]])]);

    expect(app(IpaRegistry::class)->lookup('UFABCD')->status)->toBe(IpaLookupStatus::NotFound);
});

it('falls back to the cache when the online registry fails, whatever the age of the cache', function (): void {
    paxEnableRemote();
    paxOffice(['synced_at' => now()->subDays(200)]);
    Http::fake(['ipa.example.test/*' => Http::response('boom', 500)]);

    $result = app(IpaRegistry::class)->lookup('UFABCD');

    expect($result->status)->toBe(IpaLookupStatus::Verified)->and($result->source)->toBe('local');
});

it('is unavailable, never verified, when the online registry fails and nothing is cached', function (): void {
    paxEnableRemote();
    Http::fake(['ipa.example.test/*' => Http::response('boom', 500)]);

    $result = app(IpaRegistry::class)->lookup('UFABCD');

    expect($result->status)->toBe(IpaLookupStatus::Unavailable)->and($result->reason)->toBe('directory')->and($result->isVerified())->toBeFalse();
});

it('treats a network failure like an answer that did not come', function (): void {
    paxEnableRemote();
    Http::fake(fn () => throw new ConnectionException('timeout'));

    expect(app(IpaRegistry::class)->lookup('UFABCD')->status)->toBe(IpaLookupStatus::Unavailable);
});

it('is unavailable when the online registry is enabled but has no resource configured', function (): void {
    paxEnableRemote();
    config(['public_administration.ipa.resource_id' => null]);
    Http::fake();

    expect(app(IpaRegistry::class)->lookup('UFABCD')->status)->toBe(IpaLookupStatus::Unavailable);
    Http::assertNothingSent();
});

// ------------------------------------------------------------ The verification of a customer

it('keeps the outcome of the verification on the customer', function (): void {
    paxOffice(['is_healthcare' => true]);
    $contact = paxContact($this->tenant);

    $result = app(IpaRegistry::class)->verifyContact($contact);
    $contact->refresh();

    expect($result->isVerified())->toBeTrue()
        ->and($contact->ipa_status)->toBe('active')
        ->and($contact->ipa_verified_at)->not->toBeNull()
        ->and($contact->ipa_office_name)->toBe('Servizio fatturazione')
        ->and($contact->ipa_administration_name)->toBe('ASL Roma 1')
        ->and($contact->is_public_administration)->toBeTrue()
        ->and($contact->is_healthcare_entity)->toBeTrue();
});

it('records an office that is not listed or not active on the customer', function (): void {
    paxOffice(['office_code' => 'UFOLD1', 'status' => 'inactive']);
    $listed = paxContact($this->tenant, ['sdi_code' => 'UFOLD1']);
    $unknown = paxContact($this->tenant, ['sdi_code' => 'NOPE12', 'vat_number' => '01234567897']);
    $registry = app(IpaRegistry::class);

    $registry->verifyContact($listed);
    $registry->verifyContact($unknown);

    expect($listed->refresh()->ipa_status)->toBe('inactive')->and($listed->ipa_verified_at)->toBeNull()->and($listed->is_public_administration)->toBeFalse()
        ->and($unknown->refresh()->ipa_status)->toBe('not_found')->and($unknown->ipa_verified_at)->toBeNull();
});

it('leaves the customer untouched when the registry cannot be reached', function (): void {
    $contact = paxContact($this->tenant, ['ipa_status' => 'active', 'ipa_verified_at' => now()->subDays(3)]);

    $result = app(IpaRegistry::class)->verifyContact($contact);

    expect($result->status)->toBe(IpaLookupStatus::Unavailable)
        ->and($contact->refresh()->ipa_status)->toBe('active')
        ->and($contact->ipa_verified_at)->not->toBeNull();
});

it('trusts a customer verified within the grace period while the registry is out', function (): void {
    $registry = app(IpaRegistry::class);

    expect($registry->withinGrace(paxContact($this->tenant, ['ipa_status' => 'active', 'ipa_verified_at' => now()->subDays(30)])))->toBeTrue()
        ->and($registry->withinGrace(paxContact($this->tenant, ['ipa_status' => 'active', 'ipa_verified_at' => now()->subDays(120), 'vat_number' => '01234567897'])))->toBeFalse()
        ->and($registry->withinGrace(paxContact($this->tenant, ['ipa_status' => 'inactive', 'ipa_verified_at' => now()->subDays(1), 'vat_number' => '01199250158'])))->toBeFalse()
        ->and($registry->withinGrace(paxContact($this->tenant, ['vat_number' => '00743110157'])))->toBeFalse();
});

// ------------------------------------------------------------ The import of the registry file

it('imports the open data file into the cache, skipping the rows without a valid code, and is idempotent', function (): void {
    $path = paxIpaFile(PAX_IPA_FILE);

    try {
        $first = app(IpaRegistryImporter::class)->importFile($path);
        $second = app(IpaRegistryImporter::class)->importFile($path);
    } finally {
        @unlink($path);
    }

    expect($first)->toBe(['read' => 2, 'imported' => 2])
        ->and($second)->toBe(['read' => 2, 'imported' => 2])
        ->and(IpaOffice::query()->count())->toBe(2)
        ->and(IpaOffice::query()->where('office_code', 'UFABCD')->first()?->is_healthcare)->toBeTrue()
        ->and(IpaOffice::query()->where('office_code', 'UFXYZ1')->first()?->administration_name)->toBe('Comune di Milano')
        ->and(IpaOffice::query()->where('office_code', 'UFABCD')->value('source'))->toBe('import');
});

it('refuses to import a file that cannot be read', function (): void {
    app(IpaRegistryImporter::class)->importFile(sys_get_temp_dir().'/does-not-exist-'.uniqid().'.txt');
})->throws(RuntimeException::class, 'cannot be read');

it('imports the registry file through the API', function (): void {
    $this->postJson(PAX_API.'/ipa/import', ['file' => UploadedFile::fake()->createWithContent('ipa.txt', PAX_IPA_FILE)])
        ->assertOk()
        ->assertJsonPath('data.read', 2)
        ->assertJsonPath('data.imported', 2)
        ->assertJsonPath('message', 'IPA registry imported');

    expect(IpaOffice::query()->count())->toBe(2)
        ->and(app(IpaRegistry::class)->lookup('UFXYZ1')->isVerified())->toBeTrue();
});

it('refuses a registry upload that is missing or of the wrong type', function (): void {
    $this->postJson(PAX_API.'/ipa/import', [])->assertUnprocessable()->assertJsonValidationErrors('file');
    $this->postJson(PAX_API.'/ipa/import', ['file' => UploadedFile::fake()->createWithContent('ipa.pdf', PAX_IPA_FILE)])->assertUnprocessable()->assertJsonValidationErrors('file');
});

// ------------------------------------------------------------ Lookup, search and verification endpoints

it('looks an office up through the API', function (): void {
    paxOffice();

    $this->getJson(PAX_API.'/ipa/lookup?code=ufabcd')
        ->assertOk()
        ->assertJsonPath('data.code', 'UFABCD')
        ->assertJsonPath('data.status', 'verified')
        ->assertJsonPath('data.source', 'local')
        ->assertJsonPath('data.office.office_code', 'UFABCD')
        ->assertJsonPath('data.office.administration_name', 'ASL Roma 1');

    $this->getJson(PAX_API.'/ipa/lookup?code=NOPE12')->assertOk()->assertJsonPath('data.status', 'not_found')->assertJsonPath('data.office', null);
});

it('answers unavailable, not found, when the registry was never loaded', function (): void {
    $this->getJson(PAX_API.'/ipa/lookup?code=UFABCD')
        ->assertOk()
        ->assertJsonPath('data.status', 'unavailable')
        ->assertJsonPath('data.reason', 'empty_registry');
});

it('refuses a code that is not an office code with the localized message', function (): void {
    $this->getJson(PAX_API.'/ipa/lookup?code=ABC')->assertUnprocessable()->assertJsonValidationErrors('code');
    $this->getJson(PAX_API.'/ipa/lookup')->assertUnprocessable()->assertJsonValidationErrors('code');

    expect($this->getJson(PAX_API.'/ipa/lookup?code=ABC1234')->json('errors.code.0'))
        ->toBe('The office code "ABC1234" is not valid: 6 alphanumeric characters are required.');
});

it('searches the offices by code or name for the autocomplete', function (): void {
    paxOffice();
    paxOffice(['office_code' => 'UFXYZ1', 'office_name' => 'Ufficio acquisti', 'administration_name' => 'Comune di Milano']);

    $byName = $this->getJson(PAX_API.'/ipa/search?q=milano')->assertOk();
    $byCode = $this->getJson(PAX_API.'/ipa/search?q=ufabc')->assertOk();
    $all = $this->getJson(PAX_API.'/ipa/search?q=uf')->assertOk();

    expect(array_column($byName->json('data'), 'office_code'))->toBe(['UFXYZ1'])
        ->and(array_column($byCode->json('data'), 'office_code'))->toBe(['UFABCD'])
        ->and(array_column($all->json('data'), 'office_code'))->toBe(['UFABCD', 'UFXYZ1']);

    $this->getJson(PAX_API.'/ipa/search?q=u')->assertUnprocessable()->assertJsonValidationErrors('q');
    $this->getJson(PAX_API.'/ipa/search?q=uf&limit=1')->assertOk()->assertJsonCount(1, 'data');
});

it('verifies a customer through the API and returns it with the snapshot', function (): void {
    paxOffice(['is_healthcare' => true]);
    $contact = paxContact($this->tenant);

    $this->postJson(PAX_API."/contacts/{$contact->id}/verify-ipa")
        ->assertOk()
        ->assertJsonPath('data.status', 'verified')
        ->assertJsonPath('data.contact.ipa_status', 'active')
        ->assertJsonPath('data.contact.ipa_office_name', 'Servizio fatturazione')
        ->assertJsonPath('data.contact.is_public_administration', true)
        ->assertJsonPath('data.contact.is_healthcare_entity', true)
        ->assertJsonPath('data.office.office_code', 'UFABCD');
});

it('does not verify a customer of another company', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');
    app(TenantContext::class)->setTenant($other);
    $foreign = paxContact($other);
    app(TenantContext::class)->setTenant($this->tenant);

    $this->postJson(PAX_API."/contacts/{$foreign->id}/verify-ipa")->assertNotFound();
});

it('keeps the cache of a company out of the lookups of another', function (): void {
    paxOffice();
    $other = paxTenant('Verdi Srl', '01234567897');
    paxActAs($this, paxUser($other), $other);

    $this->getJson(PAX_API.'/ipa/lookup?code=UFABCD')->assertOk()->assertJsonPath('data.status', 'unavailable');
});
