<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Drivers;

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Http;
use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Contracts\VlmDriverInterface;
use Modules\Wms\Vlm\DTOs\VlmDispatchResult;
use Modules\Wms\Vlm\DTOs\VlmStatusResult;
use Modules\Wms\Vlm\Enums\VlmRequestStatus;
use Modules\Wms\Vlm\Exceptions\VlmGatewayException;

/**
 * What the gateway drivers of the lift makers share: the HTTP client aimed at the endpoint of the device, the paths and status
 * words read from configuration (a device can override them in its settings), and the translation of an answer. A driver only
 * says how its maker names the fields.
 */
abstract class AbstractVlmDriver implements VlmDriverInterface
{
    /**
     * The body that asks the gateway to bring the tray to the bay.
     *
     * @return array<string, mixed>
     */
    abstract protected function payload(WmsVlmDevice $device, WmsVlmRequest $request, string $callbackUrl): array;

    /**
     * The identifier the gateway gave to the request.
     *
     * @param  array<string, mixed>  $body
     */
    abstract protected function referenceOf(array $body): ?string;

    /**
     * The gateway's own word for the state of the request.
     *
     * @param  array<string, mixed>  $body
     */
    abstract protected function stateOf(array $body): ?string;

    /**
     * The quantity the operator handled at the bay, when the gateway reports it.
     *
     * @param  array<string, mixed>  $body
     */
    abstract protected function quantityOf(array $body): ?string;

    public function dispatch(WmsVlmDevice $device, WmsVlmRequest $request, string $callbackUrl): VlmDispatchResult
    {
        $response = $this->send($device, 'POST', $this->setting($device, 'dispatch_path'), $this->payload($device, $request, $callbackUrl));
        $body = $this->bodyOf($response);

        if (! $response->successful()) {
            return new VlmDispatchResult(false, null, $body, $this->errorOf($response, $body));
        }

        $reference = $this->referenceOf($body);

        return new VlmDispatchResult($reference !== null, $reference, $body, $reference === null ? 'The gateway accepted the request without an identifier.' : null);
    }

    public function status(WmsVlmDevice $device, WmsVlmRequest $request): VlmStatusResult
    {
        $response = $this->send($device, 'GET', $this->referencePath($device, 'status_path', $request));
        $body = $this->bodyOf($response);

        if (! $response->successful()) {
            return new VlmStatusResult(VlmRequestStatus::Failed, null, $this->errorOf($response, $body), $body);
        }

        $state = $this->stateOf($body);
        $mapped = $state === null ? null : ($this->setting($device, 'statuses')[$state] ?? null);

        if (! is_string($mapped) || VlmRequestStatus::tryFrom($mapped) === null) {
            return new VlmStatusResult(VlmRequestStatus::Failed, null, 'The gateway reported an unknown state: '.($state ?? 'none'), $body);
        }

        $status = VlmRequestStatus::from($mapped);

        return new VlmStatusResult($status, $this->quantityOf($body), $status === VlmRequestStatus::Failed ? $this->errorOf($response, $body) : null, $body);
    }

    public function cancel(WmsVlmDevice $device, WmsVlmRequest $request): bool
    {
        return $this->send($device, $this->cancelMethod(), $this->referencePath($device, 'cancel_path', $request))->successful();
    }

    public function ping(WmsVlmDevice $device): bool
    {
        try {
            return $this->send($device, 'GET', $this->setting($device, 'ping_path'))->successful();
        } catch (VlmGatewayException) {
            return false;
        }
    }

    protected function cancelMethod(): string
    {
        return 'POST';
    }

    /**
     * A device setting, else the configured default of the vendor.
     */
    protected function setting(WmsVlmDevice $device, string $key): mixed
    {
        $own = $device->settings[$key] ?? null;

        return $own ?? config('wms_vlm.vendors.'.$this->vendor().'.'.$key);
    }

    protected function operationOf(WmsVlmDevice $device, WmsVlmRequest $request): string
    {
        return (string) ($this->setting($device, 'operations')[$request->request_type] ?? strtoupper($request->request_type));
    }

    private function referencePath(WmsVlmDevice $device, string $key, WmsVlmRequest $request): string
    {
        return str_replace('{reference}', rawurlencode((string) $request->external_reference), (string) $this->setting($device, $key));
    }

    /**
     * @param  array<string, mixed>|null  $payload
     *
     * @throws VlmGatewayException
     */
    private function send(WmsVlmDevice $device, string $method, mixed $path, ?array $payload = null): Response
    {
        if ($device->endpoint_url === null || $device->endpoint_url === '') {
            throw new VlmGatewayException('The lift has no endpoint configured.');
        }

        try {
            return $this->client($device)->send($method, '/'.ltrim((string) $path, '/'), $payload === null ? [] : ['json' => $payload]);
        } catch (ConnectionException $exception) {
            throw new VlmGatewayException('The lift gateway cannot be reached: '.$exception->getMessage(), 0, $exception);
        }
    }

    private function client(WmsVlmDevice $device): PendingRequest
    {
        $client = Http::acceptJson()
            ->baseUrl(rtrim((string) $device->endpoint_url, '/'))
            ->timeout((int) config('wms_vlm.timeout_seconds', 10));

        return $device->auth_token !== null && $device->auth_token !== '' ? $client->withToken($device->auth_token) : $client;
    }

    /**
     * @return array<string, mixed>
     */
    private function bodyOf(Response $response): array
    {
        $json = $response->json();

        return is_array($json) ? $json : [];
    }

    /**
     * @param  array<string, mixed>  $body
     */
    private function errorOf(Response $response, array $body): string
    {
        $message = $body['message'] ?? $body['error'] ?? null;

        return 'HTTP '.$response->status().(is_string($message) && $message !== '' ? ': '.$message : '');
    }
}
