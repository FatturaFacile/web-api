<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Services\SelfBillingDocumentRenderer;
use Modules\SupplierPortal\SelfBilling\Services\SwissRateGuard;
use Modules\SwissFiscal\Domain\Services\PaymentReference;
use Tests\Support\SelfBillingFixtures;

require_once __DIR__.'/../../../Support/self_billing_helpers.php';

beforeEach(function (): void {
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2028-03-15 08:00:00');
    $this->tenant = SelfBillingFixtures::tenant('CH');
    $this->accountant = SelfBillingFixtures::member($this->tenant, 'accountant');
    $this->supplier = SelfBillingFixtures::supplier($this->tenant, 'CH');
    $this->agreement = SelfBillingFixtures::agreement($this->tenant, $this->supplier, 'CH');
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * Receipts in CHF: 100.00 at 8.10 %, 200.00 at 2.60 %, 50.00 at 3.80 %.
 */
function sbSwissReceipt(mixed $test, string $date = '2028-03-10'): void
{
    SelfBillingFixtures::receipt($test->tenant, $test->supplier, [
        ['qty' => '10', 'price' => '10.0000', 'rate' => '8.10', 'description' => 'Metallbau Arbeiten'],
        ['qty' => '4', 'price' => '50.0000', 'rate' => '2.60', 'description' => 'Verpflegung'],
        ['qty' => '1', 'price' => '50.0000', 'rate' => '3.80', 'description' => 'Uebernachtung'],
    ], $date, 'CHF');
}

/**
 * @return array<string, mixed> the run as the API returns it
 */
function sbGenerateSwiss(mixed $test, array $overrides = []): array
{
    return sbAs($test->accountant, $test->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $test->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31', 'generate' => true, ...$overrides])->assertCreated()->json('data');
}

/**
 * The HTML the PDF is printed from, in the language of the document.
 *
 * @param  array<string, mixed>  $structured
 */
function sbRenderedHtml(array $structured): string
{
    $generator = new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return view($view, $data)->render();
        }
    };

    return (new SelfBillingDocumentRenderer($generator))->pdf($structured);
}

test('the Swiss credit document states the procedure, the parties, the VAT per configured rate and the totals', function (): void {
    sbSwissReceipt($this);

    $run = sbGenerateSwiss($this);

    expect($run['status'])->toBe('GENERATED')
        ->and($run['fiscal_regime'])->toBe('CH')
        ->and($run['document_type'])->toBeNull()
        ->and($run['sdi'])->toBeNull()
        ->and($run['document_number'])->toBe('AF2028/0001')
        ->and(array_column($run['vat_breakdown'], 'rate'))->toBe(['2.60', '3.80', '8.10'])
        ->and($run['total_net'])->toBe('350.00')
        ->and($run['total_tax'])->toBe('15.20')
        ->and($run['total_gross'])->toBe('365.20');

    $document = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$run['id']}/download/json")->assertOk()->json();

    expect($document)->toMatchArray(['document_kind' => 'SELF_BILLING_CREDIT_NOTE', 'procedure' => 'GUTSCHRIFTSVERFAHREN', 'number' => 'AF2028/0001', 'date' => '2028-03-15', 'currency' => 'CHF', 'language' => 'de'])
        ->and($document['legal']['article'])->toBe('27')
        ->and($document['legal']['statement'])->toContain('Gutschriftsverfahren')->toContain('Art. 27 MWSTG')->toContain('Rossi Werkstatt AG')->toContain('Meier Metallbau GmbH')->toContain($this->agreement->agreement_number)
        ->and($document['supplier'])->toMatchArray(['name' => 'Meier Metallbau GmbH', 'uid' => 'CHE-116.281.710', 'street' => 'Industriestrasse 5', 'postal_code' => '8005', 'city' => 'Zürich', 'country' => 'CH'])
        ->and($document['issuer'])->toMatchArray(['name' => 'Rossi Werkstatt AG', 'uid' => 'CHE-109.322.551', 'city' => 'Lugano'])
        ->and($document['period'])->toBe(['from' => '2028-03-01', 'to' => '2028-03-31'])
        ->and($document['performance_date'])->toBe('2028-03-10')
        ->and($document['lines'])->toHaveCount(3)
        ->and($document['totals'])->toBe(['net' => '350.00', 'tax' => '15.20', 'gross' => '365.20'])
        ->and($document['payment']['due_date'])->toBe('2028-04-14');

    $xml = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$run['id']}/download/xml")->assertOk()->getContent();
    $parsed = simplexml_load_string($xml);
    expect($parsed->getName())->toBe('SelfBillingDocument')
        ->and((string) $parsed->Totals->Gross)->toBe('365.20')
        ->and((string) $parsed->Legal->Article)->toBe('27')
        ->and(count($parsed->VatBreakdown->VatRate))->toBe(3)
        ->and(substr(sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$run['id']}/download/pdf")->assertOk()->getContent(), 0, 4))->toBe('%PDF');

    // Issuing a Swiss document publishes it: nothing goes to SDI.
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$run['id']}/issue")->assertOk()->assertJsonPath('data.status', 'ISSUED')->assertJsonPath('data.sdi', null);
});

