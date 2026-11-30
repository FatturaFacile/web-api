<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Nlp;

use Modules\CertifiedMailNlpGateway\Domain\Contracts\NlpEnhancer;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\NlpAnalysis;

/**
 * Default enhancer: keeps the deterministic reading. Bind another {@see NlpEnhancer} in the container to refine it with a local model or an LLM gateway.
 */
final class NullNlpEnhancer implements NlpEnhancer
{
    public function enhance(NlpAnalysis $analysis, string $text): NlpAnalysis
    {
        return $analysis;
    }
}
