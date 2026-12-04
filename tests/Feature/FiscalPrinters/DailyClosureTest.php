<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalRetail\Models\DailyCorrispettivo;
use Modules\GeneralLedger\Models\JournalEntry;

require_once __DIR__.'/FiscalPrintersSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fpSetUp($this);
    $this->device = fpDevice($this);
});

test('the Z closure freezes the totals of the day net of voids and returns', function (): void {
    fpEmit($this, $this->device);
    fpEmit($this, $this->device, ['electronic_amount' => '10.00']);
    $voided = fpEmit($this, $this->device);
    $this->postJson(FP_API.'/receipts/'.$voided->id.'/void')->assertCreated();
    $this->postJson(FP_API.'/receipts/'.fpEmit($this, $this->device)->id.'/return', ['lines' => [['description' => 'Pane', 'quantity' => 2, 'unit_price' => '2.00', 'tax_rate' => 4]]])->assertCreated();

    $closure = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()
        ->assertJsonPath('data.closure_date', '2027-01-18')
        ->assertJsonPath('data.z_report_number', 1)
        ->assertJsonPath('data.receipts_count', 4)
        ->assertJsonPath('data.voids_count', 1)
        ->assertJsonPath('data.returns_count', 1)
        ->assertJsonPath('data.total_amount', '44.92')
        ->assertJsonPath('data.total_cash', '34.92')
        ->assertJsonPath('data.total_electronic_payment', '10.00')
        ->assertJsonPath('data.transmission_status', 'Transmitted')
        ->assertJsonPath('data.device.name', 'RT Cassa 1');

    expect($closure->json('data.total_vat_breakdown.0'))->toMatchArray(['rate' => '22.00', 'net' => '30.00', 'vat' => '6.60', 'gross' => '36.60'])
        ->and($closure->json('data.total_vat_breakdown.1'))->toMatchArray(['rate' => '4.00', 'net' => '8.00', 'vat' => '0.32', 'gross' => '8.32']);

    $this->getJson(FP_API.'/devices/'.$this->device)->assertJsonPath('data.status', 'Online')->assertJsonPath('data.last_z_closure_at', fn (string $at): bool => str_starts_with($at, '2027-01-18T09:00:00'));
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($this->device))->assertCreated()->assertJsonPath('data.z_closure_number', 2)->assertJsonPath('data.receipt_progressive_number', 1);
});

test('the closure enters the corrispettivi register of Mod 029 by day and VAT rate', function (): void {
    fpEmit($this, $this->device);
    $id = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()->json('data.id');

    $rows = DailyCorrispettivo::query()->orderByDesc('tax_rate')->get();

    expect($rows)->toHaveCount(2)
        ->and($rows[0]->gateway)->toBe('fiscal_printers')->and($rows[0]->gateway_status)->toBe('registered')
        ->and((string) $rows[0]->tax_rate)->toBe('22.00')->and((string) $rows[0]->total_net)->toBe('10.00')->and((string) $rows[0]->total_tax)->toBe('2.20')->and((string) $rows[0]->total_gross)->toBe('12.20')
        ->and($rows[0]->document_count)->toBe(1)
        ->and((string) $rows[1]->tax_rate)->toBe('4.00')->and((string) $rows[1]->total_gross)->toBe('4.16')->and($rows[1]->document_count)->toBe(0)
        ->and($rows[0]->business_date->toDateString())->toBe('2027-01-18');

    $this->getJson(FP_API.'/closures/'.$id)->assertOk()->assertJsonPath('data.corrispettivi_register_entry_id', $rows[0]->id);
});

test('a second device closing the same day adds to the rows the printers wrote', function (): void {
    $second = fpDevice($this, ['name' => 'RT Cassa 2', 'matricola_rt' => '99IEC000124']);
    fpEmit($this, $this->device);
    fpEmit($this, $second);

    $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated();
    $this->postJson(FP_API.'/devices/'.$second.'/z-closure')->assertCreated();

    $row = DailyCorrispettivo::query()->where('tax_rate', 22)->sole();
    expect((string) $row->total_net)->toBe('20.00')->and((string) $row->total_gross)->toBe('24.40')->and($row->document_count)->toBe(2);
});