test('the statutory wording is printed in the language of the supplier: Italian, German, French and English', function (): void {
    $expected = [
        'it' => ['statement' => 'procedura di accredito (Gutschriftsverfahren, art. 27 LIVA)', 'uid' => 'IDI: CHE-116.281.710 IVA', 'liability' => "L'IVA è esposta come su una fattura del prestatore", 'title' => 'Nota di accredito'],
        'de' => ['statement' => 'Gutschriftsverfahren nach Art. 27 MWSTG', 'uid' => 'UID: CHE-116.281.710 MWST', 'liability' => 'Die Mehrwertsteuer wird wie auf einer Rechnung des Leistungserbringers ausgewiesen', 'title' => 'Gutschrift'],
        'fr' => ['statement' => 'procédure de note de crédit (Gutschriftsverfahren, art. 27 LTVA)', 'uid' => 'IDE: CHE-116.281.710 TVA', 'liability' => 'La TVA est indiquée comme sur une facture du prestataire', 'title' => 'Note de crédit'],
        'en' => ['statement' => 'self-billing procedure (Gutschriftsverfahren, Art. 27 of the VAT Act)', 'uid' => 'UID: CHE-116.281.710 VAT', 'liability' => 'The VAT is shown as on an invoice of the supplier', 'title' => 'Credit note'],
    ];

    foreach ($expected as $language => $wording) {
        sbSwissReceipt($this, '2028-03-1'.array_search($language, array_keys($expected), true));
        sbInTenant($this->tenant, fn () => $this->agreement->forceFill(['document_language' => $language])->save());

        $run = sbGenerateSwiss($this);
        $document = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$run['id']}/download/json")->assertOk()->json();
        $html = html_entity_decode(sbRenderedHtml($document), ENT_QUOTES | ENT_HTML5);

        expect($run['document_language'])->toBe($language)
            ->and($document['language'])->toBe($language)
            ->and($document['legal']['statement'])->toContain($wording['statement'])->toContain('Meier Metallbau GmbH')
            ->and($html)->toContain($wording['statement'])
            ->and($html)->toContain($wording['uid'])
            ->and($html)->toContain($wording['liability'])
            ->and($html)->toContain($wording['title'])
            ->and($html)->toContain('Industriestrasse 5')
            ->and($html)->toContain('8.1 %')
            ->and($html)->toContain('365.20');
    }
});

test('Swiss amounts are printed with an apostrophe as thousands separator', function (): void {
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '100', 'price' => '10.0000', 'rate' => '8.10', 'description' => 'Grosse Lieferung']], '2028-03-10', 'CHF');

    $run = sbGenerateSwiss($this);
    $document = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$run['id']}/download/json")->json();

    expect($run['total_gross'])->toBe('1081.00')
        ->and(html_entity_decode(sbRenderedHtml($document), ENT_QUOTES | ENT_HTML5))->toContain("1'081.00")->toContain("1'000.00");
});

test('a VAT rate the company did not configure is refused', function (): void {
    SelfBillingFixtures::receipt($this->tenant, $this->supplier, [['qty' => '1', 'price' => '100.0000', 'rate' => '5.00']], '2028-03-10', 'CHF');

    $detail = sbAs($this->accountant, $this->tenant)->postJson(SB_BASE.'/runs', ['agreement_id' => $this->agreement->id, 'period_from' => '2028-03-01', 'period_to' => '2028-03-31'])
        ->assertUnprocessable()
        ->json('detail');

    expect($detail)->toContain('5.00');
});

