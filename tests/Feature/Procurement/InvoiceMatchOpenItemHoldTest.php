<?php

declare(strict_types=1);

use App\Models\PassiveInvoice;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AccountsPayable\Enums\OpenItemStatus;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\AccountsPayable\Services\OpenItemService;
use Modules\AccountsPayable\Services\OpenItemSyncService;
use Modules\Procurement\Contracts\InvoiceHoldGatewayInterface;
use Modules\Procurement\Enums\InvoiceMatchStatus;
use Modules\Procurement\Models\InvoiceMatchingRun;
use Modules\Procurement\Services\InvoiceMatchResolutionService;
use Tests\Support\InvoiceMatchingFixtures as Fixtures;

require_once __DIR__.'/InvoiceMatchingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    matchingSetUp($this);
    $this->resolutions = app(InvoiceMatchResolutionService::class);
});

/**
 * An invoice at the given fan price whose supplier open item already exists, matched against a fully received order.
 *
 * @return array{0: PassiveInvoice, 1: InvoiceMatchingRun}
 */
function holdScenario(object $test, string $fanPrice = '110.00'): array
{
    $order = matchingReceivedOrder($test);
    $invoice = Fixtures::invoice($test->tenant, $test->supplier, [['Industrial Fan Unit', 10, $fanPrice], ['Mounting Kit', 5, '20.00']]);
    Fixtures::in($test->tenant, fn () => app(OpenItemSyncService::class)->syncInvoice($invoice));

    return [$invoice, matchingRun($test, $invoice, (string) $order->id)];
}

function openItemOf(PassiveInvoice $invoice): ApOpenItem
{
    return ApOpenItem::withoutGlobalScopes()->where('passive_invoice_id', $invoice->id)->firstOrFail();
}

it('blocks the open item of an invoice whose match is blocked, with the reason', function (): void {
    [$invoice, $run] = holdScenario($this);
    $item = openItemOf($invoice);

    expect($run->status)->toBe(InvoiceMatchStatus::BlockedDiscrepancy)
        ->and($item->status)->toBe(OpenItemStatus::Blocked->value)
        ->and($item->hold_reason)->toStartWith(InvoiceHoldGatewayInterface::ReasonPrefix.'blocked_discrepancy')
        ->and($item->held_at)->not->toBeNull();

    $this->assertDatabaseHas('ap_open_item_events', ['open_item_id' => $item->id, 'event' => 'blocked', 'to_status' => 'blocked']);
});

it('leaves the open item alone when the invoice matches', function (): void {
    [$invoice, $run] = holdScenario($this, '100.00');

    expect($run->status->isBlocking())->toBeFalse()
        ->and(openItemOf($invoice)->status)->toBe(OpenItemStatus::Open->value);
});

it('puts the open item in dispute when a credit note is requested', function (): void {
    [$invoice, $run] = holdScenario($this);

    Fixtures::in($this->tenant, fn () => $this->resolutions->requestCreditNote($run, (string) $this->owner->id, 'Price above the contract', '100.00'));
    $item = openItemOf($invoice);

    expect($item->status)->toBe(OpenItemStatus::Disputed->value)
        ->and($item->hold_reason)->toContain('Price above the contract')
        ->and(app(OpenItemService::class)->paymentBlock($item))->toBe('disputed');
});

it('releases the open item when the match is overridden', function (): void {
    [$invoice, $run] = holdScenario($this);

    Fixtures::in($this->tenant, fn () => $this->resolutions->override($run, (string) $this->owner->id, 'Agreed with the supplier'));
    $item = openItemOf($invoice);

    expect($item->status)->toBe(OpenItemStatus::Open->value)
        ->and($item->hold_reason)->toBeNull()
        ->and($item->held_at)->toBeNull();

    $this->assertDatabaseHas('ap_open_item_events', ['open_item_id' => $item->id, 'event' => 'released']);
});

it('releases a dispute when the discrepancy is resolved line by line', function (): void {
    [$invoice, $run] = holdScenario($this);
    Fixtures::in($this->tenant, fn () => $this->resolutions->requestCreditNote($run, (string) $this->owner->id, 'Wrong price', null));
    $run = $run->refresh();
    $lineIds = $run->lines()->get()->filter(static fn ($line): bool => $line->status->isBlocking())->pluck('id')->map(static fn ($id): string => (string) $id)->all();

    Fixtures::in($this->tenant, fn () => $this->resolutions->resolvePartially($run, (string) $this->owner->id, 'Accepted', $lineIds));

    expect(openItemOf($invoice)->status)->toBe(OpenItemStatus::Open->value);
});

it('does not lift an administrative block an accountant placed by hand', function (): void {
    [$invoice, $run] = holdScenario($this, '100.00');
    $item = openItemOf($invoice);
    app(OpenItemService::class)->hold((string) $this->tenant->id, (string) $item->id, OpenItemStatus::Blocked, 'Bank details under review', (string) $this->owner->id);

    // A later blocked run does not overwrite it and a clearing one does not release it.
    $gateway = app(InvoiceHoldGatewayInterface::class);

    expect($gateway->hold((string) $this->tenant->id, (string) $invoice->id, true, 'x', null))->toBeFalse()
        ->and($gateway->release((string) $this->tenant->id, (string) $invoice->id, 'matched', null))->toBeFalse()
        ->and(openItemOf($invoice)->status)->toBe(OpenItemStatus::Blocked->value)
        ->and(openItemOf($invoice)->hold_reason)->toBe('Bank details under review');
});

it('does nothing for an invoice that has no open item yet', function (): void {
    $order = matchingReceivedOrder($this);
    $invoice = Fixtures::invoice($this->tenant, $this->supplier, [['Industrial Fan Unit', 10, '110.00'], ['Mounting Kit', 5, '20.00']]);

    $run = matchingRun($this, $invoice, (string) $order->id);

    expect($run->status)->toBe(InvoiceMatchStatus::BlockedDiscrepancy)
        ->and(ApOpenItem::withoutGlobalScopes()->where('passive_invoice_id', $invoice->id)->exists())->toBeFalse();
});
