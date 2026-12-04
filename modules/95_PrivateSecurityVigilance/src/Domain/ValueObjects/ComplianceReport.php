<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\ValueObjects;

/**
 * Result of the guard compliance policy: eligible, or the list of every missing, expired, suspended or revoked requirement.
 */
final readonly class ComplianceReport
{
    /**
     * @param  list<array{code: string, document_type: string|null, expiry_date: string|null, days_overdue: int}>  $violations
     */
    public function __construct(public bool $eligible, public array $violations) {}

    /**
     * @return array{eligible: bool, violations: list<array{code: string, document_type: string|null, expiry_date: string|null, days_overdue: int}>}
     */
    public function toArray(): array
    {
        return ['eligible' => $this->eligible, 'violations' => $this->violations];
    }
}