test('the allowed rates are the statutory ones in force on the document date, read from the Swiss VAT catalogue', function (): void {
    $guard = app(SwissRateGuard::class);

    $current = $guard->configuredRates((string) $this->tenant->id, CarbonImmutable::parse('2028-03-15'));
    $former = $guard->configuredRates((string) $this->tenant->id, CarbonImmutable::parse('2023-06-01'));

    expect($current)->toContain('8.10', '2.60', '3.80', '0.00')->not->toContain('7.70')
        ->and($former)->toContain('7.70', '2.50', '3.70')->not->toContain('8.10');
});

test('the payment reference follows the bank details of the supplier: QR reference with a QR-IBAN, creditor reference with an IBAN', function (): void {
    sbInTenant($this->tenant, fn () => Contact::query()->findOrFail($this->supplier->contact_id)->update(['qr_iban' => 'CH4431999123000889012', 'iban' => 'CH9300762011623852957']));
    sbSwissReceipt($this, '2028-03-10');
    $qr = sbGenerateSwiss($this);
    $document = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$qr['id']}/download/json")->json();

    expect($document['payment']['reference_type'])->toBe('QRR')
        ->and($document['payment']['qr_iban'])->toBe('CH4431999123000889012')
        ->and(PaymentReference::isValidQrReference($document['payment']['reference']))->toBeTrue()
        ->and($qr['payment_reference'])->toBe($document['payment']['reference']);

    sbInTenant($this->tenant, fn () => Contact::query()->findOrFail($this->supplier->contact_id)->update(['qr_iban' => null]));
    sbSwissReceipt($this, '2028-03-11');
    $scor = sbGenerateSwiss($this);
    $document = sbAs($this->accountant, $this->tenant)->get(SB_BASE."/runs/{$scor['id']}/download/json")->json();

    expect($document['payment']['reference_type'])->toBe('SCOR')
        ->and($document['payment']['iban'])->toBe('CH9300762011623852957')
        ->and(PaymentReference::isValidCreditorReference($document['payment']['reference']))->toBeTrue()
        ->and($document['payment']['reference'])->not->toBe($qr['payment_reference']);
});

test('files are stored under a path that carries the company, the supplier and the run', function (): void {
    sbSwissReceipt($this);
    $run = sbGenerateSwiss($this);

    $stored = sbInTenant($this->tenant, fn () => SelfBillingRun::query()->findOrFail($run['id']));
    $directory = "self-billing/{$this->tenant->id}/{$this->supplier->id}/{$run['id']}/";

    expect($stored->xml_path)->toStartWith($directory)
        ->and($stored->pdf_path)->toStartWith($directory)
        ->and($stored->json_path)->toStartWith($directory)
        ->and($stored->xml_sha256)->toBe(hash('sha256', Storage::disk('local')->get($stored->xml_path)));

    Storage::disk('local')->assertExists([$stored->xml_path, $stored->pdf_path, $stored->json_path]);
});

test('a Swiss document that was issued can be cancelled: the supplier no longer sees it and its number stays used', function (): void {
    sbSwissReceipt($this);
    $run = sbGenerateSwiss($this);
    $token = SelfBillingFixtures::portalToken($this->tenant, $this->supplier);
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$run['id']}/issue")->assertOk();

    sbPortal($token)->getJson(SB_PORTAL.'/documents')->assertOk()->assertJsonCount(1, 'data');
    sbAs($this->accountant, $this->tenant)->postJson(SB_BASE."/runs/{$run['id']}/cancel", ['reason' => 'Wrong period'])->assertOk()
        ->assertJsonPath('data.status', 'CANCELLED')
        ->assertJsonPath('data.document_number', 'AF2028/0001');
    sbPortal($token)->getJson(SB_PORTAL.'/documents')->assertOk()->assertJsonCount(0, 'data');

    sbSwissReceipt($this, '2028-03-12');
    sbGenerateSwiss($this);
    expect(sbInTenant($this->tenant, fn () => SelfBillingRun::query()->where('status', 'GENERATED')->value('document_number')))->toBe('AF2028/0002');
});