test('rows closed by the commercial documents of the till are left as they are', function (): void {
    DailyCorrispettivo::query()->create([
        'business_date' => '2027-01-18', 'tax_rate' => '22.00', 'vat_nature' => '', 'sales_net' => '50.00', 'sales_tax' => '11.00', 'sales_gross' => '61.00', 'voided_gross' => '0', 'returned_gross' => '0',
        'total_net' => '50.00', 'total_tax' => '11.00', 'total_gross' => '61.00', 'document_count' => 5, 'gateway' => 'local', 'gateway_status' => 'simulated', 'closed_at' => now(),
    ]);
    fpEmit($this, $this->device);

    $id = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()->json('data.corrispettivi_register_entry_id');

    $row = DailyCorrispettivo::query()->where('tax_rate', 22)->sole();
    expect((string) $row->total_gross)->toBe('61.00')->and($row->gateway)->toBe('local')->and($id)->toBe($row->id);
});

test('the closure is posted to the ledger as one balanced Prima Nota entry', function (): void {
    fpEmit($this, $this->device, ['electronic_amount' => '6.36']);
    $closure = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated();

    $journal = fpClosureJournal($closure->json('data.id'));
    $debit = array_reduce($journal['lines'], static fn (string $sum, array $line): string => bcadd($sum, $line[0], 2), '0.00');
    $credit = array_reduce($journal['lines'], static fn (string $sum, array $line): string => bcadd($sum, $line[1], 2), '0.00');

    expect($closure->json('data.journal_entry_id'))->toBe($journal['entry']->id)
        ->and($debit)->toBe('16.36')->and($credit)->toBe('16.36')
        ->and($journal['lines'])->toHaveCount(4)
        ->and(array_column($journal['lines'], 0))->toContain('10.00', '6.36')
        ->and(array_column($journal['lines'], 1))->toContain('14.00', '2.36');
});

test('the retry of a rejected closure sends it again and completes the register and the ledger entry it lacks', function (): void {
    $closure = DailyCorrispettiviClosure::query()->create([
        'fiscal_device_id' => $this->device, 'closure_date' => '2027-01-18', 'z_report_number' => 1, 'receipts_count' => 1, 'total_cash' => '12.20', 'total_electronic_payment' => '0.00', 'total_amount' => '12.20',
        'total_vat_breakdown_json' => [['rate' => '22.00', 'nature' => null, 'department' => 1, 'net' => '10.00', 'vat' => '2.20', 'gross' => '12.20']],
        'raw_z_xml_payload' => '<DatiCorrispettivi/>', 'transmission_status' => 'Rejected', 'rejection_reason' => 'scartato', 'closed_at' => now(),
    ]);

    $this->postJson(FP_API.'/closures/'.$closure->id.'/retry-transmission')->assertOk()
        ->assertJsonPath('data.transmission_status', 'Transmitted')->assertJsonPath('data.ade_transmission_id', 'SIM-Z-1')->assertJsonPath('data.rejection_reason', null);

    $closure->refresh();
    expect($closure->journal_entry_id)->not->toBeNull()->and($closure->corrispettivi_register_entry_id)->not->toBeNull()->and(DailyCorrispettivo::query()->count())->toBe(1);
    expect(fpClosureJournal($closure->id)['lines'])->toHaveCount(3);

    // A second retry finds nothing to send.
    $this->postJson(FP_API.'/closures/'.$closure->id.'/retry-transmission')->assertUnprocessable();
    expect(JournalEntry::withoutGlobalScopes()->where('source_document_id', $closure->id)->count())->toBe(1);
});

test('a transmitted closure cannot be sent again and a Swiss one has no tax authority channel', function (): void {
    fpEmit($this, $this->device);
    $id = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()->json('data.id');

    $this->postJson(FP_API.'/closures/'.$id.'/retry-transmission')->assertUnprocessable()->assertJsonValidationErrors(['closure']);

    $swiss = fpSwissDevice($this);
    fpEmit($this, $swiss, ['lines' => [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]]]);
    $swissClosure = $this->postJson(FP_API.'/devices/'.$swiss.'/z-closure')->assertCreated()->assertJsonPath('data.transmission_status', 'Accepted');
    DailyCorrispettiviClosure::query()->whereKey($swissClosure->json('data.id'))->update(['transmission_status' => 'Rejected']);

    $this->postJson(FP_API.'/closures/'.$swissClosure->json('data.id').'/retry-transmission')->assertUnprocessable()->assertJsonValidationErrors(['closure']);
});

