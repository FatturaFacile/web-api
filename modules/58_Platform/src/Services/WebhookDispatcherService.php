<?php

declare(strict_types=1);

namespace Modules\Platform\Services;

use Illuminate\Support\Facades\Http;
use Modules\Platform\Models\NotificationWebhook;

/**
 * Dispatches signed outbound webhook payloads with HMAC-SHA256 verification headers and response capture.
 */
final class WebhookDispatcherService
{
    /**
     * @param  array<string, mixed>  $payload
     * @return array{dispatched: int, failed: int, last_status: int|null, error: string|null}
     */
    public function dispatch(?string $tenantId, ?string $userId, string $eventKey, array $payload): array
    {
        if ($tenantId === null) {
            return ['dispatched' => 0, 'failed' => 0, 'last_status' => null, 'error' => null];
        }

        $webhooks = NotificationWebhook::query()
            ->where('tenant_id', $tenantId)
            ->where('is_active', true)
            ->when($userId !== null, static function ($query) use ($userId): void {
                $query->where(static function ($inner) use ($userId): void {
                    $inner->whereNull('user_id')->orWhere('user_id', $userId);
                });
            })
            ->get();

        $dispatched = 0;
        $failed = 0;
        $lastStatus = null;
        $lastError = null;

        foreach ($webhooks as $webhook) {
            $subscribed = $webhook->event_keys;
            if (is_array($subscribed) && $subscribed !== [] && ! in_array($eventKey, $subscribed, true) && ! in_array('*', $subscribed, true)) {
                continue;
            }

            $result = $this->sendToWebhook($webhook, $eventKey, $payload);
            $lastStatus = $result['status'];
            if ($result['ok']) {
                $dispatched++;
            } else {
                $failed++;
                $lastError = $result['error'];
            }
        }

        return [
            'dispatched' => $dispatched,
            'failed' => $failed,
            'last_status' => $lastStatus,
            'error' => $lastError,
        ];
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array{ok: bool, status: int|null, body: string|null, error: string|null}
     */
    public function sendToWebhook(NotificationWebhook $webhook, string $eventKey, array $payload): array
    {
        $envelope = [
            'event' => $eventKey,
            'timestamp' => now()->toIso8601String(),
            'data' => $payload,
        ];
        $json = json_encode($envelope, JSON_THROW_ON_ERROR);
        $signature = hash_hmac('sha256', $json, $webhook->secret);

        try {
            $response = Http::timeout(max(1, $webhook->timeout_seconds))
                ->withHeaders([
                    'Content-Type' => 'application/json',
                    'X-FatturaFacile-Event' => $eventKey,
                    'X-FatturaFacile-Signature' => 'sha256='.$signature,
                ])
                ->withBody($json, 'application/json')
                ->post($webhook->url);

            $status = $response->status();
            $body = mb_substr($response->body(), 0, 2000);
            $ok = $response->successful();

            $webhook->forceFill([
                'last_status_code' => $status,
                'last_response_body' => $body,
                'last_triggered_at' => now(),
            ])->save();

            return [
                'ok' => $ok,
                'status' => $status,
                'body' => $body,
                'error' => $ok ? null : "HTTP {$status}",
            ];
        } catch (\Throwable $e) {
            $webhook->forceFill([
                'last_status_code' => 0,
                'last_response_body' => mb_substr($e->getMessage(), 0, 2000),
                'last_triggered_at' => now(),
            ])->save();

            return [
                'ok' => false,
                'status' => null,
                'body' => null,
                'error' => $e->getMessage(),
            ];
        }
    }
}
