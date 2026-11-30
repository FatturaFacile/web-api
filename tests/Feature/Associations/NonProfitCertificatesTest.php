<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\Donation;
use Modules\Associations\Models\Donor;
use Modules\Associations\Models\DonorTaxCertificate;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    associationsSetUp($this);
    $this->tenant->update(['fiscal_code' => '97123450155', 'legal_name' => 'APS Alfa']);
    actAs($this, 'secretary');
    $this->year = (int) now()->year;
    $this->app->instance(PdfGenerator::class, new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return '%PDF-fake '.$view.' deductible='.($data['certificate']->total_deductible_amount ?? '').' excluded='.json_encode($data['excluded'] ?? []);
        }
    });
});

afterEach(fn () => associationsTearDown());

function gift(Donor $donor, string $amount, string $channel = 'bank_transfer', array $attributes = []): Donation
{
    $cash = $channel === 'cash';

    return Donation::factory()->create([
        'donor_id' => $donor->id,
        'amount' => $amount,
        'received_on' => now()->startOfYear()->addDays(10)->toDateString(),
        'payment_channel' => $channel,
        'payment_method' => $cash ? 'cash' : 'bank',
        'is_tax_deductible' => ! $cash,
        'non_deductible_reason' => $cash ? 'cash_not_traceable_art_83' : null,
        ...$attributes,
    ]);
}

test('the preview lists deductible and non-deductible totals per donor', function (): void {
    $donor = Donor::factory()->create(['name' => 'Anna Rossi']);
    gift($donor, '100.00');
    gift($donor, '40.00');
    gift($donor, '25.00', 'cash');
    gift(Donor::factory()->create(['name' => 'Bruno Neri']), '30.00', 'cash');
    gift(Donor::factory()->create(['name' => 'Carla Gialli', 'tax_code' => null]), '70.00');

    $rows = collect($this->getJson("/api/v1/associations/nonprofit/certificates/preview?year={$this->year}")->assertOk()->json('data'))->keyBy('donor_name');

    expect($rows['Anna Rossi']['total_deductible_amount'])->toBe('140.00')
        ->and($rows['Anna Rossi']['total_non_deductible_amount'])->toBe('25.00')
        ->and($rows['Anna Rossi']['donations_count'])->toBe(3)
        ->and($rows['Anna Rossi']['can_issue'])->toBeTrue()
        ->and($rows['Bruno Neri']['can_issue'])->toBeFalse()
        ->and($rows['Carla Gialli']['missing_tax_code'])->toBeTrue();
});

test('issuing the certificates of the year gives one numbered certificate per donor and marks the donations', function (): void {
    $anna = Donor::factory()->create(['name' => 'Anna Rossi']);
    $first = gift($anna, '100.00');
    $cash = gift($anna, '25.00', 'cash');
    gift(Donor::factory()->create(['name' => 'Bruno Neri']), '30.00', 'cash');
    gift(Donor::factory()->create(['name' => 'Carla Gialli', 'tax_code' => null]), '70.00');

    $response = $this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->assertCreated();
    $issued = $response->json('data');
    $skipped = collect($response->json('meta.skipped'))->pluck('reason')->sort()->values()->all();

    expect($issued)->toHaveCount(1)
        ->and($issued[0]['certificate_number'])->toBe(sprintf('CERT-%d-0001', $this->year))
        ->and($issued[0]['jurisdiction'])->toBe('IT')
        ->and($issued[0]['total_deductible_amount'])->toBe('100.00')
        ->and($issued[0]['total_non_deductible_amount'])->toBe('25.00')
        ->and($skipped)->toBe(['nothing_deductible', 'tax_code_missing'])
        ->and($first->refresh()->certificate_id)->toBe($issued[0]['id'])
        ->and($first->tax_receipt_issued_at)->not->toBeNull()
        ->and($cash->refresh()->certificate_id)->toBe($issued[0]['id']);

    // A donation is certified once: the second run finds nothing new for this donor.
    expect($this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->assertCreated()->json('data'))->toBe([]);
});