test('the Swiss closure posts the cash rounding to the rounding account', function (): void {
    $swiss = fpSwissDevice($this);
    fpEmit($this, $swiss, ['lines' => [['description' => 'Käse', 'quantity' => 1, 'unit_price' => '12.34', 'tax_rate' => 8.1]], 'electronic_amount' => '5.00']);
    $closure = $this->postJson(FP_API.'/devices/'.$swiss.'/z-closure')->assertCreated()
        ->assertJsonPath('data.total_amount', '13.34')->assertJsonPath('data.total_cash', '8.35')->assertJsonPath('data.total_electronic_payment', '5.00')->assertJsonPath('data.total_vat_breakdown.0.rate', '8.10');

    $journal = fpClosureJournal($closure->json('data.id'));
    $debit = array_reduce($journal['lines'], static fn (string $sum, array $line): string => bcadd($sum, $line[0], 2), '0.00');
    $credit = array_reduce($journal['lines'], static fn (string $sum, array $line): string => bcadd($sum, $line[1], 2), '0.00');

    // Cash 8.35 and card 5.00 are debited; net 12.34, MWST 1.00 and the 0.01 rounding gain are credited.
    expect($debit)->toBe('13.35')->and($credit)->toBe('13.35')->and(array_column($journal['lines'], 1))->toContain('12.34', '1.00', '0.01');
    expect(DailyCorrispettivo::query()->count())->toBe(1);
});

test('a day is closed once per device, never in the future', function (): void {
    fpEmit($this, $this->device);
    $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated();

    $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertUnprocessable()->assertJsonValidationErrors(['closure_date']);
    $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure', ['closure_date' => '2027-01-19'])->assertUnprocessable()->assertJsonValidationErrors(['closure_date']);
    $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure', ['closure_date' => 'yesterday'])->assertUnprocessable()->assertJsonValidationErrors(['closure_date']);

    expect(DailyCorrispettiviClosure::query()->count())->toBe(1);
});

test('a day without receipts closes with zero totals and posts nothing', function (): void {
    $closure = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()
        ->assertJsonPath('data.receipts_count', 0)->assertJsonPath('data.total_amount', '0.00')->assertJsonPath('data.total_vat_breakdown', [])->assertJsonPath('data.journal_entry_id', null)->assertJsonPath('data.corrispettivi_register_entry_id', null);

    expect(JournalEntry::withoutGlobalScopes()->where('source_document_id', $closure->json('data.id'))->count())->toBe(0);
});

test('a device on the network reports its own Z totals', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    Http::fake(['*' => Http::response('<response success="true" status="0"><addInfo><zRepNumber>12</zRepNumber><receipts>3</receipts><voids>0</voids><returns>0</returns><cash>30.00</cash><electronic>6.10</electronic><total>36.10</total><vat rate="22.00" nature="" department="1" net="29.59" vat="6.51" gross="36.10"/></addInfo></response>')]);
    $id = fpDevice($this, ['name' => 'RT LAN']);

    $closure = $this->postJson(FP_API.'/devices/'.$id.'/z-closure')->assertCreated()
        ->assertJsonPath('data.z_report_number', 12)->assertJsonPath('data.receipts_count', 3)->assertJsonPath('data.total_amount', '36.10')->assertJsonPath('data.total_vat_breakdown.0.vat', '6.51')
        ->assertJsonPath('data.transmission_status', 'Transmitted');

    // The RT sends the closure to the Agenzia delle Entrate itself: no cloud channel is configured, so nothing else was called.
    Http::assertSentCount(1);
    expect(FiscalPrinterDevice::query()->find($id)->last_z_closure_at)->not->toBeNull();
    expect($closure->json('data.journal_entry_id'))->not->toBeNull();
});

