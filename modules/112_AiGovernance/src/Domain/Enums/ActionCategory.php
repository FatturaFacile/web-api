<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * What an AI result is about to change: the human in the loop rules (EU AI Act art. 14, nLPD art. 21) are decided per category.
 */
enum ActionCategory: string
{
    use HasValues;

    case NONE = 'none';
    case ACCOUNTING = 'accounting';
    case TAX = 'tax';
    case HR = 'hr';
}
