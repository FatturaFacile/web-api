<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\OpenApiInvoice\Models\OaiSetting;

const OAI_SANDBOX = 'https://test.invoice.openapi.com';

/**
 * Two companies, an accountant signed in on the first one, and the integration enabled on the sandbox with a token.
 * $test->tenant / otherTenant / actor / setting are available to the test.
 */
function oaiSetUp(object $test, string $role = 'accountant', bool $enable = true): void
{
    $test->travelTo('2026-03-05 10:00:00');
    $suffix = Str::upper(Str::random(5));
    $test->tenant = Tenant::create(['name' => 'Acme '.$suffix, 'legal_name' => 'Acme '.$suffix.' SRL', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->otherTenant = Tenant::create(['name' => 'Other '.$suffix, 'legal_name' => 'Other '.$suffix.' SRL', 'country' => 'IT', 'default_currency' => 'EUR']);

    $test->actor = oaiUser($test->tenant, $role);
    Sanctum::actingAs($test->actor);
    $test->withHeader('X-Tenant-Id', $test->tenant->id);
    app(TenantContext::class)->setTenant($test->tenant);

    if ($enable) {
        $test->setting = oaiEnable();
    }
}

function oaiUser(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    return $user;
}

/**
 * @param  array<string, mixed>  $values
 */
function oaiEnable(array $values = []): OaiSetting
{
    $setting = OaiSetting::query()->create($values + [
        'tenant_id' => app(TenantContext::class)->getTenantId(),
        'is_enabled' => true,
        'environment' => 'sandbox',
        'api_token' => 'tok_test_1234567890',
        'enabled_countries' => ['IT', 'FR', 'DE', 'BE'],
        'timeout_seconds' => 10,
        'connection_status' => 'unknown',
    ]);

    return $setting->refresh();
}

/**
 * @param  array<string, mixed>  $data
 * @return array<string, mixed>
 */
function oaiEnvelope(array $data, string $message = 'ok'): array
{
    return ['success' => true, 'message' => $message, 'data' => $data];
}

/**
 * A minimal FatturaPA the module accepts.
 */
function oaiXml(string $number = '1/A'): string
{
    return '<?xml version="1.0" encoding="UTF-8"?><p:FatturaElettronica xmlns:p="http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2" versione="FPR12">'
        .'<FatturaElettronicaHeader><DatiTrasmissione><CodiceDestinatario>0000000</CodiceDestinatario></DatiTrasmissione>'
        .'<CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>01234567890</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Acme SRL</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore>'
        .'<CessionarioCommittente><DatiAnagrafici><Anagrafica><Denominazione>Cliente SPA</Denominazione></Anagrafica></DatiAnagrafici></CessionarioCommittente></FatturaElettronicaHeader>'
        .'<FatturaElettronicaBody><DatiGenerali><DatiGeneraliDocumento><TipoDocumento>TD01</TipoDocumento><Divisa>EUR</Divisa><Data>2026-03-01</Data><Numero>'.$number.'</Numero><ImportoTotaleDocumento>122.00</ImportoTotaleDocumento></DatiGeneraliDocumento></DatiGenerali></FatturaElettronicaBody>'
        .'</p:FatturaElettronica>';
}