test('a closure of the AdE cloud channel is sent with the credentials of the device', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    Http::fake([
        '*/oauth/token' => Http::response(['access_token' => 'tok-123']),
        '*/chiusure' => Http::response(json_encode(['esito' => 'OK', 'numero_chiusura' => 4, 'id_trasmissione' => 'ADE-77', 'totali' => ['documenti' => 1, 'annullamenti' => 0, 'resi' => 0, 'contanti' => '12.20', 'elettronico' => '0.00', 'totale' => '12.20', 'riepilogo_iva' => [['aliquota_iva' => '22.00', 'natura' => null, 'imponibile' => '10.00', 'imposta' => '2.20']]]])),
    ]);
    $id = fpDevice($this, ['name' => 'AdE', 'driver_protocol' => 'AdeCloudDocumentoCommerciale', 'matricola_rt' => null, 'ip_address_or_serial_port' => null, 'port' => null, 'driver_config' => ['ade_base_url' => 'https://ade.example.test/api', 'ade_client_id' => 'cid', 'ade_client_secret' => 'csecret']]);

    $this->postJson(FP_API.'/devices/'.$id.'/z-closure')->assertCreated()
        ->assertJsonPath('data.z_report_number', 4)->assertJsonPath('data.ade_transmission_id', 'ADE-77')->assertJsonPath('data.transmission_status', 'Transmitted');

    Http::assertSent(fn ($request): bool => str_ends_with($request->url(), '/chiusure') && $request->hasHeader('Authorization', 'Bearer tok-123'));
});

test('the ledger lists the closures with the figures of the selection and the Z report XML downloads', function (): void {
    fpEmit($this, $this->device, ['electronic_amount' => '6.36']);
    $first = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()->json('data.id');

    $this->travelTo('2027-01-19 09:00:00');
    fpEmit($this, $this->device);
    $second = $this->postJson(FP_API.'/devices/'.$this->device.'/z-closure')->assertCreated()->json('data.id');
    DailyCorrispettiviClosure::query()->whereKey($second)->update(['transmission_status' => 'Rejected']);

    $this->getJson(FP_API.'/closures')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.id', $second)->assertJsonPath('meta.total', 2)
        ->assertJsonPath('meta.kpis.total_cash', '26.36')->assertJsonPath('meta.kpis.total_electronic', '6.36')->assertJsonPath('meta.kpis.total_amount', '32.72')->assertJsonPath('meta.kpis.total_vat', '4.72')->assertJsonPath('meta.kpis.pending_transmissions', 1);

    $this->getJson(FP_API.'/closures?from=2027-01-19')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.kpis.total_amount', '16.36');
    $this->getJson(FP_API.'/closures?transmission_status=Rejected')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $second);
    $this->getJson(FP_API.'/closures?fiscal_device_id='.fpDevice($this, ['name' => 'Other', 'matricola_rt' => '99IEC000999']))->assertOk()->assertJsonCount(0, 'data')->assertJsonPath('meta.kpis.total_amount', '0.00');
    $this->getJson(FP_API.'/closures?transmission_status=Bogus')->assertUnprocessable();

    $xml = $this->get(FP_API.'/closures/'.$first.'/xml')->assertOk()->assertHeader('Content-Type', 'application/xml; charset=UTF-8');
    expect($xml->headers->get('Content-Disposition'))->toContain('z-report-2027-01-18-1.xml')
        ->and($xml->getContent())->toContain('<DatiCorrispettivi versione="COR10">')->toContain('<Matricola>99IEC000123</Matricola>')->toContain('<PagatoElettronico>6.36</PagatoElettronico>');
});

test('the closures of the other company are not visible', function (): void {
    $foreign = fpForeignDevice($this);
    $closure = treasuryInTenant($this->otherTenant, fn (): DailyCorrispettiviClosure => DailyCorrispettiviClosure::query()->create([
        'fiscal_device_id' => $foreign->id, 'closure_date' => '2027-01-18', 'z_report_number' => 1, 'transmission_status' => 'Pending',
    ]));

    $this->getJson(FP_API.'/closures')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(FP_API.'/closures/'.$closure->id)->assertNotFound();
    $this->get(FP_API.'/closures/'.$closure->id.'/xml')->assertNotFound();
    $this->postJson(FP_API.'/closures/'.$closure->id.'/retry-transmission')->assertNotFound();
    $this->postJson(FP_API.'/devices/'.$foreign->id.'/z-closure')->assertNotFound();
});
