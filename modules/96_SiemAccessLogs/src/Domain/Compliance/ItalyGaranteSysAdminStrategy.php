<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Compliance;

/**
 * Italy: Garante Privacy provvedimento 27 November 2008 (system administrators) and GDPR art. 32. The accesses of system and tenant administrators are
 * logged completely, unalterably and kept for at least six months, with a check of their integrity.
 */
final class ItalyGaranteSysAdminStrategy implements ComplianceAuditStrategyInterface
{
    public function jurisdiction(): string
    {
        return 'IT';
    }

    public function regulation(): string
    {
        return 'Garante Privacy - Provvedimento 27/11/2008; GDPR Art. 32';
    }

    public function minimumRetentionMonths(): int
    {
        return 6;
    }

    public function coversAdministratorAccess(): bool
    {
        return true;
    }

    public function coversPersonalDataJournal(): bool
    {
        return false;
    }

    public function packageSections(): array
    {
        return ['administrator_access_log', 'chain_verification', 'retention_statement'];
    }

    public function isRetentionSatisfied(int $monthsCovered): bool
    {
        return $monthsCovered >= $this->minimumRetentionMonths();
    }
}
