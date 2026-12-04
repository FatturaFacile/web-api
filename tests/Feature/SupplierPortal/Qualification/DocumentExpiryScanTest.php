<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Scheduling\Schedule;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\App;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Notification;
use Modules\Procurement\Contracts\SupplierComplianceGateInterface;
use Modules\SupplierPortal\Events\SupplierComplianceChanged;
use Modules\SupplierPortal\Models\DocumentExpiryAlert;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Notifications\SupplierDocumentExpiringNotification;
use Modules\SupplierPortal\Notifications\SupplierDocumentExpiryPortalNotification;
use Modules\SupplierPortal\Services\SupplierComplianceService;

require_once __DIR__.'/Support/QualificationHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    $this->travelTo('2028-03-10 05:50:00');
    $this->tenant = sqTenant();
    $this->admin = sqMember($this->tenant, 'admin', [], 'de');
    $this->buyer = sqMember($this->tenant, 'purchasing', [], 'it');
    $this->quality = sqMember($this->tenant, 'quality', [], 'fr');
    $this->accountant = sqMember($this->tenant, 'accountant', [], 'en');
    $this->supplier = sqSupplier($this->tenant);
    $this->requirement = sqRequirement($this->tenant, 'DURC');
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @return list<int>
 */
function sqAlertSteps(string $submissionId): array
{
    return DocumentExpiryAlert::query()->withoutGlobalScopes()->where('submission_id', $submissionId)->pluck('threshold_days')->map(static fn ($step): int => (int) $step)->sort()->values()->all();
}

function sqScan(): void
{
    test()->artisan('supplier-portal:alert-expiring-documents')->assertSuccessful();
}

test('a document alerts at 30, 15 and 7 days before its expiry and on the expiry day, once each, then becomes EXPIRED', function (): void {
    Event::fake([SupplierComplianceChanged::class]);
    $document = sqDocument($this->tenant, $this->supplier, $this->requirement, 'accepted', '2028-04-09');
    $documentId = (string) $document->id;
    $steps = static fn (): array => sqAlertSteps($documentId);

    $this->travelTo('2028-03-10 05:50:00');
    sqScan();
    sqScan();
    expect($steps())->toBe([30]);

    $this->travelTo('2028-03-11 05:50:00');
    sqScan();
    expect($steps())->toBe([30]);

    $this->travelTo('2028-03-25 05:50:00');
    sqScan();
    expect($steps())->toBe([15, 30]);

    $this->travelTo('2028-04-02 05:50:00');
    sqScan();
    sqScan();
    expect($steps())->toBe([7, 15, 30]);

    $this->travelTo('2028-04-09 05:50:00');
    sqScan();
    expect($steps())->toBe([0, 7, 15, 30])->and($document->refresh()->status)->toBe('accepted');

    $this->travelTo('2028-04-10 05:50:00');
    sqScan();
    sqScan();
    expect($steps())->toBe([0, 7, 15, 30])->and($document->refresh()->status)->toBe('expired')->and($document->expired_at)->not->toBeNull();

    $notifications = $this->admin->notifications()->get();
    expect($notifications->pluck('data.days_left')->sort()->values()->all())->toBe([0, 7, 15, 30])
        ->and($notifications->firstWhere('data.days_left', 0)['data']['message_key'])->toBe('SUPPLIER_QUALIFICATION.NOTIFICATION.EXPIRY_DAY')
        ->and($notifications->firstWhere('data.days_left', 15)['data']['message_key'])->toBe('SUPPLIER_QUALIFICATION.NOTIFICATION.EXPIRING')
        ->and($notifications->firstWhere('data.days_left', 30)['data']['is_blocking'])->toBeTrue();

    Event::assertDispatched(SupplierComplianceChanged::class, fn (SupplierComplianceChanged $event): bool => $event->supplierId === (string) $this->supplier->id);
});

test('a document first seen overdue is alerted once as expired and moved to EXPIRED with the history kept', function (): void {
    $document = sqDocument($this->tenant, $this->supplier, $this->requirement, 'accepted', '2028-03-01', ['reference' => 'DURC-OLD', 'reviewed_by' => (string) $this->admin->id]);

    sqScan();
    sqScan();

    $document->refresh();
    $notification = $this->admin->notifications()->sole();

    expect(sqAlertSteps((string) $document->id))->toBe([0])
        ->and($notification->data['type'])->toBe('supplier_document_expired')->and($notification->data['message_key'])->toBe('SUPPLIER_QUALIFICATION.NOTIFICATION.EXPIRED')->and($notification->data['days_left'])->toBe(-9)
        ->and($document->status)->toBe('expired')->and($document->reference)->toBe('DURC-OLD')->and($document->reviewed_by)->toBe((string) $this->admin->id)->and($document->expires_at->toDateString())->toBe('2028-03-01');
});

