<?php

declare(strict_types=1);

use Database\Seeders\BillsPortfolioReferenceSeeder;
use Modules\GeneralLedger\Models\JournalLine;

require_once __DIR__.'/../CollectionRemittances/CollectionSupport.php';

const BP_API = '/api/v1/bills-portfolio';

/**
 * An Italian company with an open fiscal calendar, an accountant signed in, a bank account linked to the ledger account 1001 and a customer
 * (the collection remittances support), plus the stamp duty rules and the account defaults of the reference seeder.
 */
function bpSetUp(object $test): void
{
    crfSetUp($test);
    $test->seed(BillsPortfolioReferenceSeeder::class);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function bpEffectPayload(object $test, array $overrides = []): array
{
    return array_merge([
        'effect_type' => 'PAGHERO', 'effect_number' => 'PG-'.random_int(1000, 9999), 'issue_date' => now()->toDateString(), 'due_date' => now()->addDays(60)->toDateString(),
        'amount' => '1000.00', 'customer_id' => $test->customer->id, 'drawee_name' => 'Cliente Alfa Spa', 'stamp_duty_declared' => '12.00',
    ], $overrides);
}

/**
 * Registers an effect through the API and returns its resource.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function bpRegister(object $test, array $overrides = []): array
{
    return $test->postJson(BP_API.'/effects', bpEffectPayload($test, $overrides))->assertCreated()->json('data');
}

/**
 * A registered effect covering one open installment of a posted invoice; returns [effect, installment id].
 *
 * @return array{0: array<string, mixed>, 1: string}
 */
function bpCoveringEffect(object $test, string $invoice = 'FT-475', string $amount = '1000.00', array $overrides = []): array
{
    [$installment] = crfInvoice($test, $invoice, [[now()->addDays(60)->toDateString(), $amount]]);
    $effect = bpRegister($test, array_merge(['amount' => $amount, 'allocations' => [['invoice_installment_id' => $installment, 'amount' => $amount]]], $overrides));

    return [$effect, $installment];
}

/**
 * Debit and credit totals of a journal entry, as decimal strings.
 *
 * @return array{0: string, 1: string}
 */
function bpEntryTotals(string $journalEntryId): array
{
    $debit = '0.0000';
    $credit = '0.0000';

    foreach (JournalLine::withoutGlobalScopes()->where('journal_entry_id', $journalEntryId)->get() as $line) {
        $debit = bcadd($debit, (string) $line->debit_amount, 4);
        $credit = bcadd($credit, (string) $line->credit_amount, 4);
    }

    return [$debit, $credit];
}

function bpAssertBalanced(string $journalEntryId): void
{
    [$debit, $credit] = bpEntryTotals($journalEntryId);

    expect(bccomp($debit, '0', 4))->toBe(1)->and(bccomp($debit, $credit, 4))->toBe(0);
}
