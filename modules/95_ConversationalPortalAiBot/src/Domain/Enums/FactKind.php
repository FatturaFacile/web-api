<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Kind of transactional figure the fact guardrail verifies.
 */
enum FactKind: string
{
    case Money = 'money';
    case Percent = 'percent';
    case Quantity = 'quantity';
    case Status = 'status';
    case Reference = 'reference';
}