test('purchasing, quality, administrators and the supplier are notified, each in their own language, and others are not', function (): void {
    Notification::fake();
    sqPortalUser($this->tenant, $this->supplier, 'OWNER', 'ACTIVE', ['locale' => 'en']);
    sqPortalUser($this->tenant, $this->supplier, 'QUALITY', 'ACTIVE', ['locale' => 'de']);
    sqPortalUser($this->tenant, $this->supplier, 'ADMIN', 'SUSPENDED', ['locale' => 'fr']);
    sqDocument($this->tenant, $this->supplier, $this->requirement, 'accepted', '2028-03-20');

    sqScan();

    foreach ([[$this->admin, 'de'], [$this->buyer, 'it'], [$this->quality, 'fr']] as [$user, $locale]) {
        Notification::assertSentTo($user, SupplierDocumentExpiringNotification::class, fn (SupplierDocumentExpiringNotification $notification): bool => $notification->locale === $locale && $notification->daysLeft === 10 && $notification->isBlocking);
    }

    Notification::assertNotSentTo($this->accountant, SupplierDocumentExpiringNotification::class);

    $portalUsers = app(TenantContext::class)->runWithTenant($this->tenant, fn () => SupplierPortalUser::query()->get()->keyBy('org_role'));
    Notification::assertSentTo($portalUsers['OWNER'], SupplierDocumentExpiryPortalNotification::class, fn (SupplierDocumentExpiryPortalNotification $notification): bool => $notification->locale === 'en' && $notification->isBlocking);
    Notification::assertSentTo($portalUsers['QUALITY'], SupplierDocumentExpiryPortalNotification::class, fn (SupplierDocumentExpiryPortalNotification $notification): bool => $notification->locale === 'de');
    Notification::assertNotSentTo($portalUsers['ADMIN'], SupplierDocumentExpiryPortalNotification::class);
    Notification::assertSentTimes(SupplierDocumentExpiryPortalNotification::class, 2);
});

test('a supplier without active portal users is told by email at its invitation address', function (): void {
    Notification::fake();
    sqOnboarding($this->tenant, $this->supplier, 'IT', 'approved');
    sqDocument($this->tenant, $this->supplier, $this->requirement, 'accepted', '2028-03-12');

    sqScan();

    Notification::assertSentOnDemand(SupplierDocumentExpiryPortalNotification::class, fn (SupplierDocumentExpiryPortalNotification $notification, array $channels, object $notifiable): bool => $notifiable->routes['mail'] === 'forn@qualifica.example' && $channels === ['mail'] && $notification->daysLeft === 2);
});

test('the notification texts come from the language files in the language of the recipient', function (): void {
    $expected = [
        'it' => ['Documento in scadenza', 'Documento in scadenza oggi', 'Documento scaduto'],
        'en' => ['Document expiring', 'Document expires today', 'Document expired'],
        'de' => ['Dokument läuft ab', 'Dokument läuft heute ab', 'Dokument abgelaufen'],
        'fr' => ['Document bientôt expiré', "Document expirant aujourd'hui", 'Document expiré'],
    ];

    foreach ($expected as $locale => [$expiring, $today, $expired]) {
        App::setLocale($locale);

        foreach ([[5, $expiring], [0, $today], [-3, $expired]] as [$daysLeft, $subject]) {
            $mail = (new SupplierDocumentExpiringNotification('ACME Srl', 'Fallback name', '2028-03-15', $daysLeft, 'supplier-id', true, 'DURC'))->toMail($this->admin);
            expect($mail->subject)->toStartWith($subject)->and(implode(' ', $mail->introLines))->toContain('ACME Srl')->toContain('DURC');
        }

        $portal = (new SupplierDocumentExpiryPortalNotification('ACME Srl', 'Fallback name', '2028-03-15', 5, true, 'requirement-id', 'DURC'))->toMail($this->admin);
        expect(count($portal->introLines))->toBe(3);
    }

    App::setLocale('en');
    $custom = (new SupplierDocumentExpiringNotification('ACME Srl', 'Company specific certificate', '2028-03-15', 5, 'supplier-id', false, 'CUSTOM_CODE'))->toMail($this->admin);
    expect(implode(' ', $custom->introLines))->toContain('Company specific certificate')->not->toContain('blocking');
});

