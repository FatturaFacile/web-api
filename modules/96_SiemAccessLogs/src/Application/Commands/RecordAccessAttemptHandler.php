<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Modules\SiemAccessLogs\Application\Services\ImmutableLedger;
use Modules\SiemAccessLogs\Application\Services\SecurityAlertNotifier;
use Modules\SiemAccessLogs\Application\Services\SessionRegistry;
use Modules\SiemAccessLogs\Application\Services\ThreatDetectionService;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Services\PiiRedactor;
use Modules\SiemAccessLogs\Infrastructure\GeoIp\GeoIpResolver;
use Modules\SiemAccessLogs\Models\ActiveUserSession;
use Modules\SiemAccessLogs\Models\UserAccessLog;
use Modules\SiemAccessLogs\Support\ClientContext;

/**
 * Journals an authentication event: resolves the location (graceful when unknown), masks the attempted e-mail, scrubs the metadata, runs the threat
 * detection (brute force on failures, impossible travel on a successful sign-in) and appends the record to the hash chain. An impossible travel also
 * writes an `ImpossibleTravelAlert` record, blocks the address for the user, ends the sessions opened from it and alerts the administrators (Mod 008).
 */
final class RecordAccessAttemptHandler
{
    public function __construct(
        private readonly ImmutableLedger $ledger,
        private readonly GeoIpResolver $geo,
        private readonly ThreatDetectionService $threats,
        private readonly PiiRedactor $redactor,
        private readonly SessionRegistry $sessions,
        private readonly SecurityAlertNotifier $notifier,
    ) {}

    public function handle(RecordAccessAttemptCommand $command): AccessAttemptOutcome
    {
        $location = $this->geo->resolve($command->ipAddress, $command->request);
        $maskedEmail = ClientContext::maskEmail($command->emailAttempted);
        $metadata = $this->redactor->redactArray($command->metadata);
        $anomaly = null;
        $burst = null;

        if ($command->eventType->isFailure()) {
            $burst = $this->threats->bruteForce($command->ipAddress, $command->userId, $maskedEmail);

            if ($burst['burst']) {
                $anomaly = AccessAnomaly::BruteForce;
                $metadata['failures_in_window'] = $burst['count'];
                $metadata['detected_by'] = $burst['by'];
            }
        }

        $base = [
            'user_id' => $command->userId,
            'email_attempted' => $maskedEmail,
            'ip_address' => $command->ipAddress,
            'geo_country_code' => $location->countryCode,
            'geo_city' => ClientContext::truncate($location->city, 120),
            'geo_latitude' => $location->latitude,
            'geo_longitude' => $location->longitude,
            'user_agent' => ClientContext::truncate($command->userAgent, 512),
            'client_platform' => ($command->platform ?? ClientContext::platform($command->request))->value,
            'device_fingerprint' => $command->deviceFingerprint ?? ClientContext::fingerprint($command->request),
            'is_sysadmin_action' => $command->isSysadminAction,
        ];

        $log = $this->ledger->append(UserAccessLog::class, $command->tenantId, $base + [
            'event_type' => $command->eventType->value,
            'anomaly' => $anomaly?->value,
            'metadata' => $metadata,
        ]);

        if ($burst !== null && $burst['first']) {
            $this->notifier->alert($command->tenantId, 'brute_force', [
                'ip' => (string) $command->ipAddress, 'count' => $burst['count'], 'minutes' => (int) config('siem.brute_force.window_minutes', 15),
            ]);
        }

        $travel = $command->eventType === AccessEventType::LoginSuccess
            ? $this->threats->impossibleTravel($command->tenantId, $command->userId, $location, $log->occurred_at->getTimestamp(), (string) $log->id)
            : null;

        if ($travel === null || $command->userId === null) {
            return new AccessAttemptOutcome($log, null, $anomaly);
        }

        $alert = $this->ledger->append(UserAccessLog::class, $command->tenantId, $base + [
            'event_type' => AccessEventType::ImpossibleTravelAlert->value,
            'anomaly' => AccessAnomaly::ImpossibleTravel->value,
            'metadata' => $travel + ['trigger_log_id' => (string) $log->id],
        ]);

        $this->threats->block($command->userId, $command->ipAddress);
        $this->endSessionsFromAddress($command);
        $this->notifier->alert($command->tenantId, 'impossible_travel', [
            'ip' => (string) $command->ipAddress,
            'from' => trim((string) ($travel['from_city'] ?? '').' '.(string) ($travel['from_country'] ?? '')),
            'to' => trim((string) $location->city.' '.(string) $location->countryCode),
            'distance' => (int) $travel['distance_km'],
            'speed' => (int) $travel['speed_kmh'],
        ]);

        return new AccessAttemptOutcome($log, $alert, AccessAnomaly::ImpossibleTravel, true);
    }

    private function endSessionsFromAddress(RecordAccessAttemptCommand $command): void
    {
        ActiveUserSession::query()
            ->where('user_id', $command->userId)
            ->where('ip_address', $command->ipAddress)
            ->whereNull('revoked_at')
            ->where('started_at', '>=', now()->subMinutes(10))
            ->get()
            ->each(fn (ActiveUserSession $session) => $this->sessions->revoke($session, null, SessionRegistry::REASON_IMPOSSIBLE_TRAVEL));
    }
}
