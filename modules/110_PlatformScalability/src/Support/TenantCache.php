<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

use Closure;
use Illuminate\Contracts\Cache\LockProvider;
use Illuminate\Contracts\Cache\LockTimeoutException;
use Illuminate\Contracts\Cache\Repository;
use Illuminate\Support\Facades\Cache;

/**
 * Distributed cache scoped by tenant. Every key carries the tenant id, the cache group and a version token, so a tenant can never read the entry of
 * another one and a group is invalidated in one write (a new version token; the old entries expire by themselves). Group versions exist per tenant and
 * globally (rows without tenant: lookups, translations), and both are part of every key. No cache tags are needed, so every store works (Redis in
 * production, the database or array store locally).
 *
 * Expensive rebuilds are guarded by an atomic lock: when many requests miss at once only one runs the resolver and the others wait for its result
 * (stampede protection); when the lock cannot be had in time the caller computes the value itself, so a stuck lock never fails a request.
 */
final class TenantCache
{
    public const GLOBAL = 'global';

    private ?Repository $store = null;

    /**
     * @template T
     *
     * @param  Closure(): T  $resolver
     * @return T
     */
    public function remember(?string $tenantId, string $group, string $key, Closure $resolver, ?int $ttl = null): mixed
    {
        $cacheKey = $this->key($tenantId, $group, $key);
        $hit = $this->store()->get($cacheKey);

        if (is_array($hit) && array_key_exists('v', $hit)) {
            return $hit['v'];
        }

        $seconds = $ttl ?? $this->ttl($group);
        $lock = $this->store()->getStore() instanceof LockProvider
            ? $this->store()->getStore()->lock($cacheKey.':lock', (int) config('scalability.cache.lock_seconds', 15))
            : null;

        if ($lock === null) {
            return $this->fill($cacheKey, $resolver, $seconds);
        }

        try {
            return $lock->block((int) config('scalability.cache.lock_wait_seconds', 5), function () use ($cacheKey, $resolver, $seconds): mixed {
                $again = $this->store()->get($cacheKey);

                if (is_array($again) && array_key_exists('v', $again)) {
                    return $again['v'];
                }

                return $this->fill($cacheKey, $resolver, $seconds);
            });
        } catch (LockTimeoutException) {
            return $this->fill($cacheKey, $resolver, $seconds);
        }
    }

    /**
     * Makes every entry of the group of the tenant stale.
     */
    public function invalidate(?string $tenantId, string $group): void
    {
        $this->store()->forever($this->versionKey($tenantId ?? self::GLOBAL, $group), bin2hex(random_bytes(6)));
    }

    /**
     * @param  list<string>  $groups
     */
    public function invalidateGroups(?string $tenantId, array $groups): void
    {
        foreach ($groups as $group) {
            $this->invalidate($tenantId, $group);
        }
    }

    public function key(?string $tenantId, string $group, string $key): string
    {
        $tenant = $tenantId ?? self::GLOBAL;

        return implode(':', [
            (string) config('scalability.cache.prefix', 'tc'),
            $tenant,
            $group,
            $this->version($tenant, $group).'.'.$this->version(self::GLOBAL, $group),
            md5($key),
        ]);
    }

    private function version(string $tenant, string $group): string
    {
        $key = $this->versionKey($tenant, $group);
        $version = $this->store()->get($key);

        if (is_string($version) && $version !== '') {
            return $version;
        }

        $this->store()->add($key, '0', null);

        $current = $this->store()->get($key);

        return is_string($current) ? $current : '0';
    }

    private function versionKey(string $tenant, string $group): string
    {
        return (string) config('scalability.cache.prefix', 'tc').':ver:'.$tenant.':'.$group;
    }

    private function ttl(string $group): int
    {
        return (int) config('scalability.cache.groups.'.$group, config('scalability.cache.default_ttl', 600));
    }

    /**
     * @template T
     *
     * @param  Closure(): T  $resolver
     * @return T
     */
    private function fill(string $cacheKey, Closure $resolver, int $seconds): mixed
    {
        $value = $resolver();
        $this->store()->put($cacheKey, ['v' => $value], $seconds);

        return $value;
    }

    private function store(): Repository
    {
        return $this->store ??= Cache::store();
    }
}
