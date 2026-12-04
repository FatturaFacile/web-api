<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Provider adapters behind the sovereign router.
 */
enum LlmProvider: string
{
    use HasValues;

    case OLLAMA = 'ollama';
    case VLLM = 'vllm';
    case AZURE_OPENAI_CH_NORTH = 'azure_openai_ch_north';
    case VERTEX_AI_EU = 'vertex_ai_eu';
    case ANTHROPIC_EU = 'anthropic_eu';
    case OPENAI_ZDR = 'openai_zdr';

    /** Models run on infrastructure of the company (on premise). */
    public function isLocal(): bool
    {
        return $this === self::OLLAMA || $this === self::VLLM;
    }

    public function defaultRegion(): RegionCode
    {
        return match ($this) {
            self::OLLAMA, self::VLLM, self::AZURE_OPENAI_CH_NORTH => RegionCode::CH,
            self::VERTEX_AI_EU, self::ANTHROPIC_EU => RegionCode::EU,
            self::OPENAI_ZDR => RegionCode::US,
        };
    }
}
