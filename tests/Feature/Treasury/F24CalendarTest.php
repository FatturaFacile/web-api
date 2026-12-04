<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Carbon\CarbonImmutable;
use Database\Seeders\TreasuryBankingReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Services\F24\F24DeadlineCalendar;

require_once __DIR__.'/TreasurySupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    treasurySetUp($this);
    app(TreasuryBankingReferenceSeeder::class)->run();
});

/**
 * @return array<string, mixed>
 */
function calendarDelegationPayload(string $paymentDate): array
{
    return [
        'taxpayer_fiscal_code' => 'RSSMRA85T10A562S', 'taxpayer_name' => 'Rossi', 'taxpayer_first_name' => 'Mario', 'payment_date' => $paymentDate,
        'lines' => [
            ['section' => 'erario', 'tax_code' => '1040', 'reference_year' => '2027', 'debit_amount' => '1000.00', 'credit_amount' => '0'],
            ['section' => 'erario', 'tax_code' => '6099', 'reference_year' => '2027', 'debit_amount' => '0', 'credit_amount' => '250.50'],
        ],
    ];
}

test('Easter and the Italian holidays are known', function (): void {
    $calendar = new F24DeadlineCalendar;

    expect($calendar->easter(2027)->toDateString())->toBe('2027-03-28')
        ->and($calendar->easter(2026)->toDateString())->toBe('2026-04-05')
        ->and($calendar->isHoliday(CarbonImmutable::parse('2027-03-29')))->toBeTrue()
        ->and($calendar->isHoliday(CarbonImmutable::parse('2027-08-15')))->toBeTrue()
        ->and($calendar->isHoliday(CarbonImmutable::parse('2027-03-30')))->toBeFalse();
});

test('a deadline on a weekend or a holiday moves to the next working day', function (): void {
    $calendar = new F24DeadlineCalendar;

    // 16 Oct 2027 is a Saturday, 16 Aug 2027 a Monday (but the quarterly VAT date is the 20th, a Friday).
    expect($calendar->nextWorkingDay(CarbonImmutable::parse('2027-10-16'))->toDateString())->toBe('2027-10-18')
        ->and($calendar->nextWorkingDay(CarbonImmutable::parse('2027-03-28'))->toDateString())->toBe('2027-03-30')
        ->and($calendar->nextWorkingDay(CarbonImmutable::parse('2027-12-24'))->toDateString())->toBe('2027-12-24')
        ->and($calendar->nextWorkingDay(CarbonImmutable::parse('2027-12-25'))->toDateString())->toBe('2027-12-27');
});

test('the year holds the monthly, quarterly, annual and stamp duty deadlines in date order', function (): void {
    $deadlines = collect((new F24DeadlineCalendar)->forYear(2027));

    expect($deadlines->where('kind', 'vat_monthly'))->toHaveCount(12)
        ->and($deadlines->where('kind', 'withholding'))->toHaveCount(12)
        ->and($deadlines->where('kind', 'vat_quarterly'))->toHaveCount(3)
        ->and($deadlines->where('kind', 'stamp_duty_einvoice'))->toHaveCount(4)
        ->and($deadlines->pluck('due_date')->all())->toBe($deadlines->pluck('due_date')->sort()->values()->all());

    $januaryVat = $deadlines->firstWhere('key', 'vat_monthly:2026-12');
    expect($januaryVat['tax_codes'])->toBe(['6012'])->and($januaryVat['nominal_date'])->toBe('2027-01-16');
    expect($deadlines->firstWhere('key', 'vat_advance:2027')['due_date'])->toBe('2027-12-27');
    expect($deadlines->firstWhere('key', 'income_tax_first_advance:2027')['nominal_date'])->toBe('2027-06-30');
});

