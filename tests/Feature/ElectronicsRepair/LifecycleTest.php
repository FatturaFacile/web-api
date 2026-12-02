<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Communication\Models\DeliveryLog;
use Modules\ElectronicsRepair\Application\Handlers\DeliveryHandler;
use Modules\ElectronicsRepair\Models\DiagnosticChecklist;
use Modules\ElectronicsRepair\Models\LoanerDevice;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\WipeLog;

require_once __DIR__.'/ElectronicsRepairSupport.php';

uses(RefreshDatabase::class);

test('a ticket moves along the board but only the commands reach ready for pickup and delivered', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'waiting_parts'])->assertOk()->assertJsonPath('data.status', 'waiting_parts');
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_microsoldering'])->assertOk();
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'ready_for_pickup'])->assertUnprocessable()->assertJsonPath('code', 'status_change_refused');
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'delivered'])->assertUnprocessable()->assertJsonPath('code', 'status_change_refused');
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'bogus'])->assertUnprocessable()->assertJsonValidationErrors(['status']);

    $this->getJson(ER_API.'/board')->assertOk()->assertJsonCount(1, 'data.columns.in_microsoldering')->assertJsonCount(0, 'data.columns.intake');
});

test('the post repair check needs all 20 points, the stock of the fitted parts goes down and the customer is told it is ready', function (): void {
    erSetUp($this);
    $variant = erVariant($this);
    $ticket = erTicket($this, ['quoted_amount' => 150]);
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_progress'])->assertOk();
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/parts', ['barcode' => '8001234567890', 'serial_or_batch' => 'LOT-9'])
        ->assertCreated()
        ->assertJsonPath('data.description', 'Display iPhone 13 Soft OLED')
        ->assertJsonPath('data.unit_price', '89.00');

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => array_slice(erChecklist(), 0, 5, true)])
        ->assertUnprocessable()->assertJsonPath('code', 'checklist_incomplete')->assertJsonPath('context.missing', 15);
    expect($variant->refresh()->stock_quantity)->toBe(3);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => array_merge(erChecklist(), ['touchscreen' => 'fail']), 'battery_health_percent' => 91])
        ->assertOk()
        ->assertJsonPath('data.ticket.status', 'ready_for_pickup')
        ->assertJsonPath('data.failed_points', ['touchscreen'])
        ->assertJsonPath('data.ticket.total_due', '150.00');

    expect($variant->refresh()->stock_quantity)->toBe(2);
    $exit = DiagnosticChecklist::query()->where('phase', 'post_repair')->firstOrFail();
    expect($exit->bypassed)->toBeFalse()->and($exit->battery_health_percent)->toBe(91);
    $log = DeliveryLog::query()->where('document_type', 'erepair_ticket')->where('document_id', $ticket->id)->first();
    expect($log)->not->toBeNull()->and($log->subject)->toContain('RP-2028-000001');
});

test('only a manager can close the repair with an incomplete exit checklist, and the reason is kept', function (): void {
    erSetUp($this, 'technician');
    $ticket = erTicket($this);
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_progress'])->assertOk();

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => [], 'override_reason' => 'customer waits'])->assertForbidden();

    treasuryActor($this, 'admin');
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => ['wifi' => 'ok'], 'override_reason' => 'customer waits'])
        ->assertOk()->assertJsonPath('data.ticket.status', 'ready_for_pickup');
    $exit = DiagnosticChecklist::query()->where('phase', 'post_repair')->firstOrFail();
    expect($exit->bypassed)->toBeTrue()->and($exit->bypass_reason)->toBe('customer waits');
});

test('the completion is refused as a whole when a part is no longer in stock', function (): void {
    erSetUp($this);
    $variant = erVariant($this, ['stock_quantity' => 1]);
    $ticket = erTicket($this);
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_progress'])->assertOk();
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/parts', ['barcode' => '8001234567890'])->assertCreated();
    $this->postJson(ER_API.'/parts/'.$variant->id.'/stock', ['delta' => -1])->assertOk();

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => erChecklist()])
        ->assertUnprocessable()->assertJsonPath('code', 'insufficient_stock');

    expect($ticket->refresh()->status->value)->toBe('in_progress')
        ->and(DiagnosticChecklist::query()->where('phase', 'post_repair')->count())->toBe(0);
});

test('the handover wipes the PIN and the pattern for good, returns the loaner and leaves an immutable proof', function (): void {
    erSetUp($this);
    $loanerId = (string) $this->postJson(ER_API.'/loaners', ['label' => 'Loaner', 'imei_or_serial' => 'L-1'])->json('data.id');
    $ticket = erReadyTicket($this, ['loaner_device_id' => $loanerId]);
    expect($ticket->hasStoredCredentials())->toBeTrue();

    $response = $this->postJson(ER_API.'/tickets/'.$ticket->id.'/deliver')
        ->assertOk()
        ->assertJsonPath('data.ticket.status', 'delivered')
        ->assertJsonPath('data.ticket.credentials_held', false)
        ->assertJsonPath('data.wipe.event', 'WIPED')
        ->assertJsonPath('data.wipe.trigger', 'DELIVERY')
        ->assertJsonPath('data.wipe.had_passcode', true)
        ->assertJsonPath('data.wipe.had_pattern', true);

    $ticket->refresh();
    expect($ticket->ephemeral_encrypted_passcode)->toBeNull()
        ->and($ticket->ephemeral_encrypted_pattern)->toBeNull()
        ->and($ticket->passcode_wiped_at)->not->toBeNull()
        ->and($ticket->delivered_at)->not->toBeNull()
        ->and(LoanerDevice::query()->findOrFail($loanerId)->current_ticket_id)->toBeNull();

    $log = WipeLog::query()->where('ticket_id', $ticket->id)->firstOrFail();
    expect(strlen($log->proof_hash))->toBe(64)->and($response->json('data.wipe.proof_hash'))->toBe($log->proof_hash);
    expect(fn () => $log->update(['proof_hash' => str_repeat('0', 64)]))->toThrow(LogicException::class);
    expect(fn () => $log->delete())->toThrow(LogicException::class);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/deliver')->assertUnprocessable()->assertJsonPath('code', 'ticket_not_ready');
});

