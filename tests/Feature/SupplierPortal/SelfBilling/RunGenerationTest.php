<?php

declare(strict_types=1);

use App\Contracts\SdiProvider;
use App\Exceptions\SdiProviderException;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\ConstructionTrades\Models\Subcontract;
use Modules\ConstructionTrades\Models\SubcontractCertification;
use Modules\ConstructionTrades\Models\Subcontractor;
use Modules\SDI\Services\FatturaPaSchemaValidator;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingSourceLink;
use Tests\Support\SelfBillingFixtures;

require_once __DIR__.'/../../../Support/self_billing_helpers.php';

beforeEach(function (): void {
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-15 08:00:00');
    $this->tenant = SelfBillingFixtures::tenant();
    $this->accountant = SelfBillingFixtures::member($this->tenant, 'accountant');
    $this->buyer = SelfBillingFixtures::member($this->tenant, 'purchasing');
    $this->supplier = SelfBillingFixtures::supplier($this->tenant);
    $this->agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['default_vat_nature' => 'N2.2']);

    $this->sdi = new class implements SdiProvider
    {
        public bool $fail = false;

        /** @var list<array{0: string, 1: string}> */
        public array $sent = [];

        public function name(): string
        {
            return 'fake';
        }

        public function send(string $fileName, string $xml): array
        {
            if ($this->fail) {
                throw new SdiProviderException('Channel unavailable');
            }

            $this->sent[] = [$fileName, $xml];

            return ['uuid' => 'sdi-'.count($this->sent), 'response' => []];
        }
    };
    $this->app->instance(SdiProvider::class, $this->sdi);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * Receipts of March 2028 for the supplier: 22% 125.00 + 100.00 (rounded), 10% 25.00, 0% 40.00 (nature N2.2).
 *
 * @return array<string, mixed>
 */
function sbMarchReceipts(mixed $test): array
{
    $first = SelfBillingFixtures::receipt($test->tenant, $test->supplier, [
        ['qty' => '10', 'price' => '12.5000', 'rate' => '22.00', 'description' => 'Steel profile'],
        ['qty' => '3', 'price' => '33.3333', 'rate' => '22.00', 'description' => 'Bracket'],
    ], '2028-03-10');
    $second = SelfBillingFixtures::receipt($test->tenant, $test->supplier, [
        ['qty' => '2.5', 'price' => '10.0000', 'rate' => '10.00', 'description' => 'Paint'],
        ['qty' => '1', 'price' => '40.0000', 'rate' => '0.00', 'description' => 'Transport'],
    ], '2028-03-12');

    return ['first' => $first, 'second' => $second];
}

function sbDocument(string $xml): SimpleXMLElement
{
    return simplexml_load_string($xml) ?: throw new RuntimeException('Invalid XML');
}

test('the preview bills approved, unbilled receipts of the supplier only, with totals by VAT rate, and writes nothing', function (): void {
    sbMarchReceipts($this);
    // Never billed: outside the period, another supplier, not inspected yet, another currency, fully returned.
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '1', 'price' => '99.0000']], '2028-04-05');
    SelfBillingFixtures::receipt($this->tenant, SelfBillingFixtures::supplier($this->tenant), [['qty' => '1', 'price' => '99.0000']], '2028-03-11');
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '1', 'price' => '99.0000']], '2028-03-11', 'EUR', ['inspection_required' => true, 'inspection_status' => 'pending']);
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '1', 'price' => '99.0000']], '2028-03-11', 'CHF');
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '5', 'price' => '99.0000', 'returned' => '5']], '2028-03-11');

    $data = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs/preview', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'])
        ->assertOk()->json('data');

    expect($data['line_count'])->toBe(4)
        ->and($data['total_net'])->toBe('290.00')
        ->and($data['total_tax'])->toBe('52.00')
        ->and($data['total_gross'])->toBe('342.00')
        ->and(array_column($data['vat_breakdown'], 'rate'))->toBe(['0.00', '10.00', '22.00'])
        ->and($data['vat_breakdown'][2])->toMatchArray(['taxable' => '225.00', 'tax' => '49.50'])
        ->and($data['vat_breakdown'][0]['nature'])->toBe('N2.2')
        ->and(sbInTenant($this->tenant, fn () => [SelfBillingRun::query()->count(), SelfBillingSourceLink::query()->count()]))->toBe([0, 0]);
});

