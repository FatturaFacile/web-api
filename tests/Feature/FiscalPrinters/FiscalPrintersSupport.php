<?php

declare(strict_types=1);

use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Models\JournalLine;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const FP_API = '/api/v1/fiscal-printers';

/**
 * Builders of the fiscal printers tests (Mod 086): two companies with an open fiscal calendar, a finance writer signed in on the first one and the clock
 * on Monday 18 January 2027. The transport is the simulated one unless a test switches it.
 */
function fpSetUp(object $test): void
{
    $test->travelTo('2027-01-18 09:00:00');
    config(['fiscal_printers.transport' => 'simulated', 'fiscal_printers.terminal_transport' => 'simulated']);
    treasurySetUp($test);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fpItalianPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'RT Cassa 1', 'country_code' => 'IT', 'driver_protocol' => 'EpsonFiscalXml', 'matricola_rt' => '99IEC000123',
        'ip_address_or_serial_port' => '192.168.1.50', 'port' => 80,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fpSwissPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'Kasse Zürich', 'country_code' => 'CH', 'driver_protocol' => 'SwissEscPos', 'uid_mwst' => 'CHE-109.322.551 MWST',
        'ip_address_or_serial_port' => '192.168.1.60', 'port' => 9100,
        'payment_terminal_config' => ['provider' => 'WorldlineEp2', 'terminal_id' => 'T-0001', 'host' => '192.168.1.61', 'port' => 20007, 'merchant_id' => 'M-77'],
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fpDevice(object $test, array $overrides = []): string
{
    return (string) $test->postJson(FP_API.'/devices', fpItalianPayload($overrides))->assertCreated()->json('data.id');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fpSwissDevice(object $test, array $overrides = []): string
{
    return (string) $test->postJson(FP_API.'/devices', fpSwissPayload($overrides))->assertCreated()->json('data.id');
}

/**
 * Two lines that make 16.36 gross: 10.00 at 22% and 2 x 2.00 at 4%.
 *
 * @return list<array<string, mixed>>
 */
function fpLines(): array
{
    return [
        ['description' => 'Caffè', 'quantity' => 1, 'unit_price' => '10.00', 'tax_rate' => 22],
        ['description' => 'Pane', 'quantity' => 2, 'unit_price' => '2.00', 'tax_rate' => 4],
    ];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fpReceiptPayload(string $deviceId, array $overrides = []): array
{
    return array_merge(['fiscal_device_id' => $deviceId, 'lines' => fpLines()], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function fpEmit(object $test, string $deviceId, array $overrides = []): FiscalReceiptEmission
{
    $id = (string) $test->postJson(FP_API.'/receipts', fpReceiptPayload($deviceId, $overrides))->assertCreated()->json('data.id');

    return FiscalReceiptEmission::query()->findOrFail($id);
}

/**
 * A device of the other company, as the tenant isolation tests need it.
 */
function fpForeignDevice(object $test): FiscalPrinterDevice
{
    return treasuryInTenant($test->otherTenant, fn (): FiscalPrinterDevice => FiscalPrinterDevice::query()->create([
        'name' => 'Theirs', 'country_code' => 'IT', 'driver_protocol' => 'EpsonFiscalXml', 'matricola_rt' => '99IEC999999', 'status' => 'Online',
    ]));
}

/**
 * The lines of the posted Prima Nota entry of a closure as [debit, credit], with the entry itself.
 *
 * @return array{entry: JournalEntry, lines: list<array{0: string, 1: string}>}
 */
function fpClosureJournal(string $closureId): array
{
    $entry = JournalEntry::withoutGlobalScopes()->where('source_document_type', 'fiscal_z_closure')->where('source_document_id', $closureId)->firstOrFail();

    return [
        'entry' => $entry,
        'lines' => JournalLine::withoutGlobalScopes()->where('journal_entry_id', $entry->id)->orderBy('line_number')->get()
            ->map(static fn (JournalLine $line): array => [bcadd((string) $line->debit_amount, '0', 2), bcadd((string) $line->credit_amount, '0', 2)])->all(),
    ];
}
