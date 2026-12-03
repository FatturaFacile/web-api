<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Domain\Enums;

/**
 * Sections of the portal an access grant can be scoped to.
 */
enum FiduciarySection: string
{
    case Overview = 'overview';
    case Audit = 'audit';
    case Journals = 'journals';
    case Ledger = 'ledger';
    case Transcodings = 'transcodings';
    case Periods = 'periods';
    case Notes = 'notes';
    case Exports = 'exports';
    case Dossier = 'dossier';

    /**
     * Section of a portal route name (`fiduciary-portal.journals.index`), or null for routes that are not data sections.
     */
    public static function fromRouteName(?string $name): ?self
    {
        $segment = explode('.', (string) preg_replace('/^fiduciary-portal\./', '', (string) $name))[0];

        return match ($segment) {
            'overview' => self::Overview,
            'audit-logs', 'audit-chain' => self::Audit,
            'journals' => self::Journals,
            'account-ledger' => self::Ledger,
            'transcodings' => self::Transcodings,
            'periods' => self::Periods,
            'notes' => self::Notes,
            'exports' => self::Exports,
            'dossier' => self::Dossier,
            default => null,
        };
    }

    /**
     * Whether the data of the section depends on a date range, so that a period-scoped grant must bound it.
     */
    public function isPeriodBound(): bool
    {
        return in_array($this, [self::Journals, self::Ledger, self::Exports, self::Dossier], true);
    }
}
