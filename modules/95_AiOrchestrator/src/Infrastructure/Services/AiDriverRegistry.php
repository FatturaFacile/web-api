<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Modules\AiOrchestrator\Domain\Contracts\IAiProviderDriver;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;

/**
 * The driver of every provider (Strategy pattern): the service provider tags the drivers, the registry indexes them.
 */
final class AiDriverRegistry
{
    /** @var array<string, IAiProviderDriver> */
    private array $drivers = [];

    /**
     * @param  iterable<IAiProviderDriver>  $drivers
     */
    public function __construct(iterable $drivers)
    {
        foreach ($drivers as $driver) {
            $this->drivers[$driver->provider()->value] = $driver;
        }
    }

    public function driver(AiProvider $provider): IAiProviderDriver
    {
        return $this->drivers[$provider->value] ?? throw AiOrchestratorException::because('provider_not_supported', ['provider' => $provider->value]);
    }
}
