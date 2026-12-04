<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Models\OaiSetting;

/**
 * Builds the `api_configurations` of a company: one callback per event of the country, all pointing at the public webhook of the
 * company and carrying its secret in the X-Webhook-Secret header (the credential the webhook endpoint checks).
 */
final class CallbackBindingBuilder
{
    public const string SECRET_HEADER = 'X-Webhook-Secret';

    /**
     * @param  list<string>|null  $events  restrict to these events (defaults to every event of the country)
     * @return list<array{event: string, callback: array<string, mixed>}>
     */
    public function build(OaiSetting $setting, OpenApiCountry $country, ?array $events = null): array
    {
        $allowed = $country->callbackEvents();
        $selected = $events === null ? $allowed : array_values(array_intersect($allowed, $events));
        $url = url($setting->webhookPath());
        $retry = max(0, (int) config('openapi_invoice.http_retries', 3));

        return array_map(static fn (string $event): array => [
            'event' => $event,
            'callback' => [
                'method' => 'JSON',
                'url' => $url,
                'retry' => $retry,
                'headers' => [self::SECRET_HEADER => (string) $setting->webhook_secret],
                'custom' => ['event' => $event, 'country' => $country->value],
            ],
        ], $selected);
    }

    /**
     * The bindings as stored locally: the secret never leaves the API once it is bound.
     *
     * @param  list<array<string, mixed>>  $bindings
     * @return list<array<string, mixed>>
     */
    public function redact(array $bindings): array
    {
        return array_map(static function (array $binding): array {
            if (isset($binding['callback']['headers']) && is_array($binding['callback']['headers'])) {
                $binding['callback']['headers'] = array_map(static fn (mixed $value): string => '[redacted]', $binding['callback']['headers']);
            }

            return $binding;
        }, $bindings);
    }
}
