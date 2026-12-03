<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Models\Contact;
use App\Models\User;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierQualificationService;
use Modules\SupplierPortal\Enums\PortalUserStatus;
use Modules\SupplierPortal\Models\DocumentExpiryAlert;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;
use Modules\SupplierPortal\Models\SupplierOnboarding;
use Modules\SupplierPortal\Models\SupplierPortalUser;
use Modules\SupplierPortal\Notifications\SupplierDocumentExpiringNotification;
use Modules\SupplierPortal\Notifications\SupplierDocumentExpiryPortalNotification;

/**
 * Daily scan of the accepted supplier documents of the active company. A document alerts once per step of its
 * requirement (30, 15 and 7 days before by default, and the day it expires: step 0; a document first seen overdue is
 * alerted under step 0 as well), both the purchasing and quality staff of the company and the supplier itself (its portal
 * users, or its contact). Then the documents past their expiry date move to EXPIRED (the history stays), the
 * qualification of the suppliers with an expired mandatory document is marked expired in the procurement module and the
 * risk flag of the suppliers involved is recalculated.
 */
final readonly class DocumentExpiryAlertService
{
    /**
     * Roles that receive the alerts when the company configures none.
     *
     * @var list<string>
     */
    public const array RecipientRoles = ['owner', 'admin', 'purchasing', 'procurement_manager', 'quality'];

    public function __construct(
        private SupplierDocumentService $documents,
        private SupplierQualificationService $qualification,
        private SupplierRiskService $risk,
        private SupplierPortalLedger $ledger,
    ) {}

    /**
     * @return array{alerts: int, qualifications_expired: int, suppliers_evaluated: int, documents_expired: int}
     */
    public function run(string $tenantId): array
    {
        $recipients = $this->recipients($tenantId);
        $alerts = 0;
        $touched = [];
        $windowDays = (int) (DocumentRequirement::query()->where('tenant_id', $tenantId)->get()->map(static fn (DocumentRequirement $requirement): int => $requirement->effectiveAlertSteps()[0])->max() ?? 30);

        foreach ($this->documents->expiring($windowDays) as $submission) {
            $daysLeft = (int) $submission->daysToExpiry();
            $threshold = $this->stepFor($daysLeft, $submission->requirement->effectiveAlertSteps());

            if ($threshold === null) {
                continue;
            }

            $touched[(string) $submission->supplier_id] = true;

            if (! $this->claim($submission, $threshold)) {
                continue;
            }

            $this->notifyStaff($recipients, $submission, $daysLeft);
            $this->notifySupplier($submission, $daysLeft);

            $this->ledger->record('SUPPLIER_DOCUMENT_EXPIRY_ALERTED', $submission, ['supplier_id' => $submission->supplier_id, 'threshold_days' => $threshold]);
            $alerts++;
        }

        $expiredDocuments = $this->documents->expireOverdue();

        foreach ($expiredDocuments as $document) {
            $touched[(string) $document->supplier_id] = true;
        }

        $expired = $this->qualification->expireQualifications();

        foreach (array_keys($touched) as $supplierId) {
            $supplier = Supplier::query()->find($supplierId);

            if ($supplier !== null) {
                $this->risk->evaluate($supplier);
            }
        }

        return ['alerts' => $alerts, 'qualifications_expired' => $expired, 'suppliers_evaluated' => count($touched), 'documents_expired' => $expiredDocuments->count()];
    }

    /**
     * The alert step a document has reached: the smallest step of the requirement that is not below the days left (an
     * overdue document is at step 0), or null while it is farther than the first step.
     *
     * @param  list<int>  $steps  from the farthest step to 0
     */
    public function stepFor(int $daysLeft, array $steps): ?int
    {
        if ($daysLeft <= 0) {
            return 0;
        }

        $reached = array_values(array_filter($steps, static fn (int $step): bool => $step >= $daysLeft));

        return $reached === [] ? null : min($reached);
    }

    /**
     * Which alert step a document has reached with the steps derived from the alert window of its requirement, or null
     * while it is outside every window. Kept for callers that only know the alert_days of a requirement.
     */
    public function thresholdFor(int $daysLeft, int $requirementAlertDays): ?int
    {
        return $this->stepFor($daysLeft, [...array_unique([...DocumentRequirement::DefaultAlertThresholds, $requirementAlertDays, (int) config('supplier_portal.final_alert_days')]), 0]);
    }

    private function claim(SupplierDocumentSubmission $submission, int $threshold): bool
    {
        $alert = DocumentExpiryAlert::query()->firstOrCreate(
            ['tenant_id' => $submission->tenant_id, 'submission_id' => $submission->id, 'threshold_days' => $threshold],
            ['sent_at' => now()],
        );

        return $alert->wasRecentlyCreated;
    }

    /**
     * @param  Collection<int, User>  $recipients
     */
    private function notifyStaff(Collection $recipients, SupplierDocumentSubmission $submission, int $daysLeft): void
    {
        foreach ($recipients as $user) {
            $user->notify((new SupplierDocumentExpiringNotification(
                (string) ($submission->supplier->company_name ?? ''),
                (string) $submission->requirement->name,
                $submission->expires_at->toDateString(),
                $daysLeft,
                (string) $submission->supplier_id,
                $submission->requirement->isBlocking(),
                (string) $submission->requirement->code,
            ))->locale($this->localeOf($user->locale ?? null)));
        }
    }

    /**
     * The portal users of the supplier get the in-app and email alert; a supplier without active users gets an email at
     * the address of its invitation or contact.
     */
    private function notifySupplier(SupplierDocumentSubmission $submission, int $daysLeft): void
    {
        $users = SupplierPortalUser::query()->where('supplier_id', $submission->supplier_id)->where('status', PortalUserStatus::Active->value)->get();

        $build = fn (): SupplierDocumentExpiryPortalNotification => new SupplierDocumentExpiryPortalNotification(
            (string) ($submission->supplier->company_name ?? ''),
            (string) $submission->requirement->name,
            $submission->expires_at->toDateString(),
            $daysLeft,
            $submission->requirement->isBlocking(),
            (string) $submission->requirement_id,
            (string) $submission->requirement->code,
        );

        foreach ($users as $user) {
            $user->notify($build()->locale($user->preferredLocale()));
        }

        if ($users->isNotEmpty()) {
            return;
        }

        $email = SupplierOnboarding::query()->where('supplier_id', $submission->supplier_id)->value('invitation_email')
            ?? Contact::query()->whereKey($submission->supplier->contact_id ?? $submission->supplier_id)->value('email');

        if (filled($email)) {
            Notification::route('mail', (string) $email)->notify($build()->locale((string) config('app.locale', 'it')));
        }
    }

    private function localeOf(?string $locale): string
    {
        return in_array($locale, ['it', 'de', 'fr', 'en'], true) ? (string) $locale : (string) config('app.locale', 'it');
    }

    /**
     * @return Collection<int, User>
     */
    private function recipients(string $tenantId): Collection
    {
        $roles = (array) config('supplier_qualification.internal_recipient_roles', self::RecipientRoles);
        $ids = DB::table('tenant_user')->where('tenant_id', $tenantId)->whereIn('role', $roles)->pluck('user_id')->all();

        return User::query()->whereIn('id', $ids)->get();
    }
}
