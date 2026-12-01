<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Modules\ConsignmentStock\Application\Commands\EnforceStatutory365DaysConsignmentDeadlineCommand;
use Modules\ConsignmentStock\Application\Handlers\EnforceStatutoryDeadlineHandler;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentConsumptionDeclaration;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\ConsignmentStock\Notifications\ConsignmentDeadlineNotification;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Procurement\Models\PurchaseOrder;

require_once __DIR__.'/ConsignmentStockSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    csSetUp($this);
    Notification::fake();
});

function csEnforce(?string $today = null): array
{
    return app(EnforceStatutoryDeadlineHandler::class)->handle(new EnforceStatutory365DaysConsignmentDeadlineCommand($today === null ? null : new DateTimeImmutable($today)));
}

test('a lot with more than 30 days left is neither alerted nor invoiced', function (): void {
    $agreement = csAgreement($this);
    csDispatch($this, $agreement, 10, now()->toDateString());

    $summary = csEnforce();

    expect($summary['alerted_30'])->toBe(0)->and($summary['alerted_7'])->toBe(0)->and($summary['invoiced_lots'])->toBe(0);
    Notification::assertNothingSent();
});

test('30 days before the deadline the team is alerted once', function (): void {
    $agreement = csAgreement($this);
    csDispatch($this, $agreement, 10, now()->toDateString());
    csSetDeadline($agreement, now()->addDays(30)->toDateString());

    expect(csEnforce()['alerted_30'])->toBe(1);
    Notification::assertSentTo($this->actor, ConsignmentDeadlineNotification::class, static fn (ConsignmentDeadlineNotification $n): bool => $n->stage === 'days_30' && $n->daysRemaining === 30);

    expect(csEnforce()['alerted_30'])->toBe(0);
    Notification::assertSentToTimes($this->actor, ConsignmentDeadlineNotification::class, 1);
    expect(ConsignmentStockLotPosition::query()->firstOrFail()->notified_30d_at)->not->toBeNull();
});

test('7 days before the deadline the team is alerted once more', function (): void {
    $agreement = csAgreement($this);
    csDispatch($this, $agreement, 10, now()->toDateString());
    csSetDeadline($agreement, now()->addDays(30)->toDateString());
    csEnforce();

    ConsignmentStockLotPosition::query()->get()->each(fn ($lot) => $lot->forceFill(['statutory_1year_deadline_date' => now()->addDays(7)->toDateString()])->save());

    expect(csEnforce()['alerted_7'])->toBe(1);
    Notification::assertSentTo($this->actor, ConsignmentDeadlineNotification::class, static fn (ConsignmentDeadlineNotification $n): bool => $n->stage === 'days_7');
    expect(csEnforce()['alerted_7'])->toBe(0);
});

test('at the deadline the lot is invoiced citing the original DDT and closed as expired', function (): void {
    $agreement = csAgreement($this);
    $dispatch = csDispatch($this, $agreement, 10, now()->subDays(365)->toDateString());
    csSetDeadline($agreement, now()->toDateString());
    $warehouseId = (string) ConsignmentAndApprovalStockAgreement::query()->findOrFail($agreement)->virtual_logical_warehouse_id;

    $summary = csEnforce();

    expect($summary['invoiced_lots'])->toBe(1)->and($summary['declarations'])->toHaveCount(1)->and($summary['failures'])->toBe(0);

    $lot = ConsignmentStockLotPosition::query()->firstOrFail();
    $declaration = ConsignmentConsumptionDeclaration::query()->findOrFail($summary['declarations'][0]);
    $invoice = SalesInvoice::query()->with('items')->findOrFail($declaration->generated_invoice_or_self_invoice_id);

    expect($lot->status->value)->toBe('expired_invoiced')
        ->and($lot->remaining_open_qty_at_partner)->toBe(0.0)
        ->and($lot->consumed_invoiced_qty)->toBe(10.0)
        ->and($declaration->declaration_type->value)->toBe('expiry_auto_invoice')
        ->and($declaration->generated_document_type)->toBe('sales_invoice')
        ->and($invoice->items[0]->description)->toContain($dispatch['ddt_number'])
        ->and((float) $invoice->items[0]->quantity)->toBe(10.0)
        ->and(csOnHand($this, $warehouseId))->toBe(0.0)
        ->and(ConsignmentRegisterEntry::query()->where('movement_type', 'expiry_invoice')->firstOrFail()->fiscal_note)->toBe('IT_EU.EXPIRY');

    Notification::assertSentTo($this->actor, ConsignmentDeadlineNotification::class, static fn (ConsignmentDeadlineNotification $n): bool => $n->stage === 'expired' && $n->autoInvoiced);

    expect(csEnforce()['invoiced_lots'])->toBe(0)->and(SalesInvoice::query()->count())->toBe(1);
});

