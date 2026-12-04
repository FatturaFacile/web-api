<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Enums;

use Modules\UniversalBankStatementImporter\Domain\Enums\Concerns\HasValues;

/**
 * What a matching regex rule does to the line.
 */
enum RuleActionType: string
{
    use HasValues;

    case EXTRACT_INVOICE_REF = 'extract_invoice_ref';
    case EXTRACT_QR_SCOR_REF = 'extract_qr_scor_ref';
    case EXTRACT_CUSTOMER_CODE = 'extract_customer_code';
    case DIRECT_GL_POSTING = 'direct_gl_posting';
    case EXTRACT_BANK_FEE = 'extract_bank_fee';
    case FX_DIFFERENCE = 'fx_difference';
    case IGNORE_LINE = 'ignore_line';

    /** Rules that book the line straight to a ledger account, without the open items. */
    public function postsDirectly(): bool
    {
        return $this === self::DIRECT_GL_POSTING || $this === self::FX_DIFFERENCE;
    }
}
