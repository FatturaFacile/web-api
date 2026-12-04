<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use Carbon\CarbonImmutable;
use DateTimeImmutable;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertSeverity;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ComplianceLevel;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Domain\Services\GuardCompliancePolicy;
use Modules\PrivateSecurityVigilance\Domain\Services\LicenseStatusCalculator;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\ComplianceReport;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\LicenseSnapshot;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;

/**
 * Guard compliance: the hard blocking check of an assignment, the expiry matrix of the whole roster, the stored verification status of the documents and
 * the proactive expiry alerts (30 / 15 / 7 / 0 days before the expiry).
 */
final class ComplianceService
{
    public function __construct(
        private readonly GuardCompliancePolicy $policy,
        private readonly LicenseStatusCalculator $statuses,
        private readonly AlertService $alerts,
        private readonly AuditLedgerInterface $audit,
    ) {}

    public function evaluate(SecurityGuard $guard, ServiceType $service, bool $armed, DateTimeImmutable $until): ComplianceReport
    {
        return $this->policy->evaluate($guard->qualification, $guard->jurisdiction_profile, $guard->is_active, $this->snapshots($guard), $service, $armed, $until);
    }

    /**
     * Refuses the assignment with the full list of violations, leaving an audit entry and an alert in the operations room.
     *
     * @throws PrivateSecurityException guard_not_compliant
     */
    public function assertEligible(SecurityGuard $guard, ServiceType $service, bool $armed, DateTimeImmutable $until, string $context): void
    {
        $report = $this->evaluate($guard, $service, $armed, $until);

        if ($report->eligible) {
            return;
        }

        $this->audit->record('ASSIGNMENT_BLOCKED', $guard, null, ['context' => $context, 'service_type' => $service->value, 'requires_armed_guard' => $armed, 'until' => $until->format('Y-m-d'), 'violations' => $report->violations], AlertService::MODULE_CODE);
        $this->alerts->raise(
            AlertType::EXPIRED_GUARD_CREDENTIAL_ATTEMPT,
            AlertSeverity::HIGH,
            'PRIVATE_SECURITY.ALERT.EXPIRED_GUARD_CREDENTIAL_ATTEMPT',
            $guard->full_name,
            ['guard_id' => (string) $guard->id, 'badge_number' => $guard->badge_number, 'service_type' => $service->value, 'violations' => $report->violations],
            'security_guard',
            (string) $guard->id,
            'blocked:'.$guard->id.':'.$service->value.':'.($armed ? 'a' : 'u').':'.$until->format('Y-m-d'),
        );

        throw PrivateSecurityException::complianceBlocked($report->violations);
    }

    /**
     * @return list<LicenseSnapshot>
     */
    public function snapshots(SecurityGuard $guard): array
    {
        return $guard->licenses->map(static fn (FirearmLicense $license): LicenseSnapshot => new LicenseSnapshot(
            $license->document_type,
            $license->expiry_date->toImmutable(),
            (int) $license->grace_days,
            $license->verification_status,
        ))->values()->all();
    }

    /**
     * Status of a stored document on a day (suspended and revoked are authority decisions that never lapse).
     */
    public function licenseStatus(FirearmLicense $license, ?DateTimeImmutable $on = null): VerificationStatus
    {
        return $this->statuses->status(
            new LicenseSnapshot($license->document_type, $license->expiry_date->toImmutable(), (int) $license->grace_days, $license->verification_status),
            $on ?? CarbonImmutable::now(),
            (int) config('private_security_vigilance.compliance.expiring_soon_days'),
        );
    }

    public function daysRemaining(FirearmLicense $license, ?DateTimeImmutable $on = null): int
    {
        return $this->statuses->daysRemaining($license->expiry_date->toImmutable(), $on ?? CarbonImmutable::now());
    }

    /**
     * Stores the computed status of every document that lapsed or comes close to the expiry.
     *
     * @return int documents whose stored status changed
     */
    public function refreshStatuses(?DateTimeImmutable $on = null): int
    {
        $changed = 0;

        foreach (FirearmLicense::query()->whereNotIn('verification_status', [VerificationStatus::SUSPENDED->value, VerificationStatus::REVOKED->value])->get() as $license) {
            $status = $this->licenseStatus($license, $on);

            if ($status !== $license->verification_status) {
                $license->forceFill(['verification_status' => $status->value])->save();
                $changed++;
            }
        }

        return $changed;
    }

