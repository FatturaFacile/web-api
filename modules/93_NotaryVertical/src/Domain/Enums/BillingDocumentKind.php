<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Notarial billing document: quote (preventivo) or invoice (parcella).
 */
enum BillingDocumentKind: string
{
    use HasValues;

    case QUOTE = 'quote';
    case INVOICE = 'invoice';
}