test('a source is billed once: a second run finds nothing and a claimed source cannot be claimed again', function (): void {
    $receipts = sbMarchReceipts($this);
    $body = ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'];

    $run = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertCreated()
        ->assertJsonPath('data.status', 'DRAFT')
        ->assertJsonPath('data.document_number', null)
        ->assertJsonPath('data.line_count', 4)
        ->json('data');

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertUnprocessable();
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs/preview', $body)->assertUnprocessable();
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', [...$body, 'source_ids' => [$receipts['first']['lines'][0]->id]])->assertUnprocessable();

    // Even a race that got past the check is stopped by the unique link of the source.
    $claimed = $receipts['first']['lines'][0];
    expect(fn () => sbInTenant($this->tenant, fn () => SelfBillingSourceLink::query()->create([
        'tenant_id' => $this->tenant->id,
        'run_id' => $run['id'],
        'source_kind' => 'RECEIPT_LINE',
        'source_id' => $claimed->id,
    ])))->toThrow(UniqueConstraintViolationException::class);

    $sources = sbAs($this->accountant, $this->tenant)->getJson(SB_BASE.'/sources?agreement_id='.$this->agreement->id.'&from=2028-03-01&to=2028-03-31')->assertOk()->json('data');
    expect($sources[0]['items'])->toBe([]);
});

test('a chosen subset of the sources can be billed and the rest stays available', function (): void {
    $receipts = sbMarchReceipts($this);
    $chosen = [$receipts['first']['lines'][0]->id];

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'source_ids' => $chosen])->assertCreated()
        ->assertJsonPath('data.line_count', 1)
        ->assertJsonPath('data.total_net', '125.00');

    $sources = sbAs($this->accountant, $this->tenant)->getJson(SB_BASE.'/sources?supplier_id='.$this->supplier->id.'&from=2028-03-01&to=2028-03-31')->assertOk()->json('data');
    expect($sources[0]['items'])->toHaveCount(3);
});

