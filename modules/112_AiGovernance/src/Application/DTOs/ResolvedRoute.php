<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\DTOs;

use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\RegionCode;

/**
 * The route the sovereign router chose: provider, model, endpoint, region and the guarantees that make it compliant.
 */
final readonly class ResolvedRoute
{
    public function __construct(
        public string $routingPolicyId,
        public LlmProvider $provider,
        public string $model,
        public ?string $endpoint,
        public RegionCode $region,
        public bool $sovereignLocal,
        public bool $zeroDataRetention,
        public int $maxTokens,
        public float $temperatureCap,
        public bool $isFallback = false,
        public ?string $apiKey = null,
    ) {}

    /**
     * A route is sovereign when it runs on infrastructure of the company, or in a Swiss / EU region with zero data retention.
     */
    public function isSovereign(): bool
    {
        return $this->sovereignLocal || ($this->zeroDataRetention && in_array($this->region, [RegionCode::CH, RegionCode::EU], true));
    }

    /**
     * Public description of the route (never the key).
     *
     * @return array<string, mixed>
     */
    public function describe(): array
    {
        return [
            'routing_policy_id' => $this->routingPolicyId,
            'provider' => $this->provider->value,
            'model' => $this->model,
            'region_code' => $this->region->value,
            'is_sovereign_local' => $this->sovereignLocal,
            'zero_data_retention' => $this->zeroDataRetention,
            'is_sovereign' => $this->isSovereign(),
            'is_fallback' => $this->isFallback,
        ];
    }
}
