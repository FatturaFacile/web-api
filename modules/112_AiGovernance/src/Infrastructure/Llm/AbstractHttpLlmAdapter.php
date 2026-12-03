<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Infrastructure\Llm;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\RequestException;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\AiGovernance\Application\Contracts\LlmProviderClientInterface;
use Modules\AiGovernance\Application\DTOs\LlmCompletion;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Exceptions\ProviderUnavailableException;
use Throwable;

/**
 * Shared HTTP behaviour of the provider adapters: timeouts, a bounded retry on connection failures and 5xx answers, a circuit breaker per endpoint
 * (consecutive failures open it for a cooldown) and the translation of every failure into ProviderUnavailableException. The subclasses only build
 * the wire request and read the answer; they never see anything but the pseudonymised prompt.
 */
abstract class AbstractHttpLlmAdapter implements LlmProviderClientInterface
{
    public function complete(LlmRequest $request, ResolvedRoute $route): LlmCompletion
    {
        $endpoint = $this->baseUrl($route);
        $circuit = 'ai-gov:circuit:'.sha1($this->provider()->value.'|'.$endpoint);

        if ((int) Cache::get($circuit.':open_until', 0) > time()) {
            throw new ProviderUnavailableException($this->provider()->value, 'circuit_open');
        }

        $started = hrtime(true);

        try {
            $json = $this->send($request, $route, $endpoint);
        } catch (ProviderUnavailableException $exception) {
            $this->recordFailure($circuit);

            throw $exception;
        } catch (Throwable $exception) {
            $this->recordFailure($circuit);

            throw new ProviderUnavailableException($this->provider()->value, $exception::class);
        }

        Cache::forget($circuit.':failures');
        Cache::forget($circuit.':open_until');

        return $this->parse($json, $route, (int) round((hrtime(true) - $started) / 1_000_000));
    }

    /**
     * @return array<string, mixed>
     */
    abstract protected function send(LlmRequest $request, ResolvedRoute $route, string $endpoint): array;

    /**
     * @param  array<string, mixed>  $json
     */
    abstract protected function parse(array $json, ResolvedRoute $route, int $latencyMs): LlmCompletion;

    abstract protected function defaultEndpoint(): ?string;

    protected function baseUrl(ResolvedRoute $route): string
    {
        $endpoint = rtrim((string) ($route->endpoint ?: $this->defaultEndpoint()), '/');

        if ($endpoint === '') {
            throw new ProviderUnavailableException($this->provider()->value, 'no_endpoint');
        }

        return $endpoint;
    }

    /**
     * @param  array<string, string>  $headers
     * @param  array<string, mixed>  $payload
     * @return array<string, mixed>
     */
    protected function post(string $url, array $headers, array $payload): array
    {
        /** @var PendingRequest $client */
        $client = Http::withHeaders($headers)
            ->acceptJson()
            ->asJson()
            ->connectTimeout((int) config('ai_governance.http.connect_timeout_seconds', 10))
            ->timeout((int) config('ai_governance.http.timeout_seconds', 60))
            ->retry(
                (int) config('ai_governance.http.retries', 1) + 1,
                (int) config('ai_governance.http.retry_sleep_ms', 250),
                static fn (Throwable $exception): bool => $exception instanceof ConnectionException
                    || ($exception instanceof RequestException && $exception->response->serverError()),
                throw: false,
            );

        try {
            $response = $client->post($url, $payload);
        } catch (ConnectionException) {
            throw new ProviderUnavailableException($this->provider()->value, 'connection');
        }

        if ($response->failed()) {
            throw new ProviderUnavailableException($this->provider()->value, 'http_'.$response->status());
        }

        $json = $response->json();

        if (! is_array($json)) {
            throw new ProviderUnavailableException($this->provider()->value, 'invalid_response');
        }

        return $json;
    }

    protected function recordFailure(string $circuit): void
    {
        $failures = (int) Cache::get($circuit.':failures', 0) + 1;
        $cooldown = (int) config('ai_governance.http.circuit_cooldown_seconds', 60);

        Cache::put($circuit.':failures', $failures, $cooldown * 4);

        if ($failures >= (int) config('ai_governance.http.circuit_failure_threshold', 5)) {
            Cache::put($circuit.':open_until', time() + $cooldown, $cooldown * 2);
        }
    }

    protected function estimateTokens(string $text): int
    {
        return max(1, (int) ceil(strlen($text) / 4));
    }
}
