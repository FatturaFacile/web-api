<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;

require_once __DIR__.'/MdmSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Cache::flush();
    config([
        'services.registro_imprese.token' => null,
        'services.zefix.username' => null,
        'mdm.registry.circuit_breaker.threshold' => 3,
    ]);
    mdmSetUp($this);
});

test('an Italian VAT number is certified through VIES alone when no register provider is configured', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response(mdmViesBody())]);

    $response = $this->getJson(MDM_API.'/registry-lookup?q=IT00743110157')->assertOk();

    $response->assertJsonPath('meta.query_type', 'vat')
        ->assertJsonPath('data.0.italian_vat_number', '00743110157')
        ->assertJsonPath('data.0.legal_name', 'ROSSI COSTRUZIONI S.R.L.')
        ->assertJsonPath('data.0.legal_form', 'SRL')
        ->assertJsonPath('data.0.vat_active_status', 'Active')
        ->assertJsonPath('data.0.registered_address.postal_code', '20100')
        ->assertJsonPath('data.0.registered_address.city', 'MILANO')
        ->assertJsonPath('data.0.registered_address.region', 'MI')
        ->assertJsonPath('data.0.registered_address.country_iso', 'IT');
});

test('a VAT number of another member state is validated by VIES and keeps its EU number', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response(mdmViesBody(['name' => 'Beispiel GmbH', 'address' => "Hauptstrasse 1\n10115 Berlin"]))]);

    $this->getJson(MDM_API.'/registry-lookup?q=DE123456789')->assertOk()
        ->assertJsonPath('data.0.registry_source', 'EuViesVat')
        ->assertJsonPath('data.0.eu_vat_number', 'DE123456789')
        ->assertJsonPath('data.0.legal_form', 'Sagl_GmbH')
        ->assertJsonPath('data.0.registered_address.country_iso', 'DE');

    Http::assertSent(fn (Request $request): bool => str_contains($request->url(), '/ms/DE/vat/123456789'));
});

test('an invalid VAT number answered by VIES gives no result', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response(['isValid' => false, 'userError' => 'INVALID'])]);

    $this->getJson(MDM_API.'/registry-lookup?q=IT00743110157')->assertOk()->assertJsonCount(0, 'data');
});

test('the Registro Imprese provider adds REA, share capital, SDI code and PEC to the VIES answer in the same parallel round', function (): void {
    config(['services.registro_imprese.token' => 'test-token']);
    Http::fake([
        '*ec.europa.eu/*' => Http::response(mdmViesBody()),
        '*company.openapi.com/IT-advanced/*' => Http::response(['data' => [
            'vatCode' => '00743110157', 'taxCode' => '00743110157', 'companyName' => 'ROSSI COSTRUZIONI S.R.L.', 'activityStatus' => 'ATTIVA',
            'reaCode' => '1234567', 'cciaa' => 'MI', 'shareCapital' => 10000, 'detailedLegalForm' => ['description' => "SOCIETA' A RESPONSABILITA' LIMITATA"],
            'address' => ['registeredOffice' => ['streetName' => 'VIA ROMA', 'streetNumber' => '1', 'zipCode' => '20100', 'town' => 'MILANO', 'province' => 'MI']],
        ]]),
        '*company.openapi.com/IT-sdi/*' => Http::response(['data' => ['sdiCode' => 'ABC1234']]),
        '*pec.openapi.com/IT-pec/*' => Http::response(['data' => ['pec' => 'Rossi@Pec.Rossi.it']]),
    ]);

    $this->getJson(MDM_API.'/registry-lookup?q=IT00743110157')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.registry_source', 'ItalianBusinessRegisterCciaa')
        ->assertJsonPath('data.0.rea_number_and_province', 'MI-1234567')
        ->assertJsonPath('data.0.share_capital', '10000.00')
        ->assertJsonPath('data.0.sdi_recipient_code', 'ABC1234')
        ->assertJsonPath('data.0.pec_address', 'rossi@pec.rossi.it')
        ->assertJsonPath('data.0.tax_code_codice_fiscale', '00743110157')
        ->assertJsonPath('data.0.registered_address.street', 'VIA ROMA')
        ->assertJsonPath('data.0.registered_address.house_number', '1');

    Http::assertSentCount(4);
});

test('a company name is searched in the Italian register only when a provider is configured, and ranked by similarity', function (): void {
    config(['services.registro_imprese.token' => 'test-token']);
    Http::fake(['*company.openapi.com/IT-search*' => Http::response(['data' => [
        ['companyName' => 'VERDI GIARDINI SRL', 'vatCode' => '00743110157', 'activityStatus' => 'ATTIVA'],
        ['companyName' => 'ROSSI COSTRUZIONI SRL', 'vatCode' => '01114601006', 'activityStatus' => 'IN LIQUIDAZIONE'],
    ]])]);

    $response = $this->getJson(MDM_API.'/registry-lookup?q=Rossi Costruzioni&scope=it')->assertOk();

    $response->assertJsonPath('meta.query_type', 'company_name')
        ->assertJsonPath('data.0.legal_name', 'ROSSI COSTRUZIONI SRL')
        ->assertJsonPath('data.0.vat_active_status', 'Liquidation')
        ->assertJsonPath('data.1.legal_name', 'VERDI GIARDINI SRL');
});

