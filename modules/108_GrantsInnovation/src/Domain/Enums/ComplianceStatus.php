<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Result of the CUP / statutory clause check of a supplier invoice.
 */
enum ComplianceStatus: string
{
    case Compliant = 'compliant';
    case MissingCup = 'missing_cup';
    case MissingClause = 'missing_clause';
    case MissingBoth = 'missing_both';
    case Regularized = 'regularized';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /** An anomaly that blocks the closure of the dossier. */
    public function isOpen(): bool
    {
        return in_array($this, [self::MissingCup, self::MissingClause, self::MissingBoth], true);
    }

    public static function fromFindings(bool $cupFound, bool $clauseFound): self
    {
        if ($cupFound) {
            return $clauseFound ? self::Compliant : self::MissingClause;
        }

        return $clauseFound ? self::MissingCup : self::MissingBoth;
    }
}
