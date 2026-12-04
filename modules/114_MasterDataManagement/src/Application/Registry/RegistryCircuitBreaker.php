<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Support\Facades\Cache;

/**
 * Stops hammering a registry that is down: after `threshold` consecutive failures the registry is skipped for `cooldown` seconds, then one
 * lookup is allowed through again (half open). A success closes the circuit. The state lives in the cache, so every worker shares it.
 */
final class RegistryCircuitBreaker
{
    public function __construct(
        private readonly int $threshold = 3,
        private readonly int $cooldown = 300,
    ) {}

    public static function fromConfig(): self
    {
        return new self((int) config('mdm.registry.circuit_breaker.threshold', 3), (int) config('mdm.registry.circuit_breaker.cooldown', 300));
    }

    public function isOpen(string $registryKey): bool
    {
        $openUntil = Cache::get($this->openKey($registryKey));

        return is_int($openUntil) && $openUntil > time();
    }

    public function recordFailure(string $registryKey): void
    {
        $failures = (int) Cache::get($this->failuresKey($registryKey), 0) + 1;
        Cache::put($this->failuresKey($registryKey), $failures, $this->cooldown * 4);

        if ($failures >= $this->threshold) {
            Cache::put($this->openKey($registryKey), time() + $this->cooldown, $this->cooldown);
            // Half open after the cooldown: a single new failure reopens the circuit.
            Cache::put($this->failuresKey($registryKey), $this->threshold - 1, $this->cooldown * 4);
        }
    }

    public function recordSuccess(string $registryKey): void
    {
        Cache::forget($this->failuresKey($registryKey));
        Cache::forget($this->openKey($registryKey));
    }

    private function openKey(string $registryKey): string
    {
        return 'mdm:breaker:open:'.$registryKey;
    }

    private function failuresKey(string $registryKey): string
    {
        return 'mdm:breaker:failures:'.$registryKey;
    }
}