test('a Swiss UID is certified by ZEFIX and the UID-Register in parallel and merged into one company', function (): void {
    config(['services.zefix.username' => 'user', 'services.zefix.password' => 'secret']);
    $soap = <<<'XML'
<?xml version="1.0" encoding="utf-8"?>
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/"><s:Body><GetByUIDResponse xmlns="http://www.uid.admin.ch/xmlns/uid-wse">
<GetByUIDResult><organisation><organisationName>Alpina Treuhand AG</organisationName><legalForm>0106</legalForm>
<address><street>Bahnhofstrasse</street><houseNumber>10</houseNumber><swissZipCode>8001</swissZipCode><town>Zürich</town><cantonAbbreviation>ZH</cantonAbbreviation><countryIdISO2>CH</countryIdISO2></address>
<vat><vatStatus>2</vatStatus></vat></organisation></GetByUIDResult></GetByUIDResponse></s:Body></s:Envelope>
XML;
    Http::fake([
        '*zefix.admin.ch/*' => Http::response(['list' => [['name' => 'Alpina Treuhand AG', 'uid' => 'CHE116281710', 'status' => 'ACTIVE', 'legalSeat' => 'Zürich', 'legalForm' => ['shortName' => ['de' => 'AG']]]]]),
        '*uid-wse.admin.ch/*' => Http::response($soap, 200, ['Content-Type' => 'text/xml']),
    ]);

    $this->getJson(MDM_API.'/registry-lookup?q=che116281710')->assertOk()
        ->assertJsonPath('meta.query_type', 'swiss_uid')
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.uid_che_number', 'CHE-116.281.710')
        ->assertJsonPath('data.0.legal_name', 'Alpina Treuhand AG')
        ->assertJsonPath('data.0.legal_form', 'SA_AG')
        ->assertJsonPath('data.0.vat_active_status', 'Active')
        ->assertJsonPath('data.0.registered_address.street', 'Bahnhofstrasse')
        ->assertJsonPath('data.0.registered_address.postal_code', '8001')
        ->assertJsonPath('data.0.registered_address.region', 'ZH');

    Http::assertSentCount(2);
});

test('a Swiss UID with a wrong check digit is still searched but never invents a UID-Register call', function (): void {
    config(['services.zefix.username' => 'user', 'services.zefix.password' => 'secret']);
    Http::fake(['*zefix.admin.ch/*' => Http::response(['list' => []])]);

    $this->getJson(MDM_API.'/registry-lookup?q=CHE-116.281.711')->assertOk()->assertJsonCount(0, 'data');

    Http::assertSentCount(1);
});

test('the scope restricts the registries that may be reached', function (): void {
    config(['services.zefix.username' => 'user', 'services.zefix.password' => 'secret']);
    Http::fake(['*' => Http::response(['list' => []])]);

    $this->getJson(MDM_API.'/registry-lookup?q=Alpina&scope=ch')->assertOk();
    Http::assertSent(fn (Request $request): bool => str_contains($request->url(), 'zefix.admin.ch'));

    Http::fake(['*' => Http::response(['data' => []])]);
    $this->getJson(MDM_API.'/registry-lookup?q=Alpina&scope=eu')->assertOk()->assertJsonCount(0, 'data');
});

test('a complete answer is cached so the same key typed again costs no registry call', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response(mdmViesBody())]);

    $this->getJson(MDM_API.'/registry-lookup?q=IT00743110157')->assertOk()->assertJsonPath('meta.from_cache', false);
    $this->getJson(MDM_API.'/registry-lookup?q=IT00743110157')->assertOk()->assertJsonPath('meta.from_cache', true)->assertJsonPath('data.0.italian_vat_number', '00743110157');

    Http::assertSentCount(1);
});

test('an unreachable registry degrades to a warning and, after three failures, the circuit opens and stops the calls', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response('down', 503)]);

    foreach (['IT00743110157', 'IT01114601006', 'IT00000000001'] as $vat) {
        $this->getJson(MDM_API.'/registry-lookup?q='.$vat)->assertOk()
            ->assertJsonCount(0, 'data')
            ->assertJsonPath('meta.warnings.0.reason', 'unavailable');
    }

    $this->getJson(MDM_API.'/registry-lookup?q=IT00743110158')->assertOk()
        ->assertJsonPath('meta.warnings.0.registry', 'it')
        ->assertJsonPath('meta.warnings.0.reason', 'circuit_open');

    Http::assertSentCount(3);
});

test('a 404 from a registry is an answer, not a failure, and does not open the circuit', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response(['isValid' => false], 404)]);

    foreach (range(1, 4) as $index) {
        $this->getJson(MDM_API.'/registry-lookup?q=IT0074311015'.$index)->assertOk()->assertJsonPath('meta.warnings', []);
    }
});

test('the search needs at least three characters and a known scope', function (): void {
    $this->getJson(MDM_API.'/registry-lookup?q=ab')->assertStatus(422);
    $this->getJson(MDM_API.'/registry-lookup?q=Rossi&scope=mars')->assertStatus(422);
    $this->getJson(MDM_API.'/registry-lookup')->assertStatus(422);
});

test('a member without write access can search the registries (a GET) but a read-only role cannot detect or merge', function (): void {
    Http::fake(['*ec.europa.eu/*' => Http::response(mdmViesBody())]);
    treasuryActor($this, 'accountant_readonly');

    $this->getJson(MDM_API.'/registry-lookup?q=IT00743110157')->assertOk();
    $this->postJson(MDM_API.'/detect-duplicates', ['company_name' => 'Rossi'])->assertForbidden();
    $this->postJson(MDM_API.'/merge', ['survivor_partner_id' => (string) Str::uuid(), 'absorbed_partner_ids' => [(string) Str::uuid()]])->assertForbidden();
});
