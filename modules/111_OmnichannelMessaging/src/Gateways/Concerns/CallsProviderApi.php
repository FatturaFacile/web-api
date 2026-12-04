<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Gateways\Concerns;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\RequestException;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Modules\OmnichannelMessaging\Gateways\Dto\GatewayResult;
use Throwable;

/**
 * The HTTP behaviour every gateway shares: bounded timeout, retry with a short back-off on connection errors, 429 and 5xx (never on a 4xx that a retry
 * cannot fix), and the translation of a provider answer into a GatewayResult.
 */
trait CallsProviderApi
{
    protected function http(): PendingRequest
    {
        return Http::acceptJson()
            ->timeout((int) config('omnichannel.http.timeout_seconds', 15))
            ->retry(
                (int) config('omnichannel.http.retries', 3),
                (int) config('omnichannel.http.retry_sleep_ms', 250),
                static fn (Throwable $e): bool => $e instanceof ConnectionException
                    || ($e instanceof RequestException && in_array($e->response->status(), [429, 500, 502, 503, 504], true)),
                false,
            );
    }

    protected function isRetryableStatus(int $status): bool
    {
        return $status === 429 || $status >= 500;
    }

    /**
     * @param  callable(): Response  $call
     */
    protected function attempt(callable $call): Response|GatewayResult
    {
        try {
            return $call();
        } catch (ConnectionException $e) {
            return GatewayResult::failed($e->getMessage(), true);
        }
    }

    protected function failureFrom(Response $response, string $fallbackKey = 'error'): GatewayResult
    {
        $body = $response->json();
        $message = is_array($body)
            ? (string) ($body['error']['message'] ?? $body['description'] ?? $body['message'] ?? $body[$fallbackKey] ?? $response->body())
            : $response->body();

        return GatewayResult::failed(mb_substr('HTTP '.$response->status().': '.$message, 0, 500), $this->isRetryableStatus($response->status()));
    }
}