test('the Italian certificate states the traceable payments and lists the cash apart', function (): void {
    $anna = Donor::factory()->create();
    gift($anna, '100.00');
    gift($anna, '25.00', 'cash');
    $certificate = $this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->json('data.0');

    $pdf = $this->get("/api/v1/associations/nonprofit/certificates/{$certificate['id']}/pdf")->assertOk();

    expect($pdf->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($pdf->getContent())->toContain('associations::pdf.certificate-it')
        ->and($pdf->getContent())->toContain('deductible=100.00')
        ->and($pdf->getContent())->toContain('cash_not_traceable_art_83');
});

test('the Swiss certificate uses its own template and counts the cash', function (): void {
    AssociationSetting::current()->update(['jurisdiction' => 'CH', 'tax_exempt_reference' => 'Steueramt TI 2020/114']);
    $anna = Donor::factory()->create(['tax_code' => null]);
    gift($anna, '60.00', 'bank_transfer', ['is_tax_deductible' => true]);
    gift($anna, '40.00', 'cash', ['is_tax_deductible' => true, 'non_deductible_reason' => null]);
    $certificate = $this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->assertCreated()->json('data.0');

    expect($certificate['jurisdiction'])->toBe('CH')->and($certificate['total_deductible_amount'])->toBe('100.00');
    expect($this->get("/api/v1/associations/nonprofit/certificates/{$certificate['id']}/pdf")->getContent())->toContain('associations::pdf.certificate-ch');
});

test('cancelling a certificate keeps its number and frees the donations for a new one', function (): void {
    $donation = gift(Donor::factory()->create(), '100.00');
    $certificate = $this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->json('data.0');

    $this->postJson("/api/v1/associations/nonprofit/certificates/{$certificate['id']}/cancel", ['reason' => 'Wrong address'])->assertOk();
    $this->postJson("/api/v1/associations/nonprofit/certificates/{$certificate['id']}/cancel", ['reason' => 'Again'])->assertConflict();

    expect($donation->refresh()->certificate_id)->toBeNull();

    $second = $this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->json('data.0');

    expect($second['certificate_number'])->toBe(sprintf('CERT-%d-0002', $this->year))
        ->and(DonorTaxCertificate::query()->count())->toBe(2);
});

test('the communication to the Agenzia delle Entrate lists the traceable donations with a tax code', function (): void {
    $anna = Donor::factory()->create(['tax_code' => 'RSSNNA80A41F205X']);
    gift($anna, '100.00');
    gift($anna, '25.00', 'cash');
    gift(Donor::factory()->create(['tax_code' => null]), '70.00');

    $response = $this->get("/api/v1/associations/nonprofit/ade-donations/{$this->year}")->assertOk();
    $xml = simplexml_load_string((string) $response->getContent());

    expect($xml->Intestazione->CodiceFiscaleEnte)->toBeInstanceOf(SimpleXMLElement::class)
        ->and((string) $xml->Intestazione->CodiceFiscaleEnte)->toBe('97123450155')
        ->and((string) $xml->Intestazione->NumeroErogazioni)->toBe('1')
        ->and((string) $xml->Intestazione->ImportoTotale)->toBe('100.00')
        ->and((string) $xml->Intestazione->ErogazioniEscluse)->toBe('2')
        ->and((string) $xml->Erogazioni->Erogante->CodiceFiscale)->toBe('RSSNNA80A41F205X');
});

test('the communication to the Agenzia delle Entrate is only for Italian bodies', function (): void {
    AssociationSetting::current()->update(['jurisdiction' => 'CH']);

    $this->get("/api/v1/associations/nonprofit/ade-donations/{$this->year}")->assertUnprocessable();
});

test('a secretary of another company cannot read or print the certificates of this one', function (): void {
    gift(Donor::factory()->create(), '100.00');
    $certificate = $this->postJson('/api/v1/associations/nonprofit/certificates', ['year' => $this->year])->json('data.0');

    actAs($this, 'secretary', [], $this->otherTenant);

    $this->get("/api/v1/associations/nonprofit/certificates/{$certificate['id']}/pdf")->assertNotFound();
    expect($this->getJson('/api/v1/associations/nonprofit/certificates')->json('data'))->toBe([]);
});
