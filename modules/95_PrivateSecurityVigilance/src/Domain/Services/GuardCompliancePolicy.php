<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Services;

use DateTimeImmutable;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\JurisdictionProfile;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\ComplianceReport;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\LicenseSnapshot;

/**
 * The hard blocking guardrail of the vertical: may this guard stand a shift of this service type on this day?
 *
 * Every service needs the medical fitness certificate; guarding, patrol and alarm response services (and every armed shift) need the prefectural decree
 * (cantonal authorisation in Switzerland); an armed shift needs the firearm carry licence, the shooting range qualification and an armed GPG
 * qualification; the Swiss profile needs the VSSU training certificate. A document that is missing, expired on the last day of the shift, suspended or
 * revoked blocks the assignment and is reported in the violation list, one entry per document.
 */
final class GuardCompliancePolicy
{
    public function __construct(private readonly LicenseStatusCalculator $statuses = new LicenseStatusCalculator) {}

    /**
     * @return list<DocumentType>
     */
    public function requiredDocuments(JurisdictionProfile $profile, ServiceType $service, bool $armed): array
    {
        $required = [DocumentType::MEDICAL_FITNESS_CERTIFICATE];

        if ($armed || in_array($service, [ServiceType::FIXED_GUARDING, ServiceType::MOBILE_PATROL, ServiceType::ALARM_STANDBY], true)) {
            $required[] = DocumentType::PREFECTURAL_DECREE;
        }

        if ($armed) {
            $required[] = DocumentType::FIREARM_CARRY_LICENSE;
            $required[] = DocumentType::SHOOTING_RANGE_QUALIFICATION;
        }

        if ($profile === JurisdictionProfile::CH_VSSU_CCL) {
            $required[] = DocumentType::VSSU_TRAINING_CERTIFICATE;
        }

        return $required;
    }

    /**
     * @param  list<LicenseSnapshot>  $licenses  every document of the guard
     * @param  DateTimeImmutable  $until  the end of the shift: the documents must still be valid on that day
     */
    public function evaluate(
        QualificationType $qualification,
        JurisdictionProfile $profile,
        bool $guardActive,
        array $licenses,
        ServiceType $service,
        bool $armed,
        DateTimeImmutable $until,
    ): ComplianceReport {
        $violations = [];

        if (! $guardActive) {
            $violations[] = $this->violation('guard_inactive');
        }

        if ($armed && $qualification !== QualificationType::ARMED_GPG) {
            $violations[] = $this->violation('not_armed_qualified');
        }

        foreach ($this->requiredDocuments($profile, $service, $armed) as $type) {
            $violation = $this->documentViolation($type, $licenses, $until);

            if ($violation !== null) {
                $violations[] = $violation;
            }
        }

        return new ComplianceReport($violations === [], $violations);
    }

    /**
     * @param  list<LicenseSnapshot>  $licenses
     * @return array{code: string, document_type: string|null, expiry_date: string|null, days_overdue: int}|null
     */
    private function documentViolation(DocumentType $type, array $licenses, DateTimeImmutable $until): ?array
    {
        $own = array_values(array_filter($licenses, static fn (LicenseSnapshot $license): bool => $license->documentType === $type));

        if ($own === []) {
            return $this->violation('document_missing', $type);
        }

        // The document with the latest expiry is the one that matters; a still valid one anywhere in the list clears the requirement.
        usort($own, static fn (LicenseSnapshot $a, LicenseSnapshot $b): int => $b->expiryDate <=> $a->expiryDate);
        $best = null;

        foreach ($own as $license) {
            $status = $this->statuses->status($license, $until);

            if (in_array($status, [VerificationStatus::VALID, VerificationStatus::EXPIRING_SOON], true)) {
                return null;
            }

            $best ??= [$license, $status];
        }

        [$license, $status] = $best;

        return $this->violation(match ($status) {
            VerificationStatus::SUSPENDED => 'document_suspended',
            VerificationStatus::REVOKED => 'document_revoked',
            default => 'document_expired',
        }, $type, $license->expiryDate->format('Y-m-d'), $this->statuses->daysOverdue($license, $until));
    }

    /**
     * @return array{code: string, document_type: string|null, expiry_date: string|null, days_overdue: int}
     */
    private function violation(string $code, ?DocumentType $type = null, ?string $expiry = null, int $overdue = 0): array
    {
        return ['code' => $code, 'document_type' => $type?->value, 'expiry_date' => $expiry, 'days_overdue' => $overdue];
    }
}
