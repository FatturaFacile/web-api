<?php

declare(strict_types=1);

use App\Models\PassiveInvoice;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Mail;
use Illuminate\Validation\ValidationException;
use Modules\Procurement\Contracts\SupplierComplianceGateInterface;
use Modules\Procurement\Exceptions\SupplierComplianceBlockedException;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Services\ProcurementApprovalService;
use Modules\Procurement\Services\PurchaseOrderLifecycleService;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;
use Modules\SupplierPortal\Enums\ComplianceScope;
use Modules\SupplierPortal\Events\SupplierComplianceChanged;
use Modules\SupplierPortal\Exceptions\SupplierQualificationException;
use Modules\SupplierPortal\Models\ComplianceOverride;
use Modules\SupplierPortal\Services\ComplianceOverrideService;
use Modules\SupplierPortal\Services\SupplierComplianceGate;
use Modules\SupplierPortal\Services\SupplierComplianceService;
use Modules\SupplierPortal\Services\SupplierDocumentService;
use Modules\Treasury\Actions\ExportSupplierPaymentsAction;

require_once __DIR__.'/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    $this->travelTo('2028-03-10 09:00:00');
    $this->tenant = sqTenant();
    $this->admin = sqMember($this->tenant, 'admin');
    app(TenantContext::class)->setTenant($this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

function sqGate(): SupplierComplianceGateInterface
{
    return app(SupplierComplianceGateInterface::class);
}

function sqPurchaseOrder(string $supplierId, string $status = 'draft'): PurchaseOrder
{
    return app(TenantContext::class)->runWithTenant(test()->tenant, static fn (): PurchaseOrder => PurchaseOrder::factory()->create([
        'tenant_id' => test()->tenant->id,
        'supplier_id' => $supplierId,
        'status' => $status,
        'date' => '2028-03-10',
        'currency' => 'EUR',
        'exchange_rate' => 1,
        'total_net' => '1000.00',
        'net_amount' => '1000.00',
        'total_tax' => '220.00',
        'tax_amount' => '220.00',
        'total_amount' => '1220.00',
        'total_gross' => '1220.00',
    ]));
}

test('the compliance gate and the dossier status are bound to the supplier portal implementations', function (): void {
    expect(app(SupplierComplianceGateInterface::class))->toBeInstanceOf(SupplierComplianceGate::class)
        ->and(app(SupplierComplianceStatusInterface::class))->toBeInstanceOf(SupplierComplianceService::class);
});

test('a supplier without blocking requirements is never blocked', function (): void {
    $supplier = sqSupplier($this->tenant);

    sqGate()->assertCanReceivePurchaseOrder((string) $this->tenant->id, (string) $supplier->id);
    sqGate()->assertCanBePaid((string) $this->tenant->id, (string) $supplier->id);

    expect(app(SupplierComplianceStatusInterface::class)->blockingIssues((string) $this->tenant->id, (string) $supplier->id))->toBe([])
        ->and(app(SupplierComplianceStatusInterface::class)->completenessPercent((string) $this->tenant->id, (string) $supplier->id))->toBeNull();
});

test('a missing blocking document blocks orders and payments and names the document', function (): void {
    $supplier = sqSupplier($this->tenant);
    $requirement = sqRequirement($this->tenant, 'DURC');

    foreach ([['assertCanReceivePurchaseOrder', 'PURCHASE_ORDER'], ['assertCanBePaid', 'PAYMENT']] as [$method, $scope]) {
        try {
            sqGate()->{$method}((string) $this->tenant->id, (string) $supplier->id);
            $this->fail('The gate should have refused the operation.');
        } catch (SupplierComplianceBlockedException $e) {
            expect($e->scope)->toBe($scope)
                ->and($e->supplierId)->toBe((string) $supplier->id)
                ->and($e->issues)->toBe([['requirement_id' => (string) $requirement->id, 'code' => 'DURC', 'reason' => 'missing']])
                ->and($e->getMessage())->toContain('DURC');
        }
    }

    expect(app(SupplierComplianceStatusInterface::class)->blockingIssues((string) $this->tenant->id, (string) $supplier->id))->toHaveCount(1);
});

test('a rejected or expired blocking document blocks with the matching reason', function (): void {
    $reasonOf = static function (string $tenantId, string $supplierId): string {
        try {
            sqGate()->assertCanReceivePurchaseOrder($tenantId, $supplierId);
        } catch (SupplierComplianceBlockedException $e) {
            return $e->issues[0]['reason'];
        }

        return 'none';
    };

    $requirement = sqRequirement($this->tenant, 'DURC');
    $tenantId = (string) $this->tenant->id;

    $rejected = sqSupplier($this->tenant);
    sqDocument($this->tenant, $rejected, $requirement, 'rejected', null, ['rejection_reason' => 'Illegible']);
    $expiredByDate = sqSupplier($this->tenant);
    sqDocument($this->tenant, $expiredByDate, $requirement, 'accepted', '2028-03-09');
    $expiredStored = sqSupplier($this->tenant);
    sqDocument($this->tenant, $expiredStored, $requirement, 'expired', '2028-02-01');
    $pendingOnly = sqSupplier($this->tenant);
    sqDocument($this->tenant, $pendingOnly, $requirement, 'submitted', null);

    expect($reasonOf($tenantId, (string) $rejected->id))->toBe('rejected')
        ->and($reasonOf($tenantId, (string) $expiredByDate->id))->toBe('expired')
        ->and($reasonOf($tenantId, (string) $expiredStored->id))->toBe('expired')
        ->and($reasonOf($tenantId, (string) $pendingOnly->id))->toBe('missing');
});

test('a valid approved document unblocks the supplier, also on its expiry day, and a pending renewal does not block it again', function (): void {
    $supplier = sqSupplier($this->tenant);
    $requirement = sqRequirement($this->tenant, 'DURC');

    sqDocument($this->tenant, $supplier, $requirement, 'accepted', '2028-03-10');
    sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);

    sqGate()->assertCanReceivePurchaseOrder((string) $this->tenant->id, (string) $supplier->id);
    sqGate()->assertCanBePaid((string) $this->tenant->id, (string) $supplier->id);

    $this->travelTo('2028-03-11 09:00:00');
    expect(fn () => sqGate()->assertCanBePaid((string) $this->tenant->id, (string) $supplier->id))->toThrow(SupplierComplianceBlockedException::class);
});

