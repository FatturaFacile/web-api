<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Models\AccountMapping;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Models\JournalLine;
use Modules\Treasury\Models\BankAccount;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const FXH_API = '/api/v1/fx-hedging';

/**
 * Builders of the FX hedging, securities and cash pooling tests (Mod 166). A company of a country (CH or IT) with its reporting currency and an open
 * fiscal calendar, an accountant signed in, the ledger accounts of every posting role mapped, and the global baseline of market rates:
 * EUR/CHF spot 0.95 with outright forwards 0.96 (90 days) and 0.97 (180 days), and USD/CHF spot 0.90, all dated 4 January 2027. The clock stands on
 * Monday 18 January 2027.
 */
function fxhSetUp(object $test, string $country = 'CH', string $currency = 'CHF', string $role = 'accountant', bool $mapAccounts = true): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create(['name' => 'Tesoreria '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Tesoreria Srl', 'country' => $country, 'default_currency' => $currency]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Tesoreria', 'legal_name' => 'Altra Tesoreria Srl', 'country' => 'IT', 'default_currency' => 'EUR']);

    foreach ([$test->tenant, $test->otherTenant] as $tenant) {
        fiscalCalendar($tenant, 2027);
    }

    fxhGlobalRates();
    $test->actor = treasuryActor($test, $role);
    $test->roleAccounts = [];

    if ($mapAccounts) {
        $test->roleAccounts = fxhMapAccounts($test->tenant);
    }
}

function fxhGlobalRates(): void
{
    $rows = [
        ['EUR', 'CHF', 0, '0.95000000', '0'],
        ['EUR', 'CHF', 90, '0.96000000', '0.01000000'],
        ['EUR', 'CHF', 180, '0.97000000', '0.02000000'],
        ['USD', 'CHF', 0, '0.90000000', '0'],
    ];

    foreach ($rows as [$base, $quote, $tenor, $rate, $points]) {
        DB::table('fxh_market_rates')->insert([
            'id' => (string) Str::uuid7(), 'tenant_id' => null, 'rate_date' => '2027-01-04', 'base_currency' => $base, 'quote_currency' => $quote, 'tenor_days' => $tenor,
            'rate' => $rate, 'swap_points' => $points, 'source' => 'seed', 'is_manual' => false, 'created_at' => now(), 'updated_at' => now(),
        ]);
    }
}

/**
 * One ledger account per posting role, mapped for the company.
 *
 * @return array<string, ChartOfAccount> role value => account
 */
function fxhMapAccounts(Tenant $tenant): array
{
    $accounts = [];

    foreach (HedgingAccountRole::cases() as $index => $role) {
        $account = treasuryAccount($tenant, sprintf('9%03d', $index + 1), $role->value);
        ChartOfAccount::withoutGlobalScopes()->whereKey($account->id)->update(['currency' => $tenant->default_currency]);
        treasuryInTenant($tenant, fn () => AccountMapping::query()->create(['role' => $role->value, 'account_id' => (string) $account->id]));
        $accounts[$role->value] = $account;
    }

    return $accounts;
}

/** A ledger account of the company in its reporting currency. */
function fxhLedger(Tenant $tenant, string $code, string $name): ChartOfAccount
{
    $account = treasuryAccount($tenant, $code, $name);
    ChartOfAccount::withoutGlobalScopes()->whereKey($account->id)->update(['currency' => $tenant->default_currency]);

    return $account;
}

