<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Infrastructure;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\RateLimiter;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaApiGroup;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Enforces the limits of Aruba before a call leaves the server (chapters 3, 4 and 7.3):
 *  - per IP and per minute for each group of endpoints (the key is shared by every tenant, the IP is the one of this server);
 *  - hourly quota (leaky bucket) of the tier assigned to the tenant account;
 *  - a cool-down after an HTTP 429 of Aruba, because rejected calls still reset the TTL.
 * Nothing is sent when a limit is reached: the caller gets a retryable exception that tells how long to wait.
 */
final class ArubaRateLimiter
{
    private const int HourSeconds = 3600;

    private const int MinuteSeconds = 60;

    private const int DefaultCooldownSeconds = 60;

    /**
     * @throws ArubaApiException when a limit is reached (retryable)
     */
    public function hit(ArubaConfiguration $configuration, ArubaApiGroup $group): void
    {
        $cooldown = $this->cooldownKey($configuration, $group);

        if (Cache::has($cooldown)) {
            throw ArubaApiException::rateLimited($this->remainingCooldown($cooldown));
        }

        if ($this->appliesPerIp($configuration, $group)) {
            $key = $this->ipKey($group);
            $limit = (int) config("aruba_einvoicing.rate_limits.{$group->value}", 60);

            if (RateLimiter::tooManyAttempts($key, $limit)) {
                throw ArubaApiException::rateLimited(max(1, RateLimiter::availableIn($key)));
            }

            RateLimiter::hit($key, self::MinuteSeconds);
        }

        // The authentication calls do not count on the quota of the account.
        if ($group !== ArubaApiGroup::Auth) {
            $this->consumeQuota($configuration);
        }
    }

    /**
     * Aruba answered 429: stop calling the same group until the time it asked for has passed.
     */
    public function cooldown(ArubaConfiguration $configuration, ArubaApiGroup $group, ?int $seconds): void
    {
        $seconds = max(1, $seconds ?? self::DefaultCooldownSeconds);

        Cache::put($this->cooldownKey($configuration, $group), now()->addSeconds($seconds)->getTimestamp(), $seconds);
    }

    /**
     * @return array{used: int, limit: int, remaining: int, resets_in_seconds: int}
     */
    public function usage(ArubaConfiguration $configuration): array
    {
        $key = $this->quotaKey($configuration);
        $limit = $this->hourlyLimit($configuration);
        $used = RateLimiter::attempts($key);

        return [
            'used' => $used,
            'limit' => $limit,
            'remaining' => RateLimiter::remaining($key, $limit),
            'resets_in_seconds' => $used > 0 ? max(0, RateLimiter::availableIn($key)) : 0,
        ];
    }

    public function hourlyLimit(ArubaConfiguration $configuration): int
    {
        $tier = (array) config("aruba_einvoicing.tiers.{$configuration->tier}", config('aruba_einvoicing.tiers.0'));

        return max(1, $configuration->hourly_limit > 0 ? $configuration->hourly_limit : (int) ($tier['hourly'] ?? 60));
    }

    private function consumeQuota(ArubaConfiguration $configuration): void
    {
        $key = $this->quotaKey($configuration);
        $limit = $this->hourlyLimit($configuration);

        if (RateLimiter::tooManyAttempts($key, $limit)) {
            throw ArubaApiException::rateLimited(max(1, RateLimiter::availableIn($key)));
        }

        RateLimiter::hit($key, self::HourSeconds);
    }

    /**
     * The per-IP limit of the uploads does not apply to the accounts that have a tier above 0.
     */
    private function appliesPerIp(ArubaConfiguration $configuration, ArubaApiGroup $group): bool
    {
        return ! ($group === ArubaApiGroup::Upload && $configuration->tier > 0);
    }

    private function ipKey(ArubaApiGroup $group): string
    {
        return 'aruba:ip:'.$group->value;
    }

    private function quotaKey(ArubaConfiguration $configuration): string
    {
        return 'aruba:quota:'.$configuration->getKey();
    }

    private function cooldownKey(ArubaConfiguration $configuration, ArubaApiGroup $group): string
    {
        return 'aruba:cooldown:'.$configuration->getKey().':'.$group->value;
    }

    private function remainingCooldown(string $key): int
    {
        return max(1, (int) Cache::get($key, 0) - now()->getTimestamp());
    }
}
