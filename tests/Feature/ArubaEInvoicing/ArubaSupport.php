<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Http;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const ARUBA_API = '/api/v1/aruba';
const ARUBA_SETTINGS = '/api/v1/settings/aruba';
const ARUBA_DEMO_AUTH = 'https://demoauth.fatturazioneelettronica.aruba.it';
const ARUBA_DEMO_WS = 'https://demows.fatturazioneelettronica.aruba.it';

/**
 * Builders of the Aruba tests: an Italian company with a signed-in manager, a configuration with a valid token (so a test does not spend the single
 * authentication per minute), fake answers of Aruba and the transmissions of the ledger. The clock stands on 20 January 2027.
 */
function arubaSetUp(object $test, string $role = 'owner'): void
{
    $test->travelTo('2027-01-20 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Rossi Srl', 'legal_name' => 'Rossi Srl', 'country' => 'IT', 'default_currency' => 'EUR',
        'vat_number' => '00811720580', 'fiscal_code' => '00811720580',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Srl', 'legal_name' => 'Altra Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function arubaConfiguration(object $test, array $overrides = []): ArubaConfiguration
{
    return ArubaConfiguration::query()->create(array_merge([
        'environment' => 'demo',
        'username' => 'rossi-demo',
        'password' => 'secret-pw',
        'access_token' => 'token-1',
        'refresh_token' => 'refresh-1',
        'access_token_expires_at' => now()->addMinutes(25),
        'refresh_token_expires_at' => now()->addMinutes(55),
        'codice_destinatario' => 'KRRH6B9',
        'webhook_secret' => 'webhook-key-123',
        'webhook_secret_hash' => ArubaConfiguration::hashSecret('webhook-key-123'),
        'sender_vat_code' => '00811720580',
        'tier' => 0,
        'hourly_limit' => 60,
        'annual_limit' => 10000,
    ], $overrides));
}

/**
 * Answers of the authentication and account endpoints of the demo environment, plus the given extra routes (URL pattern => response).
 *
 * @param  array<string, mixed>  $extra
 */
function arubaFake(array $extra = []): void
{
    Http::fake(array_merge([
        ARUBA_DEMO_AUTH.'/auth/signin' => Http::response(['access_token' => 'token-new', 'token_type' => 'bearer', 'expires_in' => 1800, 'refresh_token' => 'refresh-new'], 200),
        ARUBA_DEMO_AUTH.'/auth/userInfo' => Http::response([
            'username' => 'rossi-demo', 'userDescription' => 'Rossi Srl', 'countryCode' => 'IT', 'vatCode' => '00811720580', 'fiscalCode' => '00811720580',
            'accountStatus' => ['expired' => false, 'expirationDate' => '2028-01-01'], 'usageStatus' => ['usedSpaceKB' => 512, 'maxSpaceKB' => 1024],
        ], 200),
    ], $extra));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function arubaTransmission(array $overrides = []): ArubaTransmission
{
    return ArubaTransmission::query()->create(array_merge([
        'direction' => 'out',
        'aruba_id' => 'ar-'.uniqid(),
        'filename' => 'IT00811720580_'.substr(md5(uniqid('', true)), 0, 5).'.xml',
        'status' => 'processing',
        'status_code' => 1,
        'source' => 'upload',
        'aruba_created_at' => now()->subHour(),
    ], $overrides));
}

/**
 * A FatturaPA of a supplier addressed to the test company (VAT 00811720580).
 */
function arubaFatturaXml(string $number = 'F-1', string $type = 'TD01'): string
{
    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<p:FatturaElettronica versione="FPR12" xmlns:p="http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2">
  <FatturaElettronicaHeader>
    <DatiTrasmissione><IdTrasmittente><IdPaese>IT</IdPaese><IdCodice>01234567890</IdCodice></IdTrasmittente><ProgressivoInvio>00001</ProgressivoInvio><FormatoTrasmissione>FPR12</FormatoTrasmissione><CodiceDestinatario>KRRH6B9</CodiceDestinatario></DatiTrasmissione>
    <CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>01234567890</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Fornitore Srl</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore>
    <CessionarioCommittente><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>00811720580</IdCodice></IdFiscaleIVA></DatiAnagrafici></CessionarioCommittente>
  </FatturaElettronicaHeader>
  <FatturaElettronicaBody>
    <DatiGenerali><DatiGeneraliDocumento><TipoDocumento>{$type}</TipoDocumento><Divisa>EUR</Divisa><Data>2027-01-15</Data><Numero>{$number}</Numero><ImportoTotaleDocumento>122.00</ImportoTotaleDocumento></DatiGeneraliDocumento></DatiGenerali>
    <DatiBeniServizi>
      <DettaglioLinee><NumeroLinea>1</NumeroLinea><Descrizione>Consulenza</Descrizione><Quantita>1.00</Quantita><PrezzoUnitario>100.00</PrezzoUnitario><PrezzoTotale>100.00</PrezzoTotale><AliquotaIVA>22.00</AliquotaIVA></DettaglioLinee>
      <DatiRiepilogo><AliquotaIVA>22.00</AliquotaIVA><ImponibileImporto>100.00</ImponibileImporto><Imposta>22.00</Imposta><EsigibilitaIVA>I</EsigibilitaIVA></DatiRiepilogo>
    </DatiBeniServizi>
    <DatiPagamento><CondizioniPagamento>TP02</CondizioniPagamento><DettaglioPagamento><ModalitaPagamento>MP05</ModalitaPagamento><ImportoPagamento>122.00</ImportoPagamento></DettaglioPagamento></DatiPagamento>
  </FatturaElettronicaBody>
</p:FatturaElettronica>
XML;
}

/**
 * The context of the other company, to prove that nothing crosses the tenant border.
 */
function arubaAsOtherTenant(object $test): User
{
    return treasuryActor($test, 'owner', $test->otherTenant);
}

function arubaBackToTenant(object $test, User $user): void
{
    treasuryActAs($test, $user, $test->tenant);
    app(TenantContext::class)->setTenant($test->tenant);
}
