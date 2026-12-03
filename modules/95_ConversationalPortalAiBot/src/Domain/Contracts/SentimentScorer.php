<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Contracts;

/**
 * Sentiment of a customer message from -1 (very negative) to +1 (very positive). The default implementation delegates to the Mod 301 analyzer.
 */
interface SentimentScorer
{
    public function score(string $text, string $locale): float;
}
