<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Queue\ShouldBeUnique;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Bus;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Str;
use Modules\Procurement\Events\GoodsReceivedEvent;
use Modules\Procurement\Events\InvoiceMatchBlockedEvent;
use Modules\Procurement\Events\InvoiceMatchClearedEvent;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Quality\Models\QmsNonconformity;
use Modules\SupplierPortal\Events\SupplierComplianceChanged;
use Modules\SupplierPortal\Jobs\RecalculateVendorRatingJob;
use Modules\SupplierPortal\Listeners\RequestVendorRatingRecalculation;
use Modules\SupplierPortal\Models\VendorRatingSnapshot;
use Modules\SupplierPortal\Observers\ReceiptLineInspectionObserver;
use Modules\SupplierPortal\Observers\SupplierNonconformityObserver;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingRecalculationRequester;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingSnapshotService;
use Tests\Support\VendorRatingFixtures;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2028-06-15 10:00:00');
    $this->tenant = VendorRatingFixtures::tenant();
    $this->supplier = VendorRatingFixtures::supplier($this->tenant);
    $this->order = VendorRatingFixtures::order($this->tenant, $this->supplier, [['quantity' => 10, 'due' => '2028-05-01']]);
    VendorRatingFixtures::bindCompliance('100.00');
    Bus::fake([RecalculateVendorRatingJob::class]);
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * Asserts a recalculation of the supplier was queued. With `$times` the number of queued jobs is exact; the observer tests
 * leave it out, because the model observer queues the same job after the commit of the fixture itself.
 */
function vrAssertRecalculationQueued(string $supplierId, string $tenantId, ?int $times = null): void
{
    if ($times !== null) {
        Bus::assertDispatchedTimes(RecalculateVendorRatingJob::class, $times);
    }

    Bus::assertDispatched(RecalculateVendorRatingJob::class, static fn (RecalculateVendorRatingJob $job): bool => $job->supplierId === $supplierId && $job->tenantId === $tenantId && $job->trigger === 'EVENT');
}

it('queues a recalculation of the supplier when goods are received', function (): void {
    $event = new GoodsReceivedEvent((string) Str::uuid(), 'GRN-1', (string) $this->order->id, 'DDT-1', [], (string) $this->tenant->id, (string) $this->tenant->id);

    app(RequestVendorRatingRecalculation::class)->onGoodsReceived($event);

    vrAssertRecalculationQueued((string) $this->supplier->id, (string) $this->tenant->id, 1);
});

it('queues a recalculation of the supplier when an invoice is matched, cleared or blocked', function (): void {
    $listener = app(RequestVendorRatingRecalculation::class);
    $tenantId = (string) $this->tenant->id;

    // Both events concern the same supplier: the unique job coalesces them into one recalculation.
    $listener->onInvoiceCleared(new InvoiceMatchClearedEvent((string) Str::uuid(), (string) Str::uuid(), (string) $this->order->id, 'matched', '0.00', $tenantId, $tenantId));
    $listener->onInvoiceBlocked(new InvoiceMatchBlockedEvent((string) Str::uuid(), (string) Str::uuid(), (string) $this->order->id, 'FT-1', '10.00', 'EUR', ['price'], $tenantId, $tenantId));

    vrAssertRecalculationQueued((string) $this->supplier->id, $tenantId, 1);
});

it('ignores an invoice match without a purchase order', function (): void {
    $tenantId = (string) $this->tenant->id;

    app(RequestVendorRatingRecalculation::class)->onInvoiceCleared(new InvoiceMatchClearedEvent((string) Str::uuid(), (string) Str::uuid(), null, 'matched', '0.00', $tenantId, $tenantId));

    Bus::assertNothingDispatched();
});

it('does not resolve the order of another company', function (): void {
    $other = VendorRatingFixtures::tenant('Altra Azienda');

    app(RequestVendorRatingRecalculation::class)->onGoodsReceived(new GoodsReceivedEvent((string) Str::uuid(), 'GRN-1', (string) $this->order->id, 'DDT-1', [], (string) $other->id, (string) $other->id));

    Bus::assertNothingDispatched();
});

it('listens to the compliance change of the qualification dossier', function (): void {
    expect(Event::hasListeners(SupplierComplianceChanged::class))->toBeTrue();

    event(new SupplierComplianceChanged((string) $this->tenant->id, (string) $this->supplier->id));

    vrAssertRecalculationQueued((string) $this->supplier->id, (string) $this->tenant->id, 1);
});