test('generating numbers the run and stores a FatturaPA with the buyer as issuer, the supplier as seller and a valid structure', function (): void {
    sbMarchReceipts($this);
    $id = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'])->assertCreated()->json('data.id');

    $run = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/generate")->assertOk()
        ->assertJsonPath('data.status', 'GENERATED')
        ->assertJsonPath('data.document_number', 'AF2028/0001')
        ->assertJsonPath('data.document_date', '2028-03-15')
        ->assertJsonPath('data.payment_due_date', '2028-04-14')
        ->assertJsonPath('data.artifacts.has_xml', true)
        ->assertJsonPath('data.artifacts.has_pdf', true)
        ->json('data');

    expect($run['sdi']['file_name'])->toStartWith('IT12345678903_');

    $content = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$id}/download/xml")->assertOk()->assertHeader('Content-Type', 'application/xml')->getContent();
    $xml = sbDocument($content);
    $header = $xml->FatturaElettronicaHeader;
    $body = $xml->FatturaElettronicaBody;

    expect((new FatturaPaSchemaValidator)->errors($content))->toBe([])
        ->and((string) $xml['versione'])->toBe('FPR12')
        ->and(array_map(static fn ($node): string => $node->getName(), iterator_to_array($header->children(), false)))->toBe(['DatiTrasmissione', 'CedentePrestatore', 'CessionarioCommittente', 'SoggettoEmittente'])
        ->and((string) $header->SoggettoEmittente)->toBe('CC')
        ->and((string) $header->DatiTrasmissione->FormatoTrasmissione)->toBe('FPR12')
        ->and((string) $header->DatiTrasmissione->IdTrasmittente->IdCodice)->toBe(SelfBillingFixtures::ItalianCompanyVat)
        ->and((string) $header->DatiTrasmissione->CodiceDestinatario)->toBe('0000000')
        ->and((string) $header->DatiTrasmissione->PECDestinatario)->toBe('rossi@pec.example.it')
        // Swapped parties: the supplier sells, the company buys.
        ->and((string) $header->CedentePrestatore->DatiAnagrafici->IdFiscaleIVA->IdCodice)->toBe(SelfBillingFixtures::ItalianSupplierVat)
        ->and((string) $header->CedentePrestatore->DatiAnagrafici->Anagrafica->Denominazione)->toBe('Fornitore Bianchi Srl')
        ->and((string) $header->CedentePrestatore->DatiAnagrafici->RegimeFiscale)->toBe('RF01')
        ->and((string) $header->CedentePrestatore->Sede->Indirizzo)->toBe('Via Torino 10')
        ->and((string) $header->CessionarioCommittente->DatiAnagrafici->IdFiscaleIVA->IdCodice)->toBe(SelfBillingFixtures::ItalianCompanyVat)
        ->and((string) $header->CessionarioCommittente->Sede->Comune)->toBe('Milano')
        ->and((string) $body->DatiGenerali->DatiGeneraliDocumento->TipoDocumento)->toBe('TD01')
        ->and((string) $body->DatiGenerali->DatiGeneraliDocumento->Numero)->toBe('AF2028/0001')
        ->and((string) $body->DatiGenerali->DatiGeneraliDocumento->Data)->toBe('2028-03-15')
        ->and((string) $body->DatiGenerali->DatiGeneraliDocumento->ImportoTotaleDocumento)->toBe('342.00')
        ->and((string) $body->DatiGenerali->DatiContratto->IdDocumento)->toBe($this->agreement->agreement_number)
        ->and(count($body->DatiBeniServizi->DettaglioLinee))->toBe(4)
        ->and(count($body->DatiBeniServizi->DatiRiepilogo))->toBe(3)
        ->and((string) $body->DatiBeniServizi->DatiRiepilogo[0]->Natura)->toBe('N2.2')
        ->and((string) $body->DatiBeniServizi->DatiRiepilogo[2]->ImponibileImporto)->toBe('225.00')
        ->and((string) $body->DatiBeniServizi->DatiRiepilogo[2]->Imposta)->toBe('49.50')
        ->and((string) $body->DatiPagamento->DettaglioPagamento->ImportoPagamento)->toBe('342.00')
        ->and((string) $body->DatiPagamento->DettaglioPagamento->DataScadenzaPagamento)->toBe('2028-04-14');

    $pdf = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$id}/download/pdf")->assertOk()->assertHeader('Content-Type', 'application/pdf')->getContent();
    expect(substr($pdf, 0, 4))->toBe('%PDF');
    sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$id}/download/json")->assertOk()->assertJsonPath('number', 'AF2028/0001')->assertJsonPath('document_kind', 'SELF_BILLING_INVOICE');
});

test('TD20 is issued when the agreement says so, with the reference of the document it regularises', function (): void {
    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['document_type' => 'TD20'])->save());
    sbMarchReceipts($this);

    $id = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true])->assertCreated()
        ->assertJsonPath('data.status', 'GENERATED')
        ->assertJsonPath('data.document_type', 'TD20')
        ->json('data.id');

    $content = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$id}/download/xml")->getContent();
    $xml = sbDocument($content);

    expect((string) $xml->FatturaElettronicaBody->DatiGenerali->DatiGeneraliDocumento->TipoDocumento)->toBe('TD20')
        ->and((string) $xml->FatturaElettronicaHeader->SoggettoEmittente)->toBe('CC')
        ->and((string) $xml->FatturaElettronicaBody->DatiGenerali->DatiFattureCollegate->IdDocumento)->not->toBe('')
        ->and((new FatturaPaSchemaValidator)->errors($content))->toBe([]);
});

test('regenerating keeps the number and rebuilds the files; an issued run cannot be regenerated', function (): void {
    sbMarchReceipts($this);
    $id = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true])->assertCreated()->json('data.id');

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/generate")->assertUnprocessable();
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/regenerate")->assertOk()
        ->assertJsonPath('data.document_number', 'AF2028/0001')
        ->assertJsonPath('data.artifacts.generation_count', 2);

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/issue")->assertOk()->assertJsonPath('data.status', 'ISSUED');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/regenerate")->assertUnprocessable();

    $events = sbAs($this->accountant, $this->tenant)->getJson(SB_BASE."/runs/{$id}/history")->assertOk()->json('data');
    expect(array_column($events, 'event'))->toEqualCanonicalizing(['run_created', 'run_generated', 'run_regenerated', 'run_issued']);
});

