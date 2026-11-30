<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Queries;

use Illuminate\Support\Facades\DB;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Modules\SiemAccessLogs\Models\SystemTechnicalErrorLog;
use Modules\SiemAccessLogs\Models\UserAccessLog;

/**
 * KPIs of the last 24 hours of a tenant and the origins of its sign-ins (the anomalous ones flagged) for the access map.
 */
final class GetSecurityDashboardHandler
{
    /**
     * @return array{
     *     kpis: array{active_sessions: int, failed_logins_24h: int, security_alerts_24h: int, brute_force_24h: int, impossible_travel_24h: int, http_4xx_24h: int, http_5xx_24h: int, errors_per_hour: float, dead_letter_jobs_24h: int},
     *     origins: list<array{country_code: string|null, city: string|null, latitude: float|null, longitude: float|null, logins: int, anomalous: bool}>
     * }
     */
    public function handle(string $tenantId): array
    {
        $since = now()->subDay();
        $logs = fn () => UserAccessLog::query()->forTenant($tenantId)->where('occurred_at', '>=', $since);
        $errors = fn () => SystemTechnicalErrorLog::query()->forTenant($tenantId)->where('occurred_at', '>=', $since);

        $http4xx = $errors()->whereBetween('http_status_code', [400, 499])->count();
        $http5xx = $errors()->where('http_status_code', '>=', 500)->count();

        $origins = $logs()
            ->whereIn('event_type', [AccessEventType::LoginSuccess->value, AccessEventType::ImpossibleTravelAlert->value])
            ->whereNotNull('geo_country_code')
            ->select('geo_country_code', 'geo_city', DB::raw('MAX(geo_latitude) as lat'), DB::raw('MAX(geo_longitude) as lon'), DB::raw("SUM(CASE WHEN event_type = '".AccessEventType::LoginSuccess->value."' THEN 1 ELSE 0 END) as logins"), DB::raw("SUM(CASE WHEN anomaly = '".AccessAnomaly::ImpossibleTravel->value."' THEN 1 ELSE 0 END) as flagged"))
            ->groupBy('geo_country_code', 'geo_city')
            ->orderByDesc('logins')
            ->limit(100)
            ->toBase()
            ->get()
            ->map(fn ($row): array => [
                'country_code' => $row->geo_country_code,
                'city' => $row->geo_city,
                'latitude' => $row->lat === null ? null : (float) $row->lat,
                'longitude' => $row->lon === null ? null : (float) $row->lon,
                'logins' => (int) $row->logins,
                'anomalous' => (int) $row->flagged > 0,
            ])->all();

        $bruteForce = $logs()->where('anomaly', AccessAnomaly::BruteForce->value)->count();
        $impossibleTravel = $logs()->where('anomaly', AccessAnomaly::ImpossibleTravel->value)->count();
        $deadLetter = $errors()->where('service_component', ServiceComponent::QueueWorker->value)->count();
        $failedStatuses = $http4xx + $http5xx;

        return [
            'kpis' => [
                'active_sessions' => ActiveUserSession::query()->forTenant($tenantId)->live()->count(),
                'failed_logins_24h' => $logs()->whereIn('event_type', [AccessEventType::LoginFailed->value, AccessEventType::MfaChallengeFailed->value])->count(),
                'security_alerts_24h' => $bruteForce + $impossibleTravel,
                'brute_force_24h' => $bruteForce,
                'impossible_travel_24h' => $impossibleTravel,
                'http_4xx_24h' => $http4xx,
                'http_5xx_24h' => $http5xx,
                'errors_per_hour' => round($failedStatuses / 24, 2),
                'dead_letter_jobs_24h' => $deadLetter,
            ],
            'origins' => $origins,
        ];
    }
}