it('registers the listeners of the procurement events and the observers of the evidence models', function (): void {
    expect(Event::hasListeners(GoodsReceivedEvent::class))->toBeTrue()
        ->and(Event::hasListeners(InvoiceMatchClearedEvent::class))->toBeTrue()
        ->and(Event::hasListeners(InvoiceMatchBlockedEvent::class))->toBeTrue()
        ->and(PurchaseReceiptLine::getEventDispatcher()->hasListeners('eloquent.updated: '.PurchaseReceiptLine::class))->toBeTrue()
        ->and(QmsNonconformity::getEventDispatcher()->hasListeners('eloquent.saved: '.QmsNonconformity::class))->toBeTrue();
});

it('queues a recalculation when the inspection of a receipt line is decided', function (): void {
    $receipt = VendorRatingFixtures::receive($this->tenant, $this->order, [1 => 10], '2028-04-28');

    $line = VendorRatingFixtures::in($this->tenant, function () use ($receipt): PurchaseReceiptLine {
        $line = PurchaseReceiptLine::query()->where('purchase_receipt_id', $receipt->id)->firstOrFail();
        $line->update(['inspection_status' => 'failed', 'quantity_rejected' => 4, 'quantity_accepted' => 6]);

        return $line;
    });

    app(ReceiptLineInspectionObserver::class)->updated($line);

    vrAssertRecalculationQueued((string) $this->supplier->id, (string) $this->tenant->id);
});

it('does not queue a recalculation for a change that is not an inspection result', function (): void {
    $receipt = VendorRatingFixtures::receive($this->tenant, $this->order, [1 => 10], '2028-04-28');

    $line = VendorRatingFixtures::in($this->tenant, function () use ($receipt): PurchaseReceiptLine {
        $line = PurchaseReceiptLine::query()->where('purchase_receipt_id', $receipt->id)->firstOrFail();
        $line->update(['lot_number' => 'LOT-77']);

        return $line;
    });

    app(ReceiptLineInspectionObserver::class)->updated($line);

    Bus::assertNothingDispatched();
});

it('queues a recalculation when a supplier non-conformity is raised, closed or deleted', function (): void {
    $report = VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'major', 'open', '2028-06-01');

    app(SupplierNonconformityObserver::class)->saved($report);
    app(SupplierNonconformityObserver::class)->deleted($report);

    vrAssertRecalculationQueued((string) $this->supplier->id, (string) $this->tenant->id);
});

it('ignores non-conformities that do not come from a supplier', function (): void {
    $internal = VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'major', 'open', '2028-06-01', ['source' => 'internal']);
    $anonymous = VendorRatingFixtures::nonconformity($this->tenant, $this->supplier, 'major', 'open', '2028-06-01', ['contact_id' => null]);

    app(SupplierNonconformityObserver::class)->saved($internal);
    app(SupplierNonconformityObserver::class)->saved($anonymous);

    Bus::assertNothingDispatched();
});

it('de-duplicates the recalculation jobs per company and supplier', function (): void {
    $first = new RecalculateVendorRatingJob((string) $this->tenant->id, (string) $this->supplier->id);
    $second = new RecalculateVendorRatingJob((string) $this->tenant->id, (string) $this->supplier->id);
    $other = new RecalculateVendorRatingJob((string) $this->tenant->id, (string) Str::uuid());

    expect($first)->toBeInstanceOf(ShouldQueue::class)->toBeInstanceOf(ShouldBeUnique::class)
        ->and($first->uniqueId())->toBe($second->uniqueId())
        ->and($first->uniqueId())->not->toBe($other->uniqueId())
        ->and($first->afterCommit)->toBeTrue()
        ->and($first->uniqueFor)->toBeGreaterThan(0);
});

it('stores the event snapshot when the job runs', function (): void {
    VendorRatingFixtures::receive($this->tenant, $this->order, [1 => 10], '2028-04-28');

    (new RecalculateVendorRatingJob((string) $this->tenant->id, (string) $this->supplier->id))->handle(app(VendorRatingSnapshotService::class));

    $snapshot = VendorRatingSnapshot::withoutGlobalScopes()->where('supplier_id', $this->supplier->id)->firstOrFail();

    expect($snapshot->trigger)->toBe('EVENT')->and($snapshot->tier)->toBe('A')->and($snapshot->total_score)->toBe('100.00');
});

it('does not queue anything without a supplier', function (): void {
    app(VendorRatingRecalculationRequester::class)->forSupplier((string) $this->tenant->id, null);

    Bus::assertNothingDispatched();
});
