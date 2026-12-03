<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Drivers;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Modules\AiOrchestrator\Domain\Contracts\IAiProviderDriver;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderFailedException;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderTransientException;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderHealth;

/**
 * HTTP plumbing shared by the drivers: timeouts, the mapping of an HTTP failure to a transient (429, 502, 503, 504, 408, timeout or
 * refused connection: worth a failover) or a final provider error, and the handshake timing. The body of an error response is never
 * copied into an exception, a log or a response: some vendors echo the key.
 */
abstract class AbstractHttpDriver implements IAiProviderDriver
{
    private const array TRANSIENT_STATUSES = [408, 429, 502, 503, 504];

    /**
     * @param  array<string, string>  $headers
     */
    protected function client(array $headers = [], ?int $timeout = null): PendingRequest
    {
        return Http::timeout($timeout ?? (int) config('ai_orchestrator.http.timeout_seconds', 90))
            ->connectTimeout((int) config('ai_orchestrator.http.connect_timeout_seconds', 10))
            ->acceptJson()
            ->asJson()
            ->withHeaders($headers);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, string>  $headers
     * @return array<string, mixed>
     */
    protected function postJson(ProviderEndpoint $endpoint, string $url, array $payload, array $headers = []): array
    {
        try {
            $response = $this->client($headers)->post($url, $payload);
        } catch (ConnectionException) {
            throw ProviderTransientException::because503($endpoint->provider->value, 'connection');
        }

        return $this->decode($endpoint, $response);
    }

    /**
     * @return array<string, mixed>
     */
    protected function decode(ProviderEndpoint $endpoint, Response $response): array
    {
        $this->assertSuccessful($endpoint, $response);

        $json = $response->json();

        return is_array($json) ? $json : [];
    }

    protected function assertSuccessful(ProviderEndpoint $endpoint, Response $response): void
    {
        $status = $response->status();

        if ($status >= 200 && $status < 300) {
            return;
        }

        $provider = $endpoint->provider->value;

        throw match (true) {
            in_array($status, self::TRANSIENT_STATUSES, true) => ProviderTransientException::because503($provider, 'http_'.$status),
            $status === 401 || $status === 403 => ProviderFailedException::forProvider('provider_auth_failed', $provider, $status),
            $status === 404 => ProviderFailedException::forProvider('model_not_found', $provider, $status),
            default => ProviderFailedException::forProvider('provider_error', $provider, $status),
        };
    }

    /**
     * Runs a handshake request and turns every failure into a ProviderHealth with a stable code.
     *
     * @param  callable(): array{ok: bool, models: list<string>, status: int}  $probe  throws ConnectionException on a network failure
     */
    protected function measure(ProviderEndpoint $endpoint, callable $probe): ProviderHealth
    {
        $started = hrtime(true);

        try {
            $result = $probe();
        } catch (ConnectionException) {
            return new ProviderHealth(false, false, $this->elapsedMs($started), 'unreachable');
        } catch (AiOrchestratorException $exception) {
            return new ProviderHealth(true, false, $this->elapsedMs($started), $exception->errorCode());
        }

        $latency = $this->elapsedMs($started);

        if (! $result['ok']) {
            $code = match (true) {
                $result['status'] === 401 || $result['status'] === 403 || $result['status'] === 400 => 'unauthorized',
                $result['status'] === 404 => 'model_not_found',
                $result['status'] === 408 || $result['status'] === 504 => 'timeout',
                default => 'http_error',
            };

            return new ProviderHealth($result['status'] !== 0, false, $latency, $code);
        }

        $models = array_slice($result['models'], 0, 50);
        $available = $result['models'] === [] ? true : $this->modelListed($endpoint->model, $result['models']);

        return new ProviderHealth(true, $available, $latency, $available ? null : 'model_not_found', $models);
    }

    /**
     * @param  list<string>  $models
     */
    protected function modelListed(string $wanted, array $models): bool
    {
        $needle = strtolower($wanted);

        foreach ($models as $model) {
            $name = strtolower($model);

            if ($name === $needle || str_starts_with($name, $needle.':') || str_starts_with($name, $needle.'-') || str_ends_with($name, '/'.$needle)) {
                return true;
            }
        }

        return false;
    }

    /**
     * GET handshake on a model listing (or a single model) endpoint.
     *
     * @param  array<string, string>  $headers
     * @param  callable(mixed): list<string>  $extractModels  names of the models in the decoded body
     */
    protected function probe(ProviderEndpoint $endpoint, string $url, array $headers, callable $extractModels): ProviderHealth
    {
        return $this->measure($endpoint, function () use ($url, $headers, $extractModels): array {
            $response = $this->client($headers, (int) config('ai_orchestrator.http.health_timeout_seconds', 10))->get($url);
            $ok = $response->successful();

            return ['ok' => $ok, 'models' => $ok ? $extractModels($response->json()) : [], 'status' => $response->status()];
        });
    }

    protected function estimateTokens(string $text): int
    {
        return max(1, (int) ceil(strlen($text) / 4));
    }

    protected function joinUrl(string $base, string $path): string
    {
        return rtrim($base, '/').'/'.ltrim($path, '/');
    }

    private function elapsedMs(int $started): int
    {
        return (int) round((hrtime(true) - $started) / 1_000_000);
    }
}
