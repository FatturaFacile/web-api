<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Infrastructure\Gateways;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\RequestException;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Modules\OpenApiInvoice\Application\Dto\GatewayResponse;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;
use Throwable;

/**
 * HTTP transport of the OpenAPI.com Invoice API on Laravel's Http client: environment-aware base URL, `Authorization: Bearer`
 * injection, timeouts, exponential backoff on 429 / 5xx / network errors (honouring Retry-After) and the call log.
 */
final class OpenApiHttpTransport
{
    public function __construct(
        private readonly OpenApiEnvironment $environment,
        private readonly string $token,
        private readonly int $timeoutSeconds,
        private readonly ApiCallLogger $logger,
    ) {}

    /**
     * @param  array<string, mixed>  $query
     * @param  array<string, mixed>|null  $json  JSON body
     * @param  array<string, string>  $headers
     * @param  array{body: string, type: string}|null  $raw  non JSON body (the FatturaPA XML)
     */
    public function send(string $method, string $path, array $query = [], ?array $json = null, array $headers = [], ?array $raw = null, ?string $accept = null): GatewayResponse
    {
        $attempts = 1;
        $started = hrtime(true);
        $request = $this->pending($headers, $accept, $attempts);
        $url = $path;
        $options = $this->normaliseQuery($query);

        try {
            $response = match (true) {
                $raw !== null => $request->withBody($raw['body'], $raw['type'])->send($method, $url, ['query' => $options]),
                $json !== null => $request->send($method, $url, ['query' => $options, 'json' => $json]),
                default => $request->send($method, $url, ['query' => $options]),
            };
        } catch (ConnectionException $e) {
            $this->log($method, $path, null, false, $attempts, $started, $query, $json, null, $e->getMessage(), $raw);

            throw new OpenApiGatewayException(0, 'The OpenAPI.com Invoice API cannot be reached.');
        } catch (RequestException $e) {
            $response = $e->response;
        } catch (Throwable $e) {
            $this->log($method, $path, null, false, $attempts, $started, $query, $json, null, $e->getMessage(), $raw);

            throw new OpenApiGatewayException(0, 'The OpenAPI.com Invoice API call failed: '.$e->getMessage());
        }

        return $this->interpret($response, $method, $path, $attempts, $started, $query, $json, $raw, $accept);
    }

    private function pending(array $headers, ?string $accept, int &$attempts): PendingRequest
    {
        $retries = max(1, (int) config('openapi_invoice.http_retries', 3));
        $base = max(0, (int) config('openapi_invoice.http_retry_base_ms', 400));

        return Http::baseUrl($this->environment->baseUrl())
            ->withToken($this->token)
            ->withHeaders($headers)
            ->accept($accept ?? 'application/json')
            ->timeout(max(1, $this->timeoutSeconds))
            ->connectTimeout(max(1, (int) config('openapi_invoice.connect_timeout_seconds', 10)))
            ->retry(
                $retries,
                function (int $attempt, Throwable $exception) use ($base, &$attempts): int {
                    $attempts = $attempt + 1;

                    $retryAfter = $exception instanceof RequestException ? (int) $exception->response->header('Retry-After') : 0;

                    return $retryAfter > 0 ? min($retryAfter, 30) * 1000 : $base * (2 ** ($attempt - 1));
                },
                static fn (Throwable $exception): bool => $exception instanceof ConnectionException
                    || ($exception instanceof RequestException && ($exception->response->status() === 429 || $exception->response->status() >= 500)),
                false,
            );
    }

    /**
     * Arrays become comma separated lists (`state=NEW,SENT`), the form the API documents for its multi value filters.
     *
     * @param  array<string, mixed>  $query
     * @return array<string, scalar>
     */
    private function normaliseQuery(array $query): array
    {
        $result = [];

        foreach ($query as $key => $value) {
            if ($value === null || $value === '' || $value === []) {
                continue;
            }

            $result[$key] = is_array($value) ? implode(',', array_map('strval', $value)) : (is_bool($value) ? ($value ? 'true' : 'false') : $value);
        }

        return $result;
    }

    /**
     * @param  array<string, mixed>  $query
     * @param  array<string, mixed>|null  $json
     * @param  array{body: string, type: string}|null  $raw
     */
    private function interpret(Response $response, string $method, string $path, int $attempts, int|float $started, array $query, ?array $json, ?array $raw, ?string $accept): GatewayResponse
    {
        $status = $response->status();
        $contentType = (string) $response->header('Content-Type');
        $isDocument = $accept !== null && $accept !== 'application/json' && $response->successful() && ! str_contains($contentType, 'json');

        if ($isDocument) {
            $this->log($method, $path, $status, true, $attempts, $started, $query, $json, ['document' => $contentType, 'bytes' => strlen($response->body())], null, $raw);

            return new GatewayResponse($status, '', [], [], $response->body(), $contentType);
        }

        $body = $response->json();
        $body = is_array($body) ? $body : [];

        if (! $response->successful() || ($body['success'] ?? true) === false) {
            $message = $this->errorMessage($body, $response);
            $this->log($method, $path, $status, false, $attempts, $started, $query, $json, $body, $message, $raw);

            throw new OpenApiGatewayException($status, $message, isset($body['error']) && is_scalar($body['error']) ? (string) $body['error'] : null, $body);
        }

        $this->log($method, $path, $status, true, $attempts, $started, $query, $json, $body, null, $raw);

        $data = $body['data'] ?? [];

        return new GatewayResponse(
            $status,
            is_string($body['message'] ?? null) ? $body['message'] : '',
            is_array($data) ? $data : [],
            $body,
            null,
            $contentType,
            isset($body['event_id']) && is_scalar($body['event_id']) ? (string) $body['event_id'] : null,
        );
    }

    /**
     * @param  array<array-key, mixed>  $body
     */
    private function errorMessage(array $body, Response $response): string
    {
        if (is_string($body['message'] ?? null) && $body['message'] !== '') {
            return $body['message'];
        }

        if (is_string($body['error'] ?? null) && $body['error'] !== '') {
            return $body['error'];
        }

        return 'HTTP '.$response->status().' '.$response->reason();
    }

    /**
     * @param  array<string, mixed>  $query
     * @param  array<array-key, mixed>|null  $json
     * @param  array<array-key, mixed>|null  $responseBody
     * @param  array{body: string, type: string}|null  $raw
     */
    private function log(string $method, string $path, ?int $status, bool $success, int $attempts, int|float $started, array $query, ?array $json, ?array $responseBody, ?string $error, ?array $raw): void
    {
        $request = array_filter(['query' => $query ?: null, 'body' => $json, 'raw' => $raw === null ? null : ['type' => $raw['type'], 'bytes' => strlen($raw['body'])]], static fn (mixed $value): bool => $value !== null);

        $this->logger->record(strtoupper($method), $path, $this->environment->value, $status, $success, $attempts, (int) ((hrtime(true) - $started) / 1_000_000), $request ?: null, $responseBody, $error);
    }
}
