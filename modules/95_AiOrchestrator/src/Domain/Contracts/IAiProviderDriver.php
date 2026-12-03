<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Contracts;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderHealth;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderResponse;

/**
 * Strategy of one vendor. A driver translates the neutral prompt into the wire format of its API and the answer back; it throws
 * ProviderTransientException for a failure worth a retry on another provider and ProviderFailedException for a final one.
 */
interface IAiProviderDriver
{
    public function provider(): AiProvider;

    /**
     * Chat completion; when the prompt carries images the model reads them (vision).
     */
    public function chat(ProviderEndpoint $endpoint, AiPrompt $prompt): ProviderResponse;

    /**
     * @param  list<string>  $texts
     */
    public function embed(ProviderEndpoint $endpoint, array $texts): ProviderResponse;

    /**
     * Handshake: the server answers and the model of the endpoint exists. Never throws on a provider failure.
     */
    public function health(ProviderEndpoint $endpoint): ProviderHealth;
}