test('a requirement with its own alert steps and an older one with only an alert window are both honoured', function (): void {
    $steps = sqRequirement($this->tenant, 'SOA', ['alert_thresholds' => [60, 14], 'alert_days' => 60, 'criticality' => 'WARNING', 'sort_order' => 20]);
    $legacy = sqRequirement($this->tenant, 'ANTIMAFIA', ['alert_thresholds' => null, 'alert_days' => 45, 'criticality' => 'WARNING', 'sort_order' => 30]);
    $soa = sqDocument($this->tenant, $this->supplier, $steps, 'accepted', '2028-05-04');
    $antimafia = sqDocument($this->tenant, $this->supplier, $legacy, 'accepted', '2028-04-19');

    sqScan();
    expect(sqAlertSteps((string) $soa->id))->toBe([60])->and(sqAlertSteps((string) $antimafia->id))->toBe([45]);

    $this->travelTo('2028-04-05 05:50:00');
    sqScan();
    expect(sqAlertSteps((string) $soa->id))->toBe([60])->and(sqAlertSteps((string) $antimafia->id))->toBe([15, 45]);

    $this->travelTo('2028-04-21 05:50:00');
    sqScan();
    expect(sqAlertSteps((string) $soa->id))->toBe([14, 60])->and($antimafia->refresh()->status)->toBe('expired');
});

test('a warning document alerts and expires too, but never blocks the supplier', function (): void {
    $requirement = sqRequirement($this->tenant, 'ISO_9001', ['criticality' => 'WARNING', 'is_mandatory' => false, 'sort_order' => 20]);
    $document = sqDocument($this->tenant, $this->supplier, $requirement, 'accepted', '2028-03-09');

    sqScan();

    // The expired document alerts the staff; a rating downgrade of the supplier is a separate notification.
    $alerts = $this->admin->notifications()->get()->filter(static fn ($notification): bool => ($notification->data['type'] ?? null) !== 'vendor_rating_downgraded')->values();
    expect($document->refresh()->status)->toBe('expired')->and($alerts)->toHaveCount(1);
    expect($alerts->first()->data['is_blocking'])->toBeFalse();

    // The only blocking requirement of the company is switched off: the expired warning document stops nothing.
    app(TenantContext::class)->runWithTenant($this->tenant, fn () => $this->requirement->update(['is_active' => false]));
    $summary = app(SupplierComplianceService::class)->summary($this->supplier);

    expect($summary['is_blocked'])->toBeFalse()->and($summary['warning_count'])->toBe(1);
    app(SupplierComplianceGateInterface::class)->assertCanBePaid((string) $this->tenant->id, (string) $this->supplier->id);
});

test('the scan of a company never alerts the staff of another company, and --tenant limits it', function (): void {
    $other = sqTenant('Altra');
    $otherAdmin = sqMember($other, 'admin');
    $otherSupplier = sqSupplier($other);
    $otherRequirement = sqRequirement($other, 'DURC');
    sqDocument($this->tenant, $this->supplier, $this->requirement, 'accepted', '2028-03-20');
    sqDocument($other, $otherSupplier, $otherRequirement, 'accepted', '2028-03-20');

    $this->artisan('supplier-portal:alert-expiring-documents', ['--tenant' => (string) $other->id])->assertSuccessful();
    expect($otherAdmin->notifications()->count())->toBe(1)->and($this->admin->notifications()->count())->toBe(0);

    sqScan();
    expect($otherAdmin->notifications()->count())->toBe(1)->and($this->admin->notifications()->count())->toBe(1);
    expect($otherAdmin->notifications()->first()->data['supplier_id'])->toBe((string) $otherSupplier->id);
});

test('the daily scan is on the scheduler', function (): void {
    $commands = collect(app(Schedule::class)->events())->map(static fn ($event): string => (string) $event->command);

    expect($commands->contains(static fn (string $command): bool => str_contains($command, 'supplier-portal:alert-expiring-documents')))->toBeTrue();
});