test('a warning requirement never blocks, and requirements of another country, category or inactive ones do not apply', function (): void {
    $supplier = sqSupplier($this->tenant);
    $tenantId = (string) $this->tenant->id;

    sqRequirement($this->tenant, 'ISO_9001', ['criticality' => 'WARNING', 'is_mandatory' => false]);
    sqRequirement($this->tenant, 'UID_EXTRACT', ['country' => 'CH']);
    sqRequirement($this->tenant, 'SOA', ['supplier_category_id' => (string) Illuminate\Support\Str::uuid()]);
    sqRequirement($this->tenant, 'ANTIMAFIA', ['is_active' => false]);

    sqGate()->assertCanReceivePurchaseOrder($tenantId, (string) $supplier->id);

    $summary = app(SupplierComplianceService::class)->summary($supplier);
    expect($summary['is_blocked'])->toBeFalse()->and($summary['warning_count'])->toBe(1)->and($summary['required_count'])->toBe(0);

    // The category of the supplier makes a blocking requirement apply.
    sqRequirement($this->tenant, 'DVR_POS', ['supplier_category_id' => (string) $supplier->supplier_category_id]);
    expect(fn () => sqGate()->assertCanReceivePurchaseOrder($tenantId, (string) $supplier->id))->toThrow(SupplierComplianceBlockedException::class);
});

test('the country of the onboarding selects the requirements of a supplier', function (): void {
    $swiss = sqSupplier($this->tenant, [], 'IT');
    sqOnboarding($this->tenant, $swiss, 'CH');
    sqRequirement($this->tenant, 'BETREIBUNGSAUSZUG', ['country' => 'CH']);
    $italian = sqSupplier($this->tenant, [], 'IT');

    expect(fn () => sqGate()->assertCanBePaid((string) $this->tenant->id, (string) $swiss->id))->toThrow(SupplierComplianceBlockedException::class);
    sqGate()->assertCanBePaid((string) $this->tenant->id, (string) $italian->id);
});

test('completeness is the share of required documents that are approved and not expired', function (): void {
    $supplier = sqSupplier($this->tenant);
    $durc = sqRequirement($this->tenant, 'DURC');
    sqRequirement($this->tenant, 'INSURANCE_RC');
    sqRequirement($this->tenant, 'ISO_9001', ['criticality' => 'WARNING', 'is_mandatory' => false]);
    $status = app(SupplierComplianceStatusInterface::class);
    $tenantId = (string) $this->tenant->id;

    expect($status->completenessPercent($tenantId, (string) $supplier->id))->toBe('0.00');

    sqDocument($this->tenant, $supplier, $durc, 'accepted', '2028-12-31');
    expect($status->completenessPercent($tenantId, (string) $supplier->id))->toBe('50.00');
});

