<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping\Carriers;

use App\Exceptions\UnsafeOutboundUrlException;
use App\Services\Security\OutboundUrlGuard;
use Carbon\CarbonImmutable;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\PendingRequest;
use Illuminate\Http\Client\Response;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Modules\Inventory\Contracts\ShippingCarrierDriver;
use Modules\Inventory\Contracts\TestsCarrierConnection;
use Modules\Inventory\DTOs\CarrierBooking;
use Modules\Inventory\Exceptions\CarrierException;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Services\Shipping\CarrierLabelZpl;

/**
 * Shared plumbing of the external carrier drivers: per-tenant credentials stored encrypted on the carrier, a guarded
 * HTTP client (public https hosts only, pinned, no redirects), OAuth token caching, label decoding and status mapping.
 *
 * A concrete driver supplies its carrier-specific payloads, one `*Driver` class per carrier, and is the only place
 * that talks to that carrier, so every test fakes it with `Http::fake()`.
 */
abstract class AbstractCarrierDriver implements ShippingCarrierDriver, TestsCarrierConnection
{
    public const array LABEL_FORMATS = ['pdf', 'zpl', 'png'];

    protected const int TIMEOUT_SECONDS = 30;

    protected const int REASON_LENGTH = 120;

    protected const int LINE_LENGTH = 35;

    /** Countries sharing one customs territory with Italy: no customs data is needed between them. */
    private const array EU = ['AT', 'BE', 'BG', 'HR', 'CY', 'CZ', 'DK', 'EE', 'FI', 'FR', 'DE', 'GR', 'HU', 'IE', 'IT', 'LV', 'LT', 'LU', 'MT', 'NL', 'PL', 'PT', 'RO', 'SK', 'SI', 'ES', 'SE'];

    private const array SWISS_TERRITORY = ['CH', 'LI'];

    /**
     * Driver code, display name, the credential keys of this carrier and what it can do.
     *
     * @return array{code: string, name: string, fields: list<array{key: string, type: string, required: bool, options?: list<string>}>, capabilities: array{rates: bool, cancel: bool, label_formats: list<string>}}
     */
    abstract public static function definition(): array;

    /** Display name used in messages. */
    abstract protected function brand(): string;

    abstract protected function defaultBaseUrl(): string;

    /**
     * The client with the carrier authentication applied. Logging in here is also what proves the credentials.
     */
    abstract protected function client(ShippingCarrier $carrier): PendingRequest;

    public function testConnection(ShippingCarrier $carrier): void
    {
        $this->credentials($carrier);
        $this->call(fn (): PendingRequest => $this->client($carrier));
    }