test('issuing hands the file to SDI; a failing channel leaves the run generated for a retry', function (): void {
    sbMarchReceipts($this);
    $id = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true])->assertCreated()->json('data.id');

    // Purchasing staff prepare runs, they do not issue them.
    sbAs($this->buyer, $this->tenant)->postJson(SB_BASE."/runs/{$id}/issue")->assertForbidden();

    $this->sdi->fail = true;
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/issue")->assertUnprocessable();
    sbAs($this->accountant, $this->tenant)->getJson(SB_BASE."/runs/{$id}")->assertOk()
        ->assertJsonPath('data.status', 'GENERATED')
        ->assertJsonPath('data.sdi.status', 'FAILED')
        ->assertJsonPath('data.sdi.error', 'Channel unavailable');

    $this->sdi->fail = false;
    $issued = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/issue")->assertOk()
        ->assertJsonPath('data.status', 'ISSUED')
        ->assertJsonPath('data.sdi.status', 'SENT')
        ->assertJsonPath('data.sdi.identifier', 'sdi-1')
        ->json('data');

    expect($this->sdi->sent)->toHaveCount(1)
        ->and($this->sdi->sent[0][0])->toBe($issued['sdi']['file_name'])
        ->and(str_contains($this->sdi->sent[0][1], '<SoggettoEmittente>CC</SoggettoEmittente>'))->toBeTrue();
});

test('an Italian invoice SDI received cannot be cancelled; a rejected one can, and its number and sources come back', function (): void {
    sbMarchReceipts($this);
    $body = ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true];
    $id = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertCreated()->json('data.id');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/issue")->assertOk();

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/cancel", ['reason' => 'Mistake'])->assertUnprocessable();
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/sdi-outcome", ['outcome' => 'DELIVERED'])->assertOk()->assertJsonPath('data.sdi.status', 'DELIVERED');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/cancel", ['reason' => 'Mistake'])->assertUnprocessable();

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/sdi-outcome", ['outcome' => 'REJECTED'])->assertUnprocessable()->assertJsonValidationErrors('message');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/sdi-outcome", ['outcome' => 'REJECTED', 'message' => '00305 invalid VAT'])->assertOk()->assertJsonPath('data.sdi.status', 'REJECTED');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$id}/cancel", ['reason' => 'Rejected by SDI'])->assertOk()->assertJsonPath('data.status', 'CANCELLED');

    // The sources are free again and the number went back to the series.
    $again = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertCreated()->assertJsonPath('data.document_number', 'AF2028/0001')->json('data');
    expect($again['line_count'])->toBe(4);
});

test('cancelling a draft or generated run releases its sources; only the last number goes back to the series', function (): void {
    $receipts = sbMarchReceipts($this);
    $period = ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'];
    $first = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', [...$period, 'source_ids' => [$receipts['first']['lines'][0]->id], 'generate' => true])->assertCreated()->json('data.id');
    $second = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', [...$period, 'source_ids' => [$receipts['first']['lines'][1]->id], 'generate' => true])->assertCreated()->assertJsonPath('data.document_number', 'AF2028/0002')->json('data.id');

    // The first number is not the last one: the cancelled run keeps it as a voided document.
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$first}/cancel", ['reason' => 'Wrong lines'])->assertOk()
        ->assertJsonPath('data.status', 'CANCELLED')
        ->assertJsonPath('data.document_number', 'AF2028/0001');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$first}/cancel", ['reason' => 'Again'])->assertUnprocessable();
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$first}/regenerate")->assertUnprocessable();

    // The last one goes back.
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$second}/cancel", ['reason' => 'Wrong lines'])->assertOk()->assertJsonPath('data.document_number', null);
    $third = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', [...$period, 'generate' => true])->assertCreated()->json('data');

    expect($third['document_number'])->toBe('AF2028/0002')
        ->and($third['line_count'])->toBe(4);
});

