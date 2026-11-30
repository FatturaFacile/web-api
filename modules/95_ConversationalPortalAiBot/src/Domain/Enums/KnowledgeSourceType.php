<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Origin of a knowledge base chunk.
 */
enum KnowledgeSourceType: string
{
    case Manual = 'manual';
    case Warranty = 'warranty';
    case Faq = 'faq';
    case Document = 'document';
}
