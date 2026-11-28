<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\EquineVertical\Events\SyndicateInvoicesGenerated;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\SyndicateInvoice;
use Modules\HealthExpenses\Models\HealthExpense;
use Modules\Invoicing\Models\SalesInvoice;

require_once __DIR__.'/EquineSupport.php';

uses(RefreshDatabase::class);

/**
 * A horse of a 50 / 30 / 20 syndicate with a boarding expense of 1,000 and a farrier expense of 100, both with VAT 22 %.
 *
 * @return array{0: PatientDossier, 1: list<Contact>}
 */
function eqSyndicate(object $test, ?array $owners = null): array
{
    $horse = eqHorse($test);
    $owners ??= [eqOwner($test, 'Owner A'), eqOwner($test, 'Owner B'), eqOwner($test, 'Owner C')];
    eqShares($test, $horse, [[$owners[0], 50], [$owners[1], 30], [$owners[2], 20]]);
    $test->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'BOARDING', 'description' => 'January box boarding', 'expense_date' => '2027-01-05', 'amount_net' => 1000])->assertCreated();
    $test->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'FARRIER', 'description' => 'Shoeing', 'expense_date' => '2027-01-12', 'amount_net' => 100])->assertCreated();

    return [$horse, $owners];
}

test('the preview splits every unbilled expense between the owners by their shares', function (): void {
    eqSetUp($this);
    [$horse, $owners] = eqSyndicate($this);

    $response = $this->getJson(EQ_API.'/syndicate/preview?dossier_id='.$horse->id.'&from=2027-01-01&to=2027-01-31')
        ->assertOk()
        ->assertJsonPath('data.dossier_name', 'Stella di Monte')
        ->assertJsonCount(2, 'data.expenses')
        ->assertJsonPath('data.totals.net', '1100.00')
        ->assertJsonPath('data.totals.vat', '242.00')
        ->assertJsonPath('data.totals.gross', '1342.00');

    $perOwner = collect($response->json('data.totals.per_owner'))->keyBy('owner_customer_id');
    expect($perOwner[(string) $owners[0]->id]['net'])->toBe('550.00')
        ->and($perOwner[(string) $owners[1]->id]['net'])->toBe('330.00')
        ->and($perOwner[(string) $owners[2]->id]['net'])->toBe('220.00')
        ->and($perOwner[(string) $owners[0]->id]['gross'])->toBe('671.00');
});

test('the preview refuses a syndicate whose shares do not total 100 percent', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->getJson(EQ_API.'/syndicate/preview?dossier_id='.$horse->id.'&from=2027-01-01&to=2027-01-31')->assertUnprocessable()->assertJsonPath('code', 'shares_must_total_100');
});

test('one invoice per owner is generated, the expenses are marked as billed and a second run finds nothing', function (): void {
    eqSetUp($this);
    [$horse, $owners] = eqSyndicate($this);
    Event::fake([SyndicateInvoicesGenerated::class]);

    $response = $this->postJson(EQ_API.'/syndicate/invoices', ['dossier_id' => (string) $horse->id, 'from' => '2027-01-01', 'to' => '2027-01-31'])
        ->assertCreated()
        ->assertJsonCount(3, 'data.invoices')
        ->assertJsonPath('data.invoices.0.channel', 'FATTURAPA')
        ->assertJsonPath('data.invoices.0.net', '550.00');

    $invoiceIds = collect($response->json('data.invoices'))->pluck('invoice_id')->all();
    expect(SalesInvoice::query()->whereIn('id', $invoiceIds)->count())->toBe(3)
        ->and(SyndicateInvoice::query()->count())->toBe(3)
        ->and(BillableExpense::query()->whereNull('billed_at')->count())->toBe(0)
        ->and(round((float) SalesInvoice::query()->whereIn('id', $invoiceIds)->sum('total_net'), 2))->toBe(1100.0);
    Event::assertDispatched(SyndicateInvoicesGenerated::class);

    $this->postJson(EQ_API.'/syndicate/invoices', ['dossier_id' => (string) $horse->id, 'from' => '2027-01-01', 'to' => '2027-01-31'])->assertUnprocessable()->assertJsonPath('code', 'no_unbilled_expenses');
    $this->getJson(EQ_API.'/syndicate/preview?dossier_id='.$horse->id.'&from=2027-01-01&to=2027-01-31')->assertOk()->assertJsonCount(0, 'data.expenses');
});

