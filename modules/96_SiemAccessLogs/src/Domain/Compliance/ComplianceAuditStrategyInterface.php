<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Compliance;

/**
 * A jurisdiction specific audit regime: what must be logged, for how long, which regulation the inspection package cites and which sections it holds.
 */
interface ComplianceAuditStrategyInterface
{
    /** Registry key: `IT` or `CH`. */
    public function jurisdiction(): string;

    /** Short name of the regulatory basis, printed in the inspection package. */
    public function regulation(): string;

    /** Minimum retention of the log, in months. */
    public function minimumRetentionMonths(): int;

    /** Whether a record of this kind falls under the regime (administrator access for IT, personal data operations for CH). */
    public function coversAdministratorAccess(): bool;

    public function coversPersonalDataJournal(): bool;

    /**
     * Sections of the inspection package.
     *
     * @return list<string>
     */
    public function packageSections(): array;

    /**
     * Whether the log held for the given number of months satisfies the minimum retention.
     */
    public function isRetentionSatisfied(int $monthsCovered): bool;
}