test('a device that is not ready cannot be handed over', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/deliver')->assertUnprocessable()->assertJsonPath('code', 'ticket_not_ready');
    expect($ticket->refresh()->hasStoredCredentials())->toBeTrue();
});

test('posting the invoice of the ticket wipes the credentials of the tickets that asked for it', function (): void {
    erSetUp($this);
    $wiped = erReadyTicket($this);
    $kept = erReadyTicket($this, ['auto_wipe_on_pickup' => false, 'esd_tray_number' => '9']);
    $invoiceId = (string) Str::uuid();
    $this->putJson(ER_API.'/tickets/'.$wiped->id.'/invoice', ['invoice_id' => $invoiceId])->assertOk()->assertJsonPath('data.invoice_id', $invoiceId);
    $this->putJson(ER_API.'/tickets/'.$kept->id.'/invoice', ['invoice_id' => $invoiceId])->assertOk();

    $count = app(DeliveryHandler::class)->wipeForInvoice($invoiceId);

    expect($count)->toBe(1)
        ->and($wiped->refresh()->hasStoredCredentials())->toBeFalse()
        ->and($kept->refresh()->hasStoredCredentials())->toBeTrue()
        ->and(WipeLog::query()->where('ticket_id', $wiped->id)->firstOrFail()->trigger->value)->toBe('INVOICE');
    expect(app(DeliveryHandler::class)->wipeForInvoice($invoiceId))->toBe(0);
});

test('only a technician reveals the credentials, every reveal is logged and a wiped ticket reveals nothing', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/credentials/reveal')->assertForbidden();

    treasuryActor($this, 'technician');
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/credentials/reveal')
        ->assertOk()
        ->assertJsonPath('data.passcode', '4821')
        ->assertJsonPath('data.pattern', [0, 3, 6, 7]);
    $this->getJson(ER_API.'/tickets/'.$ticket->id.'/wipe-logs')->assertOk()->assertJsonPath('data.0.event', 'VIEWED')->assertJsonPath('data.0.trigger', 'TECHNICIAN');

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'abandoned'])->assertOk();
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/credentials/reveal')->assertUnprocessable()->assertJsonPath('code', 'credentials_wiped');
    expect(WipeLog::query()->where('event', 'WIPED')->where('trigger', 'MANUAL')->count())->toBe(1);
});

test('the credentials never enter the audit ledger', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    $payload = $ticket->auditPayload($ticket->getAttributes());

    expect($payload)->not->toHaveKeys(['ephemeral_encrypted_passcode', 'ephemeral_encrypted_pattern', 'customer_signature_data'])
        ->and($payload)->toHaveKey('ticket_number');
});

test('a loaner is lent to an open ticket and comes back', function (): void {
    erSetUp($this);
    $loanerId = (string) $this->postJson(ER_API.'/loaners', ['label' => 'Loaner', 'imei_or_serial' => 'L-2'])->json('data.id');
    $ticket = erTicket($this);

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/loaner', ['loaner_device_id' => $loanerId])->assertOk()->assertJsonPath('data.loaner_device_id', $loanerId);
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/loaner', ['loaner_device_id' => $loanerId])->assertUnprocessable()->assertJsonPath('code', 'ticket_has_loaner');
    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/loaner/return')->assertOk()->assertJsonPath('data.loaner_device_id', null);
    expect(LoanerDevice::query()->findOrFail($loanerId)->isAvailable())->toBeTrue();
});

test('the quote and the promised time of an open ticket can be changed', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    $this->putJson(ER_API.'/tickets/'.$ticket->id, ['quoted_amount' => 199.5, 'promised_minutes' => 60])
        ->assertOk()->assertJsonPath('data.quoted_amount', '199.50')->assertJsonPath('data.promised_minutes', 60);
    $this->putJson(ER_API.'/tickets/'.$ticket->id, ['promised_minutes' => 5])->assertUnprocessable()->assertJsonValidationErrors(['promised_minutes']);
    expect(PartVariant::query()->count())->toBe(0)->and(RepairTicket::query()->count())->toBe(1);
});

test('the dashboard counts the express tickets that are late, the credentials held and the low stock', function (): void {
    erSetUp($this);
    erVariant($this, ['stock_quantity' => 1, 'reorder_level' => 2]);
    erTicket($this, ['promised_minutes' => 30]);
    $this->travelTo('2028-02-01 11:00:00');

    $this->getJson(ER_API.'/dashboard/stats')
        ->assertOk()
        ->assertJsonPath('data.express_overdue', 1)
        ->assertJsonPath('data.credentials_held', 1)
        ->assertJsonPath('data.low_stock_parts', 1)
        ->assertJsonPath('data.tickets_by_status.intake', 1);
});