function fxhCompany(Tenant $tenant, string $code, string $country): string
{
    $id = (string) Str::uuid7();
    DB::table('companies')->insert([
        'id' => $id, 'tenant_id' => $tenant->id, 'code' => $code, 'legal_name' => 'Company '.$code, 'country' => $country, 'currency' => 'CHF', 'created_at' => now(), 'updated_at' => now(),
    ]);

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fxhBank(object $test, string $iban, string $currency, string $balance, array $overrides = []): BankAccount
{
    return treasuryBank($test->tenant, $iban, null, array_merge(['currency' => $currency, 'current_balance' => $balance, 'available_balance' => $balance, 'opening_balance' => $balance], $overrides));
}

function fxhContact(object $test, string $type = 'supplier'): Contact
{
    return treasuryInTenant($test->tenant, fn (): Contact => Contact::create(['tenant_id' => $test->tenant->id, 'company_name' => ucfirst($type).' '.Str::random(4), 'email' => Str::random(6).'@example.com', 'type' => $type, 'country' => 'IT']));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fxhSupplierInvoice(object $test, string $amount, string $currency = 'EUR', array $overrides = []): string
{
    return (string) treasurySupplierInvoice($test->tenant, fxhContact($test), 'SI-'.Str::random(5), $amount, array_merge(['currency' => $currency], $overrides))->id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fxhCustomerInvoice(object $test, string $gross, string $currency = 'EUR', array $overrides = []): string
{
    $id = (string) Str::uuid7();
    DB::table('invoices')->insert(array_merge([
        'id' => $id, 'tenant_id' => $test->tenant->id, 'contact_id' => fxhContact($test, 'customer')->id, 'invoice_number' => 'CI-'.Str::random(5), 'date' => '2027-01-05',
        'due_date' => '2027-02-04', 'currency' => $currency, 'total_net' => $gross, 'total_gross' => $gross, 'total_paid' => 0, 'payment_status' => 'unpaid', 'status' => 'posted',
        'jurisdiction' => 'CH', 'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fxhSalesOrder(object $test, string $gross, string $currency = 'EUR', array $overrides = []): string
{
    $id = (string) Str::uuid7();
    DB::table('sales_orders')->insert(array_merge([
        'id' => $id, 'tenant_id' => $test->tenant->id, 'contact_id' => fxhContact($test, 'customer')->id, 'order_number' => 'SO-'.Str::random(5), 'date' => '2027-01-05',
        'currency' => $currency, 'total_net' => $gross, 'total_gross' => $gross, 'status' => 'confirmed', 'confirmed_delivery_date' => '2027-02-15', 'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fxhPurchaseOrder(object $test, string $gross, string $currency = 'EUR', array $overrides = []): string
{
    $id = (string) Str::uuid7();
    DB::table('purchase_orders')->insert(array_merge([
        'id' => $id, 'tenant_id' => $test->tenant->id, 'supplier_id' => fxhContact($test)->id, 'order_number' => 'PO-'.Str::random(5), 'date' => '2027-01-05',
        'currency' => $currency, 'total_net' => $gross, 'total_gross' => $gross, 'status' => 'confirmed', 'promised_delivery_date' => '2027-03-10', 'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    return $id;
}

/**
 * A forward that buys 100,000 EUR against CHF at 0.95 maturing on 17 July 2027 (180 days from the clock).
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fxhContractPayload(array $overrides = []): array
{
    return array_merge([
        'instrument_type' => 'fx_forward_outright', 'hedge_purpose' => 'cash_flow_hedge', 'buy_currency' => 'EUR', 'sell_currency' => 'CHF', 'notional_amount' => '100000',
        'forward_strike_rate' => '0.95', 'spot_rate_at_inception' => '0.94', 'swap_points' => '0.01', 'trade_date' => '2027-01-04', 'value_date' => '2027-01-06',
        'maturity_date' => '2027-07-17', 'bank_counterparty_name' => 'UBS Switzerland AG', 'hedged_item_description' => 'Purchases of components from the Italian supplier',
        'hedge_documentation' => 'Hedge of the EUR payables of the second quarter',
    ], $overrides);
}

/**
 * Creates and activates a contract through the API and returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function fxhActiveContract(object $test, array $overrides = []): string
{
    $id = (string) $test->postJson(FXH_API.'/contracts', fxhContractPayload($overrides))->assertCreated()->json('data.id');
    $test->postJson(FXH_API.'/contracts/'.$id.'/activate')->assertOk();

    return $id;
}

/**
 * Debit and credit totals of the lines of a journal entry of a source.
 *
 * @return array{0: string, 1: string, 2: int}
 */
function fxhJournalTotals(string $sourceType, string $sourceId): array
{
    $entry = JournalEntry::withoutGlobalScopes()->where('source_document_type', $sourceType)->where('source_document_id', $sourceId)->firstOrFail();
    $lines = JournalLine::withoutGlobalScopes()->where('journal_entry_id', $entry->id)->get();
    $debit = '0';
    $credit = '0';

    foreach ($lines as $line) {
        $debit = bcadd($debit, (string) $line->debit_amount, 2);
        $credit = bcadd($credit, (string) $line->credit_amount, 2);
    }

    return [$debit, $credit, $lines->count()];
}

/**
 * Balance of the lines of an entry as returned by the API: [total debit, total credit].
 *
 * @param  array<int, array{debit: string, credit: string}>  $lines
 * @return array{0: string, 1: string}
 */
function fxhLineTotals(array $lines): array
{
    $debit = '0';
    $credit = '0';

    foreach ($lines as $line) {
        $debit = bcadd($debit, $line['debit'], 2);
        $credit = bcadd($credit, $line['credit'], 2);
    }

    return [$debit, $credit];
}