test('only the expenses of the period are billed', function (): void {
    eqSetUp($this);
    [$horse] = eqSyndicate($this);
    $this->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'BOARDING', 'description' => 'February box boarding', 'expense_date' => '2027-02-05', 'amount_net' => 1000])->assertCreated();

    $this->postJson(EQ_API.'/syndicate/invoices', ['dossier_id' => (string) $horse->id, 'from' => '2027-01-01', 'to' => '2027-01-31'])->assertCreated();

    expect(BillableExpense::query()->whereNull('billed_at')->count())->toBe(1);
});

test('the split of an amount that does not divide evenly adds up to the cent', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);
    $owners = [eqOwner($this, 'Owner A'), eqOwner($this, 'Owner B'), eqOwner($this, 'Owner C')];
    $this->putJson(EQ_API.'/dossiers/'.$horse->id.'/shares', ['shares' => [
        ['owner_customer_id' => (string) $owners[0]->id, 'ownership_percentage' => '33.3333'],
        ['owner_customer_id' => (string) $owners[1]->id, 'ownership_percentage' => '33.3333'],
        ['owner_customer_id' => (string) $owners[2]->id, 'ownership_percentage' => '33.3334'],
    ]])->assertOk();
    $this->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'OTHER', 'description' => 'Transport', 'expense_date' => '2027-01-05', 'amount_net' => 100.01, 'vat_rate' => 0])->assertCreated();

    $totals = $this->getJson(EQ_API.'/syndicate/preview?dossier_id='.$horse->id.'&from=2027-01-01&to=2027-01-31')->assertOk()->json('data.totals');

    expect(round(array_sum(array_map('floatval', array_column($totals['per_owner'], 'net'))), 2))->toBe(100.01)
        ->and($totals['net'])->toBe('100.01');
});

test('the veterinary share of an Italian private individual is registered for the Sistema TS', function (): void {
    eqSetUp($this);
    $private = eqOwner($this, 'Private owner', ['company_name' => null, 'first_name' => 'Marco', 'last_name' => 'Bianchi', 'vat_number' => null, 'fiscal_code' => 'BNCMRC80A01H501Z']);
    $company = eqOwner($this, 'Company owner', ['vat_number' => 'IT01234567897']);
    $horse = eqHorse($this);
    eqShares($this, $horse, [[$private, 60], [$company, 40]]);
    $this->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'VETERINARY', 'description' => 'Ambulatory visit', 'expense_date' => '2027-01-10', 'amount_net' => 200])->assertCreated();

    $response = $this->postJson(EQ_API.'/syndicate/invoices', ['dossier_id' => (string) $horse->id, 'from' => '2027-01-01', 'to' => '2027-01-31'])->assertCreated();

    $flags = collect($response->json('data.invoices'))->keyBy('owner_customer_id');
    expect($flags[(string) $private->id]['health_expense_flag'])->toBeTrue()
        ->and($flags[(string) $company->id]['health_expense_flag'])->toBeFalse();
    $health = HealthExpense::query()->firstOrFail();
    expect($health->expense_type)->toBe('SV')->and((string) $health->amount)->toBe('146.40')->and($health->patient_fiscal_code)->toBe('BNCMRC80A01H501Z');
});

test('a Swiss horse is billed through the QR-bill channel in CHF', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this, ['jurisdiction' => 'CH']);
    [$a, $b] = [eqOwner($this, 'Besitzer A', ['country' => 'CH']), eqOwner($this, 'Besitzer B', ['country' => 'CH'])];
    eqShares($this, $horse, [[$a, 50], [$b, 50]]);
    $this->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'BOARDING', 'description' => 'Boarding', 'expense_date' => '2027-01-05', 'amount_net' => 1000])->assertCreated();

    $response = $this->postJson(EQ_API.'/syndicate/invoices', ['dossier_id' => (string) $horse->id, 'from' => '2027-01-01', 'to' => '2027-01-31'])
        ->assertCreated()
        ->assertJsonPath('data.invoices.0.channel', 'QR_BILL')
        ->assertJsonPath('data.invoices.0.vat', '40.50');

    expect(SalesInvoice::query()->whereKey($response->json('data.invoices.0.invoice_id'))->value('currency'))->toBe('CHF');
});

test('the expense amount must be positive and the period consistent', function (): void {
    eqSetUp($this);
    $horse = eqHorse($this);

    $this->postJson(EQ_API.'/syndicate/expenses', ['dossier_id' => (string) $horse->id, 'source' => 'BOARDING', 'description' => 'Free', 'expense_date' => '2027-01-05', 'amount_net' => 0])->assertUnprocessable()->assertJsonValidationErrors(['amount_net']);
    $this->getJson(EQ_API.'/syndicate/preview?dossier_id='.$horse->id.'&from=2027-02-01&to=2027-01-01')->assertUnprocessable()->assertJsonValidationErrors(['to']);
});
