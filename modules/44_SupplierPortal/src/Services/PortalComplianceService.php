<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use Carbon\CarbonImmutable;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\DocumentRequirement;
use Modules\SupplierPortal\Models\SupplierDocumentSubmission;

/**
 * The compliance matrix of a supplier: for every document the buyer requires (ISO certificates, DURC, social insurance,
 * liability insurance, NDA, ...) the state of the latest document the supplier sent: missing, waiting for review, valid,
 * expiring, expired or rejected.
 */
final readonly class PortalComplianceService
{
    public const string Missing = 'missing';

    public const string PendingVerification = 'pending_verification';

    public const string Valid = 'valid';

    public const string Expiring = 'expiring';

    public const string Expired = 'expired';

    public const string Rejected = 'rejected';

    public function __construct(private SupplierSelfService $self, private SupplierDocumentService $documents) {}

    /**
     * @return list<array{requirement_id: string, code: string, name: string, is_mandatory: bool, requires_expiry: bool, state: string, submission_id: ?string, document_number: ?string, issued_at: ?string, expires_at: ?string, days_to_expiry: ?int, rejection_reason: ?string}>
     */
    public function matrix(Supplier $supplier): array
    {
        $onboarding = $this->self->onboardingOf($supplier);
        $requirements = $this->documents->requirementsForSupplier((string) $supplier->id, (string) ($onboarding->country ?? 'IT'));
        $latest = SupplierDocumentSubmission::query()
            ->where('supplier_id', $supplier->id)
            ->where('status', '!=', SupplierDocumentSubmission::Superseded)
            ->orderByDesc('created_at')
            ->get()
            ->groupBy('requirement_id')
            ->map(static fn ($group) => $group->first());

        return $requirements->map(function (DocumentRequirement $requirement) use ($latest): array {
            $submission = $latest->get($requirement->id);
            $days = $submission?->expires_at === null ? null : (int) CarbonImmutable::now()->startOfDay()->diffInDays(CarbonImmutable::parse($submission->expires_at)->startOfDay(), false);

            return [
                'requirement_id' => (string) $requirement->id,
                'code' => (string) $requirement->code,
                'name' => (string) $requirement->name,
                'is_mandatory' => (bool) $requirement->is_mandatory,
                'requires_expiry' => (bool) $requirement->requires_expiry,
                'state' => $this->state($submission, $days, (int) $requirement->alert_days),
                'submission_id' => $submission === null ? null : (string) $submission->id,
                'document_number' => $submission?->reference,
                'issued_at' => $submission?->issued_at?->toDateString(),
                'expires_at' => $submission?->expires_at?->toDateString(),
                'days_to_expiry' => $days,
                'rejection_reason' => $submission?->status === SupplierDocumentSubmission::Rejected ? $submission->rejection_reason : null,
            ];
        })->values()->all();
    }

    /**
     * Counts for the dashboard: documents expiring soon, expired, and mandatory ones missing or rejected.
     *
     * @return array{expiring: int, expired: int, missing: int, pending_verification: int}
     */
    public function counters(Supplier $supplier): array
    {
        $matrix = collect($this->matrix($supplier));

        return [
            'expiring' => $matrix->where('state', self::Expiring)->count(),
            'expired' => $matrix->where('state', self::Expired)->count(),
            'missing' => $matrix->where('is_mandatory', true)->whereIn('state', [self::Missing, self::Rejected])->count(),
            'pending_verification' => $matrix->where('state', self::PendingVerification)->count(),
        ];
    }

    private function state(?SupplierDocumentSubmission $submission, ?int $days, int $alertDays): string
    {
        if ($submission === null) {
            return self::Missing;
        }

        if ($submission->status === SupplierDocumentSubmission::Rejected) {
            return self::Rejected;
        }

        if ($days !== null && $days < 0) {
            return self::Expired;
        }

        if ($submission->status === SupplierDocumentSubmission::Submitted) {
            return self::PendingVerification;
        }

        return $days !== null && $days <= $alertDays ? self::Expiring : self::Valid;
    }
}