test('the lots of one agreement that expire together are invoiced on a single document', function (): void {
    $agreement = csAgreement($this);
    csDispatch($this, $agreement, 4, now()->subDays(400)->toDateString());
    csDispatch($this, $agreement, 6, now()->subDays(380)->toDateString());
    csSetDeadline($agreement, now()->subDay()->toDateString());

    $summary = csEnforce();
    $invoice = SalesInvoice::query()->with('items')->firstOrFail();

    expect($summary['invoiced_lots'])->toBe(2)->and($summary['declarations'])->toHaveCount(1)->and($invoice->items)->toHaveCount(2)->and(SalesInvoice::query()->count())->toBe(1);
});

test('in Italy and the EU the invoice at the deadline is mandatory even when the agreement does not ask for it', function (): void {
    $agreement = csAgreement($this, null, ['auto_invoice_on_expiry' => false]);
    csDispatch($this, $agreement, 10, now()->subDays(365)->toDateString());
    csSetDeadline($agreement, now()->toDateString());

    expect(csEnforce()['invoiced_lots'])->toBe(1)->and(SalesInvoice::query()->count())->toBe(1);
});

test('in Switzerland the lot is invoiced at the deadline only when the agreement asks for it', function (): void {
    $manual = csAgreement($this, null, ['fiscal_jurisdiction' => 'CH', 'auto_invoice_on_expiry' => false, 'statutory_max_days_limit' => 730]);
    csDispatch($this, $manual, 10, now()->subDays(730)->toDateString());
    csSetDeadline($manual, now()->subDay()->toDateString());

    $summary = csEnforce();

    expect($summary['invoiced_lots'])->toBe(0)->and($summary['expired_lots'])->toBe(1)->and(SalesInvoice::query()->count())->toBe(0)
        ->and(ConsignmentStockLotPosition::query()->firstOrFail()->status->value)->toBe('open');
    Notification::assertSentTo($this->actor, ConsignmentDeadlineNotification::class, static fn (ConsignmentDeadlineNotification $n): bool => $n->stage === 'expired' && ! $n->autoInvoiced);

    $automatic = csAgreement($this, null, ['fiscal_jurisdiction' => 'CH', 'auto_invoice_on_expiry' => true, 'statutory_max_days_limit' => 730]);
    csDispatch($this, $automatic, 5, now()->subDays(730)->toDateString());
    csSetDeadline($automatic, now()->subDay()->toDateString());

    expect(csEnforce()['invoiced_lots'])->toBe(1)->and(SalesInvoice::query()->count())->toBe(1);
});

test('a passive consignment that expires drafts a purchase order instead of an invoice', function (): void {
    $supplier = csSupplier($this);
    $agreement = csAgreement($this, $supplier, ['direction' => 'inbound_from_supplier']);
    csDispatch($this, $agreement, 10, now()->subDays(365)->toDateString(), ['supplier_ddt_number' => 'FORN-DDT-5']);
    csSetDeadline($agreement, now()->toDateString());

    csEnforce();

    expect(PurchaseOrder::query()->count())->toBe(1)->and(SalesInvoice::query()->count())->toBe(0)
        ->and(ConsignmentStockLotPosition::query()->firstOrFail()->status->value)->toBe('expired_invoiced');
});

test('the artisan command runs the enforcement for every company', function (): void {
    $agreement = csAgreement($this);
    csDispatch($this, $agreement, 10, now()->subDays(365)->toDateString());
    csSetDeadline($agreement, now()->toDateString());

    $this->artisan('consignment-stock:enforce-deadlines', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();

    expect(SalesInvoice::query()->count())->toBe(1);
});
