<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Infrastructure\Webhook;

/**
 * Reads a callback of OpenAPI.com. The event is taken from the body, from the `custom` echo bound at registration, from a header,
 * and as a last resort inferred from the shape of the document (a receipt carries `items` and `status`, an invoice `state`).
 */
final class WebhookPayloadParser
{
    private const array INVOICE_EVENTS = ['customer-invoice', 'supplier-invoice'];

    private const array RECEIPT_EVENTS = ['receipt', 'receipt-credentials', 'receipt-retry', 'receipt-error'];

    /**
     * @param  array<array-key, mixed>  $body
     * @return array{event: string, resource: string, remote_id: string|null, data: array<string, mixed>, country: string|null}
     */
    public function parse(array $body, ?string $headerEvent = null): array
    {
        $data = is_array($body['data'] ?? null) && ! array_is_list($body['data']) ? $body['data'] : $body;
        $custom = $this->custom($body['custom'] ?? ($body['callback']['custom'] ?? ($data['custom'] ?? null)));

        $event = $this->string($body['event'] ?? null) ?? $this->string($custom['event'] ?? null) ?? $this->string($headerEvent) ?? $this->infer($data);
        $resource = match (true) {
            in_array($event, self::INVOICE_EVENTS, true) => 'invoice',
            in_array($event, self::RECEIPT_EVENTS, true) => 'receipt',
            $event === 'formal-agreement' => 'configuration',
            default => 'other',
        };

        return [
            'event' => $event,
            'resource' => $resource,
            'remote_id' => $this->string($data['id'] ?? ($data['_id'] ?? null)),
            'data' => $data,
            'country' => $this->string($custom['country'] ?? null) ?? $this->country($data),
        ];
    }

    /**
     * Stable fingerprint of a delivery: the same body delivered again (a retry of the service) is the same event.
     *
     * @param  array<array-key, mixed>  $body
     */
    public function fingerprint(string $event, array $body): string
    {
        return hash('sha256', $event.'|'.json_encode($this->canonical($body), JSON_UNESCAPED_SLASHES | JSON_UNESCAPED_UNICODE));
    }

    /**
     * @param  array<array-key, mixed>  $value
     * @return array<array-key, mixed>
     */
    private function canonical(array $value): array
    {
        foreach ($value as $key => $item) {
            if (is_array($item)) {
                $value[$key] = $this->canonical($item);
            }
        }

        if (! array_is_list($value)) {
            ksort($value);
        }

        return $value;
    }

    /**
     * @return array<string, mixed>
     */
    private function custom(mixed $custom): array
    {
        if (is_string($custom) && $custom !== '') {
            $decoded = json_decode($custom, true);

            return is_array($decoded) ? $decoded : [];
        }

        return is_array($custom) ? $custom : [];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function infer(array $data): string
    {
        if (isset($data['items'], $data['status'])) {
            return $data['status'] === 'failed' ? 'receipt-error' : 'receipt';
        }

        if (isset($data['state'])) {
            return ($data['direction'] ?? 'outgoing') === 'incoming' ? 'supplier-invoice' : 'customer-invoice';
        }

        return 'unknown';
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function country(array $data): ?string
    {
        $details = is_array($data['details'] ?? null) ? $data['details'] : [];

        return match (true) {
            isset($details['sdi_status']) || isset($details['sdi_id']) => 'IT',
            isset($details['network']) || isset($details['siren']) => 'FR',
            default => null,
        };
    }

    private function string(mixed $value): ?string
    {
        return is_scalar($value) && (string) $value !== '' ? (string) $value : null;
    }
}
