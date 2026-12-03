<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Infrastructure\Sentiment;

use Modules\ConversationalPortalAiBot\Domain\Contracts\SentimentScorer;
use Modules\CustomerSatisfaction\Contracts\SentimentAnalyzerInterface;

/**
 * Adapter of the Mod 301 sentiment hook: the score of the customer satisfaction analyzer, clamped to the range the handoff rules use.
 */
final readonly class CustomerSatisfactionSentimentScorer implements SentimentScorer
{
    public function __construct(private SentimentAnalyzerInterface $analyzer) {}

    public function score(string $text, string $locale): float
    {
        $result = $this->analyzer->analyze($text, strtolower(substr($locale, 0, 2)));

        return max(-1.0, min(1.0, $result['score']));
    }
}
