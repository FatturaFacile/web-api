<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Compliance;

/**
 * Switzerland: nLPD and OFDo art. 4 (Protokollierung / journalisation). Reads, changes, deletions and exports of sensitive personal data are logged
 * automatically; the journal is kept for at least one year (OFDo art. 4 para. 2) and is only accessible to the persons in charge of data protection.
 */
final class SwitzerlandNlpdJournalisationStrategy implements ComplianceAuditStrategyInterface
{
    public function jurisdiction(): string
    {
        return 'CH';
    }

    public function regulation(): string
    {
        return 'nLPD (RS 235.1) - OFDo Art. 4 (RS 235.11); IFPDT';
    }

    public function minimumRetentionMonths(): int
    {
        return 12;
    }

    public function coversAdministratorAccess(): bool
    {
        return true;
    }

    public function coversPersonalDataJournal(): bool
    {
        return true;
    }

    public function packageSections(): array
    {
        return ['administrator_access_log', 'personal_data_journal', 'chain_verification', 'retention_statement'];
    }

    public function isRetentionSatisfied(int $monthsCovered): bool
    {
        return $monthsCovered >= $this->minimumRetentionMonths();
    }
}
