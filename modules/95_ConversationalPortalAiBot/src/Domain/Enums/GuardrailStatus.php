<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Verdict of the output guardrail on an assistant message.
 */
enum GuardrailStatus: string
{
    case Verified = 'verified';
    case Corrected = 'corrected';
    case Blocked = 'blocked';
}