test('an emergency override lets the covered operation through, counts every use and covers only its scope', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC');
    $tenantId = (string) $this->tenant->id;
    $overrides = app(ComplianceOverrideService::class);

    $override = $overrides->grant($tenantId, $supplier, ComplianceScope::PurchaseOrder, 'Production line stopped', CarbonImmutable::now()->addDays(5), (string) $this->admin->id);

    sqGate()->assertCanReceivePurchaseOrder($tenantId, (string) $supplier->id);
    sqGate()->assertCanReceivePurchaseOrder($tenantId, (string) $supplier->id);
    expect(fn () => sqGate()->assertCanBePaid($tenantId, (string) $supplier->id))->toThrow(SupplierComplianceBlockedException::class)
        ->and($override->refresh()->use_count)->toBe(2)->and($override->last_used_at)->not->toBeNull();

    $both = $overrides->grant($tenantId, $supplier, ComplianceScope::Both, 'Month end payments', CarbonImmutable::now()->addDays(2), (string) $this->admin->id);
    sqGate()->assertCanBePaid($tenantId, (string) $supplier->id);
    expect($both->refresh()->use_count)->toBe(1);
});

test('an expired, revoked or foreign override never covers a blocked supplier', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC');
    $tenantId = (string) $this->tenant->id;
    $overrides = app(ComplianceOverrideService::class);
    $blocked = static function () use ($tenantId, $supplier): bool {
        try {
            sqGate()->assertCanBePaid($tenantId, (string) $supplier->id);

            return false;
        } catch (SupplierComplianceBlockedException) {
            return true;
        }
    };

    // Expired.
    $overrides->grant($tenantId, $supplier, ComplianceScope::Both, 'Short emergency', CarbonImmutable::now()->addDay(), (string) $this->admin->id);
    expect($blocked())->toBeFalse();
    $this->travelTo('2028-03-12 09:00:00');
    expect($blocked())->toBeTrue();

    // Revoked.
    $revoked =$overrides->grant($tenantId, $supplier, ComplianceScope::Both, 'Second emergency', CarbonImmutable::now()->addDays(3), (string) $this->admin->id);
    expect($blocked())->toBeFalse();
    $overrides->revoke($revoked, (string) $this->admin->id, 'Document arrived');
    expect($blocked())->toBeTrue()->and($revoked->refresh()->revoked_at)->not->toBeNull()->and($revoked->revoke_reason)->toBe('Document arrived');

    try {
        $overrides->revoke($revoked, (string) $this->admin->id, null);
        $this->fail('A revoked override cannot be revoked again.');
    } catch (SupplierQualificationException $e) {
        expect($e->errorCode)->toBe('override_already_revoked')->and($e->status)->toBe(409);
    }

    // Granted in another company for the same supplier id: ignored.
    $other = sqTenant('Altra');
    app(TenantContext::class)->runWithTenant($other, static fn (): ComplianceOverride => ComplianceOverride::create([
        'tenant_id' => $other->id,
        'supplier_id' => $supplier->id,
        'scope' => 'BOTH',
        'reason' => 'Foreign override',
        'granted_by' => (string) Illuminate\Support\Str::uuid(),
        'granted_at' => now(),
        'expires_at' => now()->addDays(10),
    ]));
    expect($blocked())->toBeTrue();
});

test('an override needs a reason and an expiry inside the allowed period', function (): void {
    $supplier = sqSupplier($this->tenant);
    $overrides = app(ComplianceOverrideService::class);
    $grant = fn (string $reason, CarbonImmutable $expiresAt) => $overrides->grant((string) $this->tenant->id, $supplier, ComplianceScope::Both, $reason, $expiresAt, (string) $this->admin->id);
    $codeOf = static function (callable $call): string {
        try {
            $call();
        } catch (SupplierQualificationException $e) {
            return $e->errorCode;
        }

        return 'none';
    };

    expect($codeOf(fn () => $grant('   ', CarbonImmutable::now()->addDay())))->toBe('override_reason_required')
        ->and($codeOf(fn () => $grant('Reason', CarbonImmutable::now()->subMinute())))->toBe('override_expiry_in_past')
        ->and($codeOf(fn () => $grant('Reason', CarbonImmutable::now()->addDays(91))))->toBe('override_expiry_too_far')
        ->and($codeOf(fn () => $grant('Reason', CarbonImmutable::now()->addDays(90))))->toBe('none');
});