    /**
     * Credentials shared by every external driver, appended to the carrier-specific keys.
     *
     * @return list<array{key: string, type: string, required: bool, options?: list<string>}>
     */
    public static function commonFields(): array
    {
        return [
            ['key' => 'base_url', 'type' => 'url', 'required' => false],
            ['key' => 'service_code', 'type' => 'text', 'required' => false],
            ['key' => 'label_format', 'type' => 'select', 'required' => false, 'options' => self::LABEL_FORMATS],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    protected function credentials(ShippingCarrier $carrier): array
    {
        $credentials = (array) $carrier->credentials;

        foreach (static::definition()['fields'] as $field) {
            if ($field['required'] && empty($credentials[$field['key']])) {
                throw new StockRuleViolation("Carrier [{$carrier->code}] has no [{$field['key']}] in its credentials.");
            }
        }

        if (empty($credentials['sender']) || ! is_array($credentials['sender'])) {
            throw new StockRuleViolation("Carrier [{$carrier->code}] has no [sender] in its credentials.");
        }

        if (static::requiresContractNumber() && empty($carrier->contract_number)) {
            throw new StockRuleViolation("Carrier [{$carrier->code}] has no contract number, which {$this->brand()} needs as account.");
        }

        return $credentials;
    }

    /** Whether the contract number of the carrier is the account number of the API. */
    protected static function requiresContractNumber(): bool
    {
        return true;
    }

    protected function url(ShippingCarrier $carrier, string $path, ?string $fallbackBase = null): string
    {
        $base = (string) (((array) $carrier->credentials)['base_url'] ?? ($fallbackBase ?? $this->defaultBaseUrl()));

        // A stored base URL is checked again here: it may predate the validation, and only https is acceptable.
        if (! str_starts_with(strtolower($base), 'https://') || ! app(OutboundUrlGuard::class)->isPublicUrl($base)) {
            throw new CarrierException('The '.$this->brand().' base URL of carrier ['.$carrier->code.'] is not a public https address.');
        }

        return rtrim($base, '/').$path;
    }

    /**
     * Every call goes through the outbound guard: public addresses only, pinned, no redirects.
     */
    protected function http(): PendingRequest
    {
        return app(OutboundUrlGuard::class)->protect(
            Http::acceptJson()->timeout(self::TIMEOUT_SECONDS),
            fn (UnsafeOutboundUrlException $exception): CarrierException => new CarrierException('The '.$this->brand().' address is not a public address.'),
        );
    }

    /**
     * Runs a call and turns a network failure into a carrier failure.
     *
     * @template T
     *
     * @param  callable(): T  $call
     * @return T
     */
    protected function call(callable $call): mixed
    {
        try {
            return $call();
        } catch (ConnectionException) {
            throw new CarrierException($this->brand().' cannot be reached.');
        }
    }

    /**
     * OAuth2 client-credentials token, cached for its lifetime per carrier and credential set.
     *
     * @param  array<string, string>  $form
     */
    protected function oauthToken(ShippingCarrier $carrier, string $tokenUrl, array $form, bool $basicAuth): string
    {
        $key = 'carrier-token:'.$carrier->id.':'.md5($tokenUrl.json_encode($form));

        $cached = Cache::get($key);

        if (is_string($cached) && $cached !== '') {
            return $cached;
        }

        $request = $this->http()->asForm();
        $request = $basicAuth ? $request->withBasicAuth($form['client_id'], $form['client_secret']) : $request;
        $body = $basicAuth ? array_diff_key($form, ['client_id' => 1, 'client_secret' => 1]) : $form;

        $response = $this->call(fn (): Response => $request->post($tokenUrl, $body));
        $token = $response->json('access_token');

        if (! $response->successful() || ! is_string($token) || $token === '') {
            throw new CarrierException($this->brand().' refused the login of carrier ['.$carrier->code.'].');
        }

        Cache::put($key, $token, max(30, min(3000, (int) $response->json('expires_in', 300) - 60)));

        return $token;
    }

    /**
     * Throws the carrier failure for an unsuccessful answer.
     *
     * @param  list<string>  $reasonPaths  JSON paths that may hold the carrier explanation
     */
    protected function ensureSuccessful(Response $response, string $action, array $reasonPaths = ['message']): void
    {
        if (! $response->successful()) {
            throw new CarrierException($this->brand().' '.$action.' failed: '.$this->reasonOf($response, $reasonPaths));
        }
    }

    /**
     * A short, printable reason from the carrier answer: the remote text is reduced to letters, digits and simple
     * punctuation and cut, so a hostile or broken endpoint cannot echo arbitrary content through the API.
     *
     * @param  list<string>  $paths
     */
    protected function reasonOf(Response $response, array $paths = ['message']): string
    {
        $reason = null;

        foreach ($paths as $path) {
            $value = $response->json($path);

            if (is_scalar($value) && (string) $value !== '') {
                $reason = (string) $value;
                break;
            }
        }

        $reason = $reason === null ? '' : trim((string) preg_replace('/[^\p{L}\p{N} .,:;_\-()\/]+/u', ' ', $reason));

        return $reason === '' ? "HTTP {$response->status()}" : Str::limit((string) preg_replace('/\s+/', ' ', $reason), self::REASON_LENGTH, '...');
    }

    /**
     * @return array<string, string>
     */
    protected function sender(ShippingCarrier $carrier): array
    {
        return array_map(static fn (mixed $value): string => (string) $value, array_filter((array) ((array) $carrier->credentials)['sender'], static fn (mixed $value): bool => $value !== null && $value !== ''));
    }

    /**
     * The recipient of the shipment in the same keys as the sender (name, street, zip_code, city, country_code, phone, email).
     *
     * @return array<string, string>
     */
    protected function receiver(Shipment $shipment): array
    {
        /** @var array<string, mixed> $recipient */
        $recipient = (array) $shipment->recipient;

        return array_map(static fn (mixed $value): string => (string) $value, array_filter([
            'name' => $recipient['name'] ?? null,
            'street' => $recipient['address'] ?? null,
            'zip_code' => $recipient['postal_code'] ?? null,
            'city' => $recipient['city'] ?? null,
            'country_code' => isset($recipient['country']) ? strtoupper((string) $recipient['country']) : null,
            'phone' => $recipient['phone'] ?? null,
            'email' => $recipient['email'] ?? null,
        ], static fn (mixed $value): bool => $value !== null && $value !== ''));
    }

    /**
     * Customs data is not carried by the shipment: a parcel crossing a customs border is refused instead of booked wrong.
     *
     * @param  array<string, string>  $sender
     */
    protected function ensureNoCustoms(array $sender, Shipment $shipment): void
    {
        $from = strtoupper($sender['country_code'] ?? '');
        /** @var array<string, mixed> $recipient */
        $recipient = (array) $shipment->recipient;
        $to = strtoupper((string) ($recipient['country'] ?? ''));

        $sameTerritory = $from === $to
            || (in_array($from, self::EU, true) && in_array($to, self::EU, true))
            || (in_array($from, self::SWISS_TERRITORY, true) && in_array($to, self::SWISS_TERRITORY, true));

        if (! $sameTerritory) {
            throw new StockRuleViolation('This driver books shipments inside one customs territory only: customs data is not available.');
        }
    }

    protected function parcels(Shipment $shipment): int
    {
        return max(1, (int) $shipment->packages_count);
    }

    /** Weight of one parcel in kilograms, at least 0.1 kg because carriers refuse empty parcels. */
    protected function parcelWeightKg(Shipment $shipment): float
    {
        $total = (float) ($shipment->gross_weight_kg ?? 0);

        return max(0.1, round($total / $this->parcels($shipment), 3));
    }

    /**
     * The label format of this booking: the one asked for, else the one configured on the carrier, else the first the
     * carrier supports.
     */
    protected function labelFormat(ShippingCarrier $carrier, Shipment $shipment): string
    {
        $supported = static::definition()['capabilities']['label_formats'];
        $wanted = $shipment->requestedLabelFormat ?? ((array) $carrier->credentials)['label_format'] ?? null;

        if ($wanted !== null && ! in_array($wanted, $supported, true)) {
            throw new StockRuleViolation($this->brand()." cannot print labels as [{$wanted}]: use ".implode(', ', $supported).'.');
        }

        return $wanted ?? $supported[0];
    }

    protected function serviceCode(ShippingCarrier $carrier, Shipment $shipment, string $default): string
    {
        return (string) ($shipment->requestedServiceCode ?? ((array) $carrier->credentials)['service_code'] ?? $default);
    }

    /**
     * Builds the booking: pdf and png labels are kept as the base64 the carrier sent, zpl as plain text.
     */
    protected function booking(string $trackingNumber, string $format, string $encodedLabel, ?string $reference = null): CarrierBooking
    {
        if ($encodedLabel === '') {
            throw new CarrierException($this->brand().' answered without a label.');
        }

        $content = $format === 'zpl' ? (string) base64_decode($encodedLabel, true) : $encodedLabel;

        if ($content === '') {
            throw new CarrierException($this->brand().' answered with an unreadable label.');
        }

        return new CarrierBooking($trackingNumber, $format, $content, $reference);
    }

    /**
     * A booking whose label the application prints itself, for carriers that return the parcel numbers only.
     */
    protected function localZplBooking(ShippingCarrier $carrier, Shipment $shipment, string $trackingNumber, ?string $reference = null): CarrierBooking
    {
        return new CarrierBooking($trackingNumber, 'zpl', app(CarrierLabelZpl::class)->render($shipment, $carrier->name, $trackingNumber), $reference);
    }

    /**
     * The status of the application for a carrier description, matched on words in the four supported languages.
     */
    protected function statusFromText(string $text): ?string
    {
        $text = mb_strtolower($text);

        $keywords = [
            'returned' => ['return', 'reso', 'retour', 'rücksend', 'rueck', 'rimbors'],
            'failed' => ['exception', 'failed', 'undeliver', 'unsuccess', 'mancata', 'giacenza', 'assente', 'non distribuit', 'échec', 'echec', 'nicht zugestellt', 'zustellversuch', 'refused', 'rifiut'],
            'delivered' => ['delivered', 'consegnat', 'consegna effettuata', 'livré', 'livre ', 'zugestellt', 'ausgeliefert', 'distribuit'],
            'out_for_delivery' => ['out for delivery', 'in consegna', 'en cours de livraison', 'in zustellung', 'zustellung', 'with delivery courier', 'on vehicle'],
            'picked_up' => ['picked up', 'pickup', 'collected', 'ritirat', 'preso in carico', 'enlevé', 'enleve', 'abgeholt', 'eingeliefert', 'received from'],
            'in_transit' => ['transit', 'arrived', 'departed', 'partit', 'arrivat', 'smistament', 'hub', 'depot', 'deposito', 'sortier', 'unterwegs', 'en route', 'acheminement', 'processed', 'transito'],
        ];

        foreach ($keywords as $status => $needles) {
            foreach ($needles as $needle) {
                if (str_contains($text, $needle)) {
                    return $status;
                }
            }
        }

        return null;
    }

    /**
     * Date and time of a carrier event as UTC ISO 8601; times without offset are Swiss local time.
     */
    protected function utc(string $dateTime): string
    {
        return CarbonImmutable::parse($dateTime, 'Europe/Zurich')->utc()->toIso8601String();
    }

    protected function cut(string $value, int $length = self::LINE_LENGTH): string
    {
        return mb_substr(trim($value), 0, $length);
    }
}
