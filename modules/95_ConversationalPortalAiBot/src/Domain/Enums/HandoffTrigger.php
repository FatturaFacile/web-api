<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Why a conversation was escalated to a human operator.
 */
enum HandoffTrigger: string
{
    case NegativeSentiment = 'negative_sentiment';
    case ExplicitRequest = 'explicit_request';
    case ComplexQuery = 'complex_query';
    case GuardrailEscalation = 'guardrail_escalation';
    case ToolFailure = 'tool_failure';
}
