<?php

declare(strict_types=1);

namespace Modules\Intrastat\Transmission;

use App\Exceptions\UnsafeOutboundUrlException;
use App\Services\Security\OutboundUrlGuard;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\RequestException;
use Illuminate\Support\Facades\Http;
use Modules\Intrastat\Transmission\Contracts\IntrastatTransmissionChannel;
use Modules\Intrastat\Transmission\Exceptions\IntrastatTransmissionException;

/**
 * Delivers the file with an HTTPS POST to the endpoint of the customs telematic service configured in
 * `intrastat.transmission.adm.https` (bearer, basic or mutual TLS). The endpoint, the authentication scheme and where the
 * protocol sits in the answer are an integration profile to confirm with the ADM service contract of the sender; the
 * outbound address goes through the SSRF guard and must be https.
 */
final readonly class AdmHttpsTransmissionChannel implements IntrastatTransmissionChannel
{
    public function __construct(private OutboundUrlGuard $guard) {}

    public function name(): string
    {
        return 'adm_https';
    }

    public function transmit(string $fileName, string $content): TransmissionReceipt
    {
        /** @var array<string, mixed> $config */
        $config = (array) config('intrastat.transmission.adm.https');
        $url = (string) ($config['url'] ?? '');

        if ($url === '') {
            throw new IntrastatTransmissionException('The ADM https endpoint is not configured (INTRASTAT_ADM_URL).');
        }

        try {
            $this->guard->inspectUrl($url, ['https']);
        } catch (UnsafeOutboundUrlException) {
            throw new IntrastatTransmissionException('The ADM endpoint is not an allowed https address.');
        }

        $request = Http::timeout((int) config('intrastat.transmission.adm.timeout', 30))
            ->withBody($content, 'text/plain; charset=US-ASCII')
            ->withHeaders(['X-File-Name' => $fileName])
            ->acceptJson();

        $request = match ($config['auth'] ?? 'none') {
            'bearer' => $request->withToken((string) ($config['token'] ?? '')),
            'basic' => $request->withBasicAuth((string) ($config['username'] ?? ''), (string) ($config['password'] ?? '')),
            default => $request,
        };

        if (! empty($config['client_certificate'])) {
            $request = $request->withOptions(['cert' => (string) $config['client_certificate'], 'ssl_key' => (string) ($config['client_key'] ?? '')]);
        }

        try {
            $response = $this->guard->protect($request)->post($url)->throw();
        } catch (ConnectionException|UnsafeOutboundUrlException $exception) {
            throw new IntrastatTransmissionException('The ADM service could not be reached.', 0, $exception);
        } catch (RequestException $exception) {
            throw new IntrastatTransmissionException('The ADM service refused the file (HTTP '.$exception->response->status().').', 0, $exception);
        }

        $protocol = $this->protocol($response->body(), $response->json(), $config);

        if ($protocol === null) {
            throw new IntrastatTransmissionException('The ADM service answered without a protocol: the delivery is not confirmed.');
        }

        return new TransmissionReceipt($this->name(), $protocol, 'Accepted by the ADM service (HTTP '.$response->status().').');
    }

    /**
     * @param  array<string, mixed>  $config
     */
    private function protocol(string $body, mixed $json, array $config): ?string
    {
        $found = null;

        if (! empty($config['protocol_regex'])) {
            $found = @preg_match((string) $config['protocol_regex'], $body, $matches) === 1 ? ($matches[1] ?? $matches[0]) : null;
        } elseif (is_array($json)) {
            $found = $json[(string) ($config['protocol_json_key'] ?? 'protocol')] ?? null;
        }

        $found = is_scalar($found) ? trim((string) $found) : '';

        return $found !== '' && strlen($found) <= 30 ? $found : null;
    }
}