    /**
     * Matrix of the roster: one row per active guard with every document, its days remaining and the overall level.
     *
     * @return list<array<string, mixed>>
     */
    public function matrix(?DateTimeImmutable $on = null): array
    {
        $on ??= CarbonImmutable::now();
        $rows = [];

        foreach (SecurityGuard::query()->with('licenses')->where('is_active', true)->orderBy('full_name')->get() as $guard) {
            $documents = [];

            foreach (DocumentType::cases() as $type) {
                $licenses = $guard->licenses->where('document_type', $type)->sortByDesc('expiry_date')->values();
                /** @var FirearmLicense|null $license */
                $license = $licenses->first();
                $documents[$type->value] = $license === null ? null : [
                    'id' => (string) $license->id,
                    'document_number' => $license->document_number,
                    'expiry_date' => $license->expiry_date->toDateString(),
                    'days_remaining' => $this->daysRemaining($license, $on),
                    'status' => $this->licenseStatus($license, $on)->value,
                ];
            }

            $rows[] = [
                'guard_id' => (string) $guard->id,
                'badge_number' => $guard->badge_number,
                'full_name' => $guard->full_name,
                'qualification' => $guard->qualification->value,
                'jurisdiction_profile' => $guard->jurisdiction_profile->value,
                'level' => $this->level($guard, $on)->value,
                'documents' => $documents,
            ];
        }

        return $rows;
    }

    /**
     * Overall level of a guard in the natural service of the qualification: blocked when a required document is missing or invalid today,
     * expiring soon when a required document ends within the warning window, compliant otherwise.
     */
    public function level(SecurityGuard $guard, ?DateTimeImmutable $on = null): ComplianceLevel
    {
        $on ??= CarbonImmutable::now();
        [$service, $armed] = $this->naturalService($guard->qualification);
        $report = $this->policy->evaluate($guard->qualification, $guard->jurisdiction_profile, $guard->is_active, $this->snapshots($guard), $service, $armed, $on);

        if (! $report->eligible) {
            return ComplianceLevel::BLOCKED;
        }

        $soon = (int) config('private_security_vigilance.compliance.expiring_soon_days');

        foreach ($this->policy->requiredDocuments($guard->jurisdiction_profile, $service, $armed) as $type) {
            foreach ($guard->licenses->where('document_type', $type) as $license) {
                if ($this->statuses->daysRemaining($license->expiry_date->toImmutable(), $on) <= $soon && $this->licenseStatus($license, $on) === VerificationStatus::EXPIRING_SOON) {
                    return ComplianceLevel::EXPIRING_SOON;
                }
            }
        }

        return ComplianceLevel::COMPLIANT;
    }

    /**
     * Proactive alerts: documents that end in 30 / 15 / 7 days or today.
     *
     * @return int alerts raised
     */
    public function scanExpiring(?DateTimeImmutable $on = null): int
    {
        $on ??= CarbonImmutable::now();
        $thresholds = array_map('intval', (array) config('private_security_vigilance.compliance.alert_thresholds_days'));
        $raised = 0;
        $this->refreshStatuses($on);

        foreach (FirearmLicense::query()->with('securityGuard')->whereNotIn('verification_status', [VerificationStatus::SUSPENDED->value, VerificationStatus::REVOKED->value])->get() as $license) {
            $days = $this->daysRemaining($license, $on);

            if (! in_array($days, $thresholds, true) || $license->securityGuard === null) {
                continue;
            }

            $this->alerts->raise(
                AlertType::CREDENTIAL_EXPIRING,
                $days <= 7 ? ($days === 0 ? AlertSeverity::CRITICAL : AlertSeverity::HIGH) : AlertSeverity::MEDIUM,
                'PRIVATE_SECURITY.ALERT.CREDENTIAL_EXPIRING',
                $license->securityGuard->full_name,
                ['guard_id' => (string) $license->security_guard_id, 'license_id' => (string) $license->id, 'document_type' => $license->document_type->value, 'expiry_date' => $license->expiry_date->toDateString(), 'days_remaining' => $days],
                'firearm_license',
                (string) $license->id,
                'expiring:'.$license->id.':'.$days.':'.Carbon::parse($license->expiry_date)->toDateString(),
            );
            $raised++;
        }

        return $raised;
    }

    /**
     * @return array{0: ServiceType, 1: bool}
     */
    private function naturalService(QualificationType $qualification): array
    {
        return match ($qualification) {
            QualificationType::ARMED_GPG => [ServiceType::FIXED_GUARDING, true],
            QualificationType::PATROL_DRIVER => [ServiceType::MOBILE_PATROL, false],
            QualificationType::CONTROL_ROOM_OPERATOR => [ServiceType::CONTROL_ROOM_WATCH, false],
            QualificationType::UNARMED_SECURITY => [ServiceType::UNARMED_CONCIERGE, false],
        };
    }
}