test('the deadlines endpoint lists the year with labels and the delegations paid on each date', function (): void {
    $due = collect((new F24DeadlineCalendar)->forYear(2027))->firstWhere('key', 'vat_advance:2027')['due_date'];
    $id = $this->postJson('/api/v1/treasury/f24/delegations', calendarDelegationPayload($due))->assertCreated()->json('data.id');

    $deadlines = collect($this->getJson('/api/v1/treasury/f24/deadlines?year=2027')->assertOk()->json('data'));
    $advance = $deadlines->firstWhere('key', 'vat_advance:2027');

    expect($advance['label'])->not->toContain('f24_deadlines')
        ->and($advance['delegations'])->toHaveCount(1)
        ->and($advance['delegations'][0]['id'])->toBe($id)
        ->and($advance['delegations'][0]['status'])->toBe('draft');
});

test('a past deadline is overdue until its delegations are paid', function (): void {
    $this->travelTo(CarbonImmutable::parse('2027-07-10'));
    $june = collect((new F24DeadlineCalendar)->forYear(2027))->firstWhere('key', 'income_tax_first_advance:2027');

    $overdue = collect($this->getJson('/api/v1/treasury/f24/deadlines?year=2027')->json('data'))->firstWhere('key', 'income_tax_first_advance:2027');
    expect($overdue['overdue'])->toBeTrue();

    $id = $this->postJson('/api/v1/treasury/f24/delegations', calendarDelegationPayload($june['due_date']))->assertCreated()->json('data.id');
    F24Delegation::query()->whereKey($id)->update(['status' => F24Delegation::PAID]);

    $settled = collect($this->getJson('/api/v1/treasury/f24/deadlines?year=2027')->json('data'))->firstWhere('key', 'income_tax_first_advance:2027');
    expect($settled['overdue'])->toBeFalse();
});

test('the year must be reasonable', function (): void {

    $this->getJson('/api/v1/treasury/f24/deadlines?year=1800')->assertUnprocessable()->assertJsonValidationErrors(['year']);
});

test('the delegation summary PDF groups the lines by section with exact totals', function (): void {
    $captured = [];
    $this->app->instance(PdfGenerator::class, new class($captured) implements PdfGenerator
    {
        public function __construct(private array &$captured) {}

        public function render(string $view, array $data = []): string
        {
            $this->captured = ['view' => $view, 'sections' => $data['sections'], 'total' => $data['delegation']->total_payable];

            return '%PDF-fake';
        }
    });
    $id = $this->postJson('/api/v1/treasury/f24/delegations', calendarDelegationPayload('2027-06-30'))->assertCreated()->json('data.id');

    $response = $this->get("/api/v1/treasury/f24/delegations/{$id}/pdf")->assertOk();

    expect($response->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($captured['view'])->toBe('documents.f24-summary')
        ->and($captured['sections']['erario']['debit'])->toBe('1000.00')
        ->and($captured['sections']['erario']['credit'])->toBe('250.50')
        ->and((string) $captured['total'])->toBe('749.50');
});

test('the summary view renders the notice and the lines', function (): void {
    $id = $this->postJson('/api/v1/treasury/f24/delegations', calendarDelegationPayload('2027-06-30'))->json('data.id');
    $delegation = F24Delegation::query()->with('lines')->findOrFail($id);

    $html = view('documents.f24-summary', ['tenant' => null, 'delegation' => $delegation, 'sections' => ['erario' => ['lines' => [['tax_code' => '1040', 'institution_code' => null, 'reference_number' => null, 'installment' => null, 'reference_period' => null, 'reference_year' => '2027', 'debit_amount' => '1000.00', 'credit_amount' => '0']], 'debit' => '1000.00', 'credit' => '0.00']]])->render();

    expect($html)->toContain('1040')->and($html)->toContain('RSSMRA85T10A562S');
});

test('another company cannot download the summary of a delegation', function (): void {
    $id = $this->postJson('/api/v1/treasury/f24/delegations', calendarDelegationPayload('2027-06-30'))->json('data.id');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->get("/api/v1/treasury/f24/delegations/{$id}/pdf")->assertNotFound();
});
