<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Kind of collection remittance.
 */
enum BatchType: string
{
    use HasValues;

    case CBI_RIBA = 'CBI_RIBA';
    case SEPA_SDD_PAIN_008 = 'SEPA_SDD_PAIN_008';
    case CH_LSV_PLUS = 'CH_LSV_PLUS';
    case CH_POSTFINANCE_BDD = 'CH_POSTFINANCE_BDD';
    case INVOICE_ADVANCE_SBF = 'INVOICE_ADVANCE_SBF';
    case FACTORING_PRO_SOLUTO = 'FACTORING_PRO_SOLUTO';
    case FACTORING_PRO_SOLVENDO = 'FACTORING_PRO_SOLVENDO';

    public function isDirectDebit(): bool
    {
        return $this === self::SEPA_SDD_PAIN_008 || $this === self::CH_LSV_PLUS || $this === self::CH_POSTFINANCE_BDD;
    }

    public function isFinancing(): bool
    {
        return $this === self::INVOICE_ADVANCE_SBF || $this === self::FACTORING_PRO_SOLUTO || $this === self::FACTORING_PRO_SOLVENDO;
    }

    public function isFactoring(): bool
    {
        return $this === self::FACTORING_PRO_SOLUTO || $this === self::FACTORING_PRO_SOLVENDO;
    }

    /** The credit facility the batch draws on, when it draws on one (SBF mode is decided by the accounting mode for Ri.Ba. and direct debits). */
    public function facility(): ?CreditFacilityType
    {
        return match ($this) {
            self::INVOICE_ADVANCE_SBF => CreditFacilityType::INVOICE_ADVANCE,
            self::FACTORING_PRO_SOLUTO => CreditFacilityType::FACTORING_PRO_SOLUTO,
            self::FACTORING_PRO_SOLVENDO => CreditFacilityType::FACTORING_PRO_SOLVENDO,
            default => null,
        };
    }

    /** The accounting mode a batch of this type is posted with when the caller states none. */
    public function defaultAccountingMode(): AccountingMode
    {
        return match ($this) {
            self::INVOICE_ADVANCE_SBF => AccountingMode::SUBJECT_TO_COLLECTION,
            self::FACTORING_PRO_SOLUTO => AccountingMode::PRO_SOLUTO,
            self::FACTORING_PRO_SOLVENDO => AccountingMode::PRO_SOLVENDO,
            default => AccountingMode::AFTER_COLLECTION,
        };
    }
}
