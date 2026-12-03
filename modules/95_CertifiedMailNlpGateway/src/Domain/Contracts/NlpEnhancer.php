<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Contracts;

use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\NlpAnalysis;

/**
 * Extension point of the rule-based analyzer: an adapter (a local model, an LLM gateway) may refine the deterministic reading. The default adapter
 * returns the analysis unchanged, so the gateway works offline and without any paid service.
 */
interface NlpEnhancer
{
    public function enhance(NlpAnalysis $analysis, string $text): NlpAnalysis;
}