test('the daily command generates the run of a due agreement and schedules the next one; a dry run writes nothing', function (): void {
    sbMarchReceipts($this);
    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['next_run_on' => '2028-03-15'])->save());

    $this->artisan('self-billing:generate-runs', ['--tenant' => $this->tenant->id, '--dry-run' => true])->assertSuccessful();
    expect(sbInTenant($this->tenant, fn () => SelfBillingRun::query()->count()))->toBe(0);

    $this->artisan('self-billing:generate-runs', ['--tenant' => $this->tenant->id])->assertSuccessful();

    [$runs, $agreement] = sbInTenant($this->tenant, fn () => [SelfBillingRun::query()->get(), $this->agreement->refresh()]);
    expect($runs)->toHaveCount(1)
        ->and($runs[0]->status)->toBe('GENERATED')
        ->and($runs[0]->trigger)->toBe('SCHEDULED')
        ->and($runs[0]->document_number)->toBe('AF2028/0001')
        ->and($runs[0]->period_from->toDateString())->toBe('2028-03-10')
        ->and($runs[0]->period_to->toDateString())->toBe('2028-03-12')
        ->and($agreement->next_run_on->toDateString())->toBe('2028-04-15');

    // Not due any more and nothing left to bill.
    $this->artisan('self-billing:generate-runs', ['--tenant' => $this->tenant->id])->assertSuccessful();
    expect(sbInTenant($this->tenant, fn () => SelfBillingRun::query()->count()))->toBe(1);
});

test('billing is refused when the agreement cannot bill, the VAT nature is missing or the supplier is not in the country of the procedure', function (): void {
    $body = ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'];
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '1', 'price' => '10.0000', 'rate' => '0.00']], '2028-03-10');

    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['default_vat_nature' => null])->save());
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertUnprocessable();

    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['default_vat_nature' => 'N2.2', 'status' => 'SUSPENDED'])->save());
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertUnprocessable();

    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['status' => 'ACTIVE', 'effective_to' => '2028-02-29'])->save());
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertUnprocessable();

    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['effective_to' => null, 'fiscal_regime' => 'CH', 'document_type' => null])->save());
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $body)->assertUnprocessable();

    $period = ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-31', 'period_to' => '2028-03-01'];
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', $period)->assertUnprocessable()->assertJsonValidationErrors('period_to');
});

test('work progress statements (SAL) of a subcontractor are billed at the VAT rate of the agreement', function (): void {
    $sal = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'IT', ['series_prefix' => 'SAL', 'source_type' => 'SAL', 'default_vat_rate' => '22.00', 'effective_from' => '2028-01-01', 'status' => 'ACTIVE']);
    sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['status' => 'TERMINATED'])->save());

    sbInTenant($this->tenant, function (): void {
        $siteId = (string) Str::uuid();
        DB::table('construction_sites')->insert(['id' => $siteId, 'tenant_id' => $this->tenant->id, 'client_id' => $this->supplier->contact_id, 'code' => 'CS-1', 'name' => 'Site', 'address' => 'Via Po 1', 'status' => 'active', 'created_at' => now(), 'updated_at' => now()]);
        $subcontractor = Subcontractor::query()->create(['contact_id' => $this->supplier->contact_id, 'name' => 'Fornitore Bianchi Srl', 'status' => 'active']);
        $contract = Subcontract::query()->create(['construction_site_id' => $siteId, 'subcontractor_id' => $subcontractor->id, 'description' => 'Steel works', 'contract_amount' => '10000.00', 'status' => 'active']);
        SubcontractCertification::query()->create(['subcontract_id' => $contract->id, 'certified_on' => '2028-03-05', 'amount' => '1500.50', 'description' => 'SAL 1']);
        SubcontractCertification::query()->create(['subcontract_id' => $contract->id, 'certified_on' => '2028-03-25', 'amount' => '2000.00', 'description' => 'SAL 2']);
    });

    $preview = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs/preview', ['agreement_id' => $sal->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'])->assertOk()->json('data');
    expect($preview['line_count'])->toBe(2)
        ->and($preview['total_net'])->toBe('3500.50')
        ->and($preview['total_tax'])->toBe('770.11')
        ->and($preview['total_gross'])->toBe('4270.61');

    $run = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $sal->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true])->assertCreated()
        ->assertJsonPath('data.document_number', 'SAL2028/0001')
        ->json('data');
    expect($run['lines'][0]['source_kind'])->toBe('SAL_CERTIFICATION');

    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $sal->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'])->assertUnprocessable();
});
