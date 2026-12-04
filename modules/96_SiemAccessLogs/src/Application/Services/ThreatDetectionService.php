<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use Illuminate\Support\Facades\Cache;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Services\ImpossibleTravelDetector;
use Modules\SiemAccessLogs\Domain\ValueObjects\GeoLocation;
use Modules\SiemAccessLogs\Models\UserAccessLog;

/**
 * Threat detection on the access log: brute force (bursts of failed sign-ins per address and per account) and impossible travel (two successful
 * sign-ins of one user too far apart for the elapsed time). A suspicious address is blocked for the user for a while: the session registry refuses
 * to open a session for it.
 */
final class ThreatDetectionService
{
    /**
     * Whether the failure that is being recorded makes a burst; true exactly when the threshold is reached or exceeded.
     *
     * @return array{burst: bool, first: bool, by: string|null, count: int}
     */
    public function bruteForce(?string $ipAddress, ?string $userId, ?string $maskedEmail): array
    {
        $since = now()->subMinutes((int) config('siem.brute_force.window_minutes', 15));
        $failures = [AccessEventType::LoginFailed->value, AccessEventType::MfaChallengeFailed->value];

        $byIp = $ipAddress === null ? 0 : UserAccessLog::query()->whereIn('event_type', $failures)->where('ip_address', $ipAddress)->where('occurred_at', '>=', $since)->count() + 1;
        $byAccount = 0;

        if ($userId !== null || $maskedEmail !== null) {
            $byAccount = UserAccessLog::query()->whereIn('event_type', $failures)->where('occurred_at', '>=', $since)
                ->where(fn ($query) => $userId !== null ? $query->where('user_id', $userId) : $query->where('email_attempted', $maskedEmail))
                ->count() + 1;
        }

        $ipThreshold = (int) config('siem.brute_force.ip_threshold', 10);
        $accountThreshold = (int) config('siem.brute_force.account_threshold', 5);

        if ($byAccount >= $accountThreshold) {
            return ['burst' => true, 'first' => $byAccount === $accountThreshold, 'by' => 'account', 'count' => $byAccount];
        }

        if ($byIp >= $ipThreshold) {
            return ['burst' => true, 'first' => $byIp === $ipThreshold, 'by' => 'ip', 'count' => $byIp];
        }

        return ['burst' => false, 'first' => false, 'by' => null, 'count' => max($byIp, $byAccount)];
    }

    /**
     * Compares the sign-in that is being recorded with the previous successful sign-in of the user.
     *
     * @return array{distance_km: float, elapsed_seconds: int, speed_kmh: float, from_country: string|null, from_city: string|null}|null
     */
    public function impossibleTravel(?string $tenantId, ?string $userId, GeoLocation $current, ?int $atTimestamp = null, ?string $exceptLogId = null): ?array
    {
        if (! (bool) config('siem.impossible_travel.enabled', true) || $userId === null || ! $current->hasCoordinates()) {
            return null;
        }

        $now = $atTimestamp ?? now()->getTimestamp();

        $previous = UserAccessLog::query()
            ->forTenant($tenantId)
            ->where('user_id', $userId)
            ->where('event_type', AccessEventType::LoginSuccess->value)
            ->whereNotNull('geo_latitude')
            ->when($exceptLogId !== null, fn ($query) => $query->where('id', '!=', $exceptLogId))
            ->where('occurred_at', '>=', now()->subHours((int) config('siem.impossible_travel.lookback_hours', 24)))
            ->orderByDesc('occurred_at')
            ->first();

        if ($previous === null) {
            return null;
        }

        $detector = new ImpossibleTravelDetector((float) config('siem.impossible_travel.max_speed_kmh', 900), (float) config('siem.impossible_travel.min_distance_km', 50));
        $assessment = $detector->assess(
            (float) $previous->geo_latitude, (float) $previous->geo_longitude, $previous->occurred_at->getTimestamp(),
            (float) $current->latitude, (float) $current->longitude, $now,
        );

        return $assessment === null ? null : $assessment + ['from_country' => $previous->geo_country_code, 'from_city' => $previous->geo_city];
    }

    public function block(string $userId, ?string $ipAddress): void
    {
        Cache::put($this->blockKey($userId, $ipAddress), true, now()->addMinutes((int) config('siem.impossible_travel.block_minutes', 60)));
    }

    public function isBlocked(string $userId, ?string $ipAddress): bool
    {
        return Cache::has($this->blockKey($userId, $ipAddress));
    }

    public function unblock(string $userId, ?string $ipAddress): void
    {
        Cache::forget($this->blockKey($userId, $ipAddress));
    }

    private function blockKey(string $userId, ?string $ipAddress): string
    {
        return 'siem:blocked:'.$userId.':'.hash('sha256', (string) $ipAddress);
    }
}