test('submitting a purchase order for approval is refused for a blocked supplier and goes through with an override', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC');
    $order = sqPurchaseOrder((string) $supplier->id);

    expect(fn () => app(ProcurementApprovalService::class)->submit($order, $this->admin))->toThrow(SupplierComplianceBlockedException::class)
        ->and($order->fresh()->status)->toBe('draft');

    app(ComplianceOverrideService::class)->grant((string) $this->tenant->id, $supplier, ComplianceScope::PurchaseOrder, 'Urgent order', CarbonImmutable::now()->addDays(2), (string) $this->admin->id);
    app(ProcurementApprovalService::class)->submit($order, $this->admin);

    expect($order->fresh()->status)->toBe('approved');
});

test('sending an approved purchase order is refused for a blocked supplier until its document is approved', function (): void {
    $supplier = sqSupplier($this->tenant);
    $requirement = sqRequirement($this->tenant, 'DURC');
    $order = sqPurchaseOrder((string) $supplier->id, 'approved');

    expect(fn () => app(PurchaseOrderLifecycleService::class)->markSent($order))->toThrow(SupplierComplianceBlockedException::class)
        ->and($order->fresh()->status)->toBe('approved');

    sqDocument($this->tenant, $supplier, $requirement, 'accepted', '2028-12-31');
    $sent = app(PurchaseOrderLifecycleService::class)->markSent($order);

    expect($sent->status)->toBe('sent');
});

test('exporting the payment of a blocked supplier is refused, and an override lets the export reach the next check', function (): void {
    $supplier = sqSupplier($this->tenant);
    sqRequirement($this->tenant, 'DURC');
    $invoice = app(TenantContext::class)->runWithTenant($this->tenant, fn (): PassiveInvoice => PassiveInvoice::create([
        'tenant_id' => $this->tenant->id,
        'supplier_id' => $supplier->id,
        'invoice_number' => 'FP-QUAL-1',
        'date' => '2028-03-01',
        'total_amount' => 100,
        'currency' => 'EUR',
        'document_type' => 'TD01',
    ]));
    $export = fn () => app(ExportSupplierPaymentsAction::class)->export(['invoice_ids' => [(string) $invoice->id], 'format' => 'sepa'], (string) $this->admin->id, null);

    expect($export)->toThrow(SupplierComplianceBlockedException::class);

    app(ComplianceOverrideService::class)->grant((string) $this->tenant->id, $supplier, ComplianceScope::Payment, 'Salary related supplier', CarbonImmutable::now()->addDays(2), (string) $this->admin->id);

    // The company has no bank account: the export now fails on that, not on the compliance block.
    expect($export)->toThrow(ValidationException::class);
});

test('approving, rejecting and expiring a document announce the change of the compliance picture', function (): void {
    Event::fake([SupplierComplianceChanged::class]);
    $supplier = sqSupplier($this->tenant);
    $requirement = sqRequirement($this->tenant, 'DURC', ['validity_days' => null, 'requires_expiry' => false]);
    $documents = app(SupplierDocumentService::class);

    $first = sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);
    $documents->accept($first, ['expires_at' => '2028-03-20'], (string) $this->admin->id);
    $second = sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);
    $documents->reject($second, 'Illegible scan', (string) $this->admin->id, 'Ask for a clearer copy');

    Event::assertDispatchedTimes(SupplierComplianceChanged::class, 2);
    expect($second->refresh()->reviewer_notes)->toBe('Ask for a clearer copy')->and($second->status)->toBe('rejected');

    $this->travelTo('2028-03-25 09:00:00');
    $expired = app(TenantContext::class)->runWithTenant($this->tenant, fn () => $documents->expireOverdue());

    Event::assertDispatchedTimes(SupplierComplianceChanged::class, 3);
    expect($expired)->toHaveCount(1)->and($first->refresh()->status)->toBe('expired')->and($first->expired_at)->not->toBeNull();
    Event::assertDispatched(SupplierComplianceChanged::class, fn (SupplierComplianceChanged $event): bool => $event->tenantId === (string) $this->tenant->id && $event->supplierId === (string) $supplier->id);
});

test('a renewal supersedes the expired document and keeps it as history', function (): void {
    $supplier = sqSupplier($this->tenant);
    $requirement = sqRequirement($this->tenant, 'DURC');
    $documents = app(SupplierDocumentService::class);
    $old = sqDocument($this->tenant, $supplier, $requirement, 'expired', '2028-02-01');
    $renewal = sqDocument($this->tenant, $supplier, $requirement, 'submitted', null);

    $documents->accept($renewal, ['expires_at' => '2028-09-01'], (string) $this->admin->id);

    expect($old->refresh()->status)->toBe('superseded')->and($old->superseded_by_id)->toBe($renewal->id)
        ->and($documents->history((string) $supplier->id, (string) $requirement->id))->toHaveCount(2);
    sqGate()->assertCanReceivePurchaseOrder((string) $this->tenant->id, (string) $supplier->id);
});
