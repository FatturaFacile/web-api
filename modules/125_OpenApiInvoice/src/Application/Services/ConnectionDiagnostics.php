<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Modules\OpenApiInvoice\Domain\Enums\ConnectionStatus;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Exceptions\NotConfiguredException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;
use Modules\OpenApiInvoice\Models\OaiSetting;

/**
 * Connection diagnostics: lists the company configurations of every enabled country (the cheapest authenticated read) and
 * reports reachability, authentication and latency per country. The result is kept on the settings.
 */
final class ConnectionDiagnostics
{
    public function __construct(private readonly SettingsService $settings) {}

    /**
     * @return array{status: string, latency_ms: int|null, message: string, checks: list<array{country: string, ok: bool, latency_ms: int|null, configurations: int|null, message: string|null, code: string|null}>}
     */
    public function run(): array
    {
        $setting = $this->settings->currentOrCreate();

        try {
            $gateway = $this->settings->gateway(false);
        } catch (NotConfiguredException $e) {
            return $this->store($setting, ConnectionStatus::Failed, null, $e->errorCode(), []);
        }

        $checks = [];
        $countries = array_values(array_filter(OpenApiCountry::cases(), fn (OpenApiCountry $country): bool => $country->hasConfigurations() && $setting->countryEnabled($country->value)));

        foreach ($countries === [] ? [OpenApiCountry::Italy] : $countries as $country) {
            $started = hrtime(true);

            try {
                $response = $gateway->listConfigurations($country);
                $checks[] = ['country' => $country->value, 'ok' => true, 'latency_ms' => $this->elapsed($started), 'configurations' => count($response->records()), 'message' => null, 'code' => null];
            } catch (OpenApiGatewayException $e) {
                $checks[] = ['country' => $country->value, 'ok' => false, 'latency_ms' => $this->elapsed($started), 'configurations' => null, 'message' => $e->remoteMessage, 'code' => $e->errorCode()];
            }
        }

        $failed = array_values(array_filter($checks, static fn (array $check): bool => ! $check['ok']));
        $latency = (int) round(array_sum(array_column($checks, 'latency_ms')) / max(1, count($checks)));

        return $this->store($setting, $failed === [] ? ConnectionStatus::Connected : ConnectionStatus::Failed, $latency, $failed[0]['code'] ?? 'ok', $checks, $failed[0]['message'] ?? null);
    }

    /**
     * @param  list<array<string, mixed>>  $checks
     * @return array{status: string, latency_ms: int|null, message: string, checks: list<array{country: string, ok: bool, latency_ms: int|null, configurations: int|null, message: string|null, code: string|null}>}
     */
    private function store(OaiSetting $setting, ConnectionStatus $status, ?int $latency, string $code, array $checks, ?string $remoteMessage = null): array
    {
        $message = $remoteMessage ?? $code;

        $setting->forceFill([
            'connection_status' => $status->value,
            'last_connection_tested_at' => now(),
            'last_connection_latency_ms' => $latency,
            'last_connection_message' => $message,
        ])->save();

        /** @var list<array{country: string, ok: bool, latency_ms: int|null, configurations: int|null, message: string|null, code: string|null}> $checks */
        return ['status' => $status->value, 'latency_ms' => $latency, 'message' => $message, 'checks' => $checks];
    }

    private function elapsed(int|float $started): int
    {
        return (int) ((hrtime(true) - $started) / 1_000_000);
    }
}
