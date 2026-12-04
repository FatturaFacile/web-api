<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Contracts\Cache\Repository;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Crypt;
use Throwable;

/**
 * Ephemeral encrypted vault of the pseudonymisation mapping ([IBAN_1] => the real IBAN). The mapping lives only in the cache (Redis in production)
 * for a few minutes, encrypted with the application key, under a key made of the tenant and the correlation id of the request. It is never written
 * to a database, and it is destroyed as soon as the answer is re-hydrated, on a failure, or when the TTL expires.
 */
final class ReversiblePiiVault
{
    /**
     * @param  array<string, string>  $mapping  placeholder => original value
     */
    public function put(string $tenantId, string $correlationId, array $mapping, ?int $ttlSeconds = null): void
    {
        $ttl = max(
            (int) config('ai_governance.vault.min_ttl_seconds', 30),
            min((int) config('ai_governance.vault.max_ttl_seconds', 3600), $ttlSeconds ?? (int) config('ai_governance.vault.default_ttl_seconds', 300)),
        );

        $this->store()->put($this->key($tenantId, $correlationId), Crypt::encryptString(json_encode($mapping, JSON_THROW_ON_ERROR | JSON_UNESCAPED_UNICODE)), $ttl);
    }

    /**
     * Reads the mapping and destroys the entry: a mapping is used once.
     *
     * @return array<string, string>|null null when there is none (expired, already used, never stored)
     */
    public function pull(string $tenantId, string $correlationId): ?array
    {
        $key = $this->key($tenantId, $correlationId);
        $payload = $this->store()->get($key);
        $this->store()->forget($key);

        return is_string($payload) ? $this->decode($payload) : null;
    }

    /**
     * Reads the mapping and keeps it.
     *
     * @return array<string, string>|null
     */
    public function peek(string $tenantId, string $correlationId): ?array
    {
        $payload = $this->store()->get($this->key($tenantId, $correlationId));

        return is_string($payload) ? $this->decode($payload) : null;
    }

    public function has(string $tenantId, string $correlationId): bool
    {
        return $this->store()->has($this->key($tenantId, $correlationId));
    }

    public function purge(string $tenantId, string $correlationId): void
    {
        $this->store()->forget($this->key($tenantId, $correlationId));
    }

    /**
     * @return array<string, string>|null
     */
    private function decode(string $payload): ?array
    {
        try {
            $mapping = json_decode(Crypt::decryptString($payload), true, 512, JSON_THROW_ON_ERROR);
        } catch (Throwable) {
            return null;
        }

        return is_array($mapping) ? array_map('strval', $mapping) : null;
    }

    private function key(string $tenantId, string $correlationId): string
    {
        return config('ai_governance.vault.prefix', 'ai-pii-vault').':'.$tenantId.':'.$correlationId;
    }

    private function store(): Repository
    {
        return Cache::store(config('ai_governance.vault.store'));
    }
}
