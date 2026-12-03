<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * How far the pseudonymisation goes. Audit only detects and records but sends the text as it is: confidential data is always redacted strictly.
 */
enum RedactionMode: string
{
    use HasValues;

    case STRICT = 'strict';
    case BALANCED = 'balanced';
    case AUDIT_ONLY = 'audit_only';
}
