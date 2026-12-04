<?php

declare(strict_types=1);

use Modules\SupplierPortal\Enums\ComplianceScope;
use Modules\SupplierPortal\Enums\PortalUserRole;
use Modules\SupplierPortal\Enums\VerificationStatus;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Services\DocumentExpiryAlertService;

beforeEach(function (): void {
    $this->travelTo('2028-03-10 08:00:00');
});

/**
 * @param  array<string, mixed>  $attributes
 */
function sqUnsavedSubmission(string $status, ?string $expiresAt, array $attributes = []): SupplierDocumentSubmission
{
    return new SupplierDocumentSubmission(['status' => $status, 'expires_at' => $expiresAt, ...$attributes]);
}

test('the stored statuses map to the verification statuses of the dossier', function (): void {
    expect(sqUnsavedSubmission('submitted', null)->verificationStatus())->toBe(VerificationStatus::PendingReview)
        ->and(sqUnsavedSubmission('accepted', '2028-06-01')->verificationStatus())->toBe(VerificationStatus::Approved)
        ->and(sqUnsavedSubmission('accepted', null)->verificationStatus())->toBe(VerificationStatus::Approved)
        ->and(sqUnsavedSubmission('rejected', null)->verificationStatus())->toBe(VerificationStatus::Rejected)
        ->and(sqUnsavedSubmission('expired', '2028-03-01')->verificationStatus())->toBe(VerificationStatus::Expired)
        ->and(sqUnsavedSubmission('superseded', '2028-06-01')->verificationStatus())->toBe(VerificationStatus::Superseded);
});

test('an accepted document is APPROVED through its expiry day and EXPIRED the day after, before the scan stores it', function (): void {
    expect(sqUnsavedSubmission('accepted', '2028-03-10')->verificationStatus())->toBe(VerificationStatus::Approved)
        ->and(sqUnsavedSubmission('accepted', '2028-03-10')->isValidApproved())->toBeTrue()
        ->and(sqUnsavedSubmission('accepted', '2028-03-09')->verificationStatus())->toBe(VerificationStatus::Expired)
        ->and(sqUnsavedSubmission('accepted', '2028-03-09')->isValidApproved())->toBeFalse()
        ->and(sqUnsavedSubmission('expired', '2028-12-31')->isValidApproved())->toBeFalse();
});

test('the countdown counts whole days to the expiry date and is negative once expired', function (): void {
    expect(sqUnsavedSubmission('accepted', '2028-04-09')->daysToExpiry())->toBe(30)
        ->and(sqUnsavedSubmission('accepted', '2028-03-10')->daysToExpiry())->toBe(0)
        ->and(sqUnsavedSubmission('accepted', '2028-03-05')->daysToExpiry())->toBe(-5)
        ->and(sqUnsavedSubmission('accepted', null)->daysToExpiry())->toBeNull();
});

test('every verification status keeps the stored statuses it maps from', function (): void {
    expect(VerificationStatus::PendingReview->storedStatuses())->toBe(['submitted'])
        ->and(VerificationStatus::Approved->storedStatuses())->toBe(['accepted'])
        ->and(VerificationStatus::Rejected->storedStatuses())->toBe(['rejected'])
        ->and(VerificationStatus::Expired->storedStatuses())->toBe(['expired'])
        ->and(VerificationStatus::Superseded->storedStatuses())->toBe(['superseded'])
        ->and(SupplierDocumentSubmission::Statuses)->toContain('expired');
});

test('a requirement without steps alerts at 30, 15 and 7 days plus its own window, and on the expiry day', function (): void {
    expect((new DocumentRequirement(['alert_days' => 30]))->effectiveAlertSteps())->toBe([30, 15, 7, 0])
        ->and((new DocumentRequirement(['alert_days' => 45]))->effectiveAlertSteps())->toBe([45, 30, 15, 7, 0])
        ->and((new DocumentRequirement(['alert_days' => 10]))->effectiveAlertSteps())->toBe([30, 15, 10, 7, 0])
        ->and((new DocumentRequirement(['alert_days' => 30, 'alert_thresholds' => [60, 14, 3]]))->effectiveAlertSteps())->toBe([60, 14, 3, 0])
        ->and((new DocumentRequirement(['alert_days' => 30, 'alert_thresholds' => [3, 14, 14, 0]]))->effectiveAlertSteps())->toBe([14, 3, 0]);
});

test('a document reaches the smallest alert step that is not below its days left', function (): void {
    $service = app(DocumentExpiryAlertService::class);
    $steps = [30, 15, 7, 0];

    expect($service->stepFor(45, $steps))->toBeNull()
        ->and($service->stepFor(31, $steps))->toBeNull()
        ->and($service->stepFor(30, $steps))->toBe(30)
        ->and($service->stepFor(19, $steps))->toBe(30)
        ->and($service->stepFor(15, $steps))->toBe(15)
        ->and($service->stepFor(8, $steps))->toBe(15)
        ->and($service->stepFor(7, $steps))->toBe(7)
        ->and($service->stepFor(1, $steps))->toBe(7)
        ->and($service->stepFor(0, $steps))->toBe(0)
        ->and($service->stepFor(-1, $steps))->toBe(0)
        ->and($service->stepFor(-90, $steps))->toBe(0);
});

test('the older threshold helper keeps working with the alert window of a requirement', function (): void {
    $service = app(DocumentExpiryAlertService::class);

    expect($service->thresholdFor(60, 30))->toBeNull()
        ->and($service->thresholdFor(19, 30))->toBe(30)
        ->and($service->thresholdFor(2, 30))->toBe(7)
        ->and($service->thresholdFor(0, 30))->toBe(0)
        ->and($service->thresholdFor(-3, 30))->toBe(0)
        ->and($service->thresholdFor(40, 45))->toBe(45);
});

test('an override scope covers the operation of its own scope, and both', function (): void {
    expect(ComplianceScope::Both->covers(ComplianceScope::PurchaseOrder))->toBeTrue()
        ->and(ComplianceScope::Both->covers(ComplianceScope::Payment))->toBeTrue()
        ->and(ComplianceScope::PurchaseOrder->covers(ComplianceScope::PurchaseOrder))->toBeTrue()
        ->and(ComplianceScope::PurchaseOrder->covers(ComplianceScope::Payment))->toBeFalse()
        ->and(ComplianceScope::Payment->covers(ComplianceScope::PurchaseOrder))->toBeFalse();
});

test('only owners and administrators of a supplier organisation manage its users', function (): void {
    expect(PortalUserRole::Owner->managesUsers())->toBeTrue()
        ->and(PortalUserRole::Admin->managesUsers())->toBeTrue()
        ->and(PortalUserRole::Accounting->managesUsers())->toBeFalse()
        ->and(PortalUserRole::Logistics->managesUsers())->toBeFalse()
        ->and(PortalUserRole::Quality->managesUsers())->toBeFalse()
        ->and(PortalUserRole::values())->toBe(['OWNER', 'ADMIN', 'ACCOUNTING', 'LOGISTICS', 'QUALITY']);
});
