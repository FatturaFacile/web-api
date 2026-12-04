<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services\Validation;

use DOMDocument;
use DOMXPath;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureTrustAnchor;
use Modules\ElectronicSignature\Models\SignatureTrustListSync;

/**
 * The trust anchors the validator checks signer certificates against: the qualified and non-qualified trust services of the
 * EU List of Trusted Lists (the member state lists it points at) and of the Swiss ZertES trusted list (ETSI TS 119 612 XML).
 * The synchronisation replaces the anchors of a source in one transaction and keeps the previous ones when it fails.
 */
final class TrustListService
{
    /** Service statuses that mean the service is currently listed as active. */
    private const array ActiveStatuses = ['granted', 'recognisedatnationallevel', 'accredited', 'setbynationallaw'];

    public function __construct(private readonly CmsInspector $cms) {}

    /**
     * Downloads a trusted list and stores its anchors; a failure is recorded and returned, never thrown.
     *
     * @throws SignatureException `trust_list_source_unknown`, `trust_list_not_configured`
     */
    public function sync(string $source): SignatureTrustListSync
    {
        if (! in_array($source, SignatureTrustAnchor::Sources, true)) {
            throw new SignatureException('trust_list_source_unknown', 422);
        }

        $url = (string) config('electronic_signature.trust_lists.'.$source.'.url');

        if ($url === '') {
            throw new SignatureException('trust_list_not_configured', 422);
        }

        $startedAt = now();

        try {
            $anchors = $source === SignatureTrustAnchor::EuLotl ? $this->fromLotl($url) : $this->parseTsl($this->download($url), null);

            if ($anchors === []) {
                throw new SignatureException('trust_list_empty', 502);
            }

            DB::transaction(function () use ($source, $anchors, $startedAt): void {
                foreach ($anchors as $anchor) {
                    SignatureTrustAnchor::query()->updateOrCreate(
                        ['source' => $source, 'fingerprint_sha256' => $anchor['fingerprint_sha256']],
                        $anchor + ['source' => $source, 'synced_at' => $startedAt],
                    );
                }

                SignatureTrustAnchor::query()->where('source', $source)->where('synced_at', '<', $startedAt)->delete();
            });

            return SignatureTrustListSync::query()->create(['source' => $source, 'status' => 'ok', 'anchors_count' => count($anchors), 'synced_at' => $startedAt]);
        } catch (SignatureException $exception) {
            return SignatureTrustListSync::query()->create(['source' => $source, 'status' => 'failed', 'error' => $exception->errorCode(), 'synced_at' => $startedAt]);
        }
    }

    /**
     * The state of each source: how many anchors are stored and when the last successful synchronisation ran.
     *
     * @return list<array{source: string, anchors_count: int, synced_at: string|null}>
     */
    public function status(): array
    {
        $status = [];

        foreach (SignatureTrustAnchor::Sources as $source) {
            $last = SignatureTrustListSync::query()->where('source', $source)->where('status', 'ok')->orderByDesc('synced_at')->first();

            $status[] = [
                'source' => $source,
                'anchors_count' => SignatureTrustAnchor::query()->where('source', $source)->count(),
                'synced_at' => $last?->synced_at->toIso8601String(),
            ];
        }

        return $status;
    }

    /**
     * Whether any anchor is stored at all (an empty store explains why no chain can be trusted).
     */
    public function hasAnchors(): bool
    {
        return SignatureTrustAnchor::query()->exists();
    }

    /**
     * The trusted lists a certificate chain leads to: the chain is trusted when one of its certificates is a listed anchor
     * or was issued by one (the signature of the certificate under the anchor key is verified).
     *
     * @param  list<string>  $chainPem  the certificates of the signature, in any order
     * @return array<string, array{qualified: bool, service_name: string|null}> source => anchor
     */
    public function matches(array $chainPem): array
    {
        $found = [];

        foreach ($chainPem as $pem) {
            $details = $this->cms->describe($pem);

            if ($details === null) {
                continue;
            }

            $fingerprint = hash('sha256', $this->cms->certificateDer($pem));

            foreach (SignatureTrustAnchor::query()->where('fingerprint_sha256', $fingerprint)->get() as $anchor) {
                $found[$anchor->source] ??= ['qualified' => $anchor->qualified, 'service_name' => $anchor->service_name];
            }

            $candidates = SignatureTrustAnchor::query()
                ->where(static function ($query) use ($details): void {
                    $query->where('subject_dn', $details['issuer_dn']);

                    if ($details['authority_key_id'] !== null) {
                        $query->orWhere('subject_key_id', $details['authority_key_id']);
                    }
                })
                ->get();

            foreach ($candidates as $anchor) {
                if (openssl_x509_verify($pem, $anchor->certificate_pem) === 1) {
                    $found[$anchor->source] ??= ['qualified' => $anchor->qualified, 'service_name' => $anchor->service_name];
                }
            }
        }

        return $found;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function fromLotl(string $url): array
    {
        $document = $this->load($this->download($url));
        $xpath = new DOMXPath($document);
        $anchors = [];
        $loaded = 0;
        $limit = (int) config('electronic_signature.trust_lists.eu_lotl.max_member_lists', 40);

        foreach ($xpath->query("//*[local-name()='OtherTSLPointer']") ?: [] as $pointer) {
            $location = trim((string) $xpath->evaluate("string(*[local-name()='TSLLocation'])", $pointer));
            $country = strtoupper(trim((string) $xpath->evaluate("string(.//*[local-name()='SchemeTerritory'])", $pointer)));
            $mime = (string) $xpath->evaluate("string(.//*[local-name()='MimeType'])", $pointer);

            if ($location === '' || ! str_starts_with($location, 'https://') || ($mime !== '' && ! str_contains($mime, 'xml')) || $loaded >= $limit) {
                continue;
            }

            try {
                $anchors = array_merge($anchors, $this->parseTsl($this->download($location), $country === '' ? null : $country));
                $loaded++;
            } catch (SignatureException) {
                // A member state list that is down must not block the others; a run that loads none ends up empty and fails.
                continue;
            }
        }

        return $anchors;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function parseTsl(string $xml, ?string $country): array
    {
        $document = $this->load($xml);
        $xpath = new DOMXPath($document);
        $territory = strtoupper(trim((string) $xpath->evaluate("string(//*[local-name()='SchemeInformation']/*[local-name()='SchemeTerritory'])")));
        $country ??= $territory === '' ? null : $territory;
        $anchors = [];

        foreach ($xpath->query("//*[local-name()='TSPService']/*[local-name()='ServiceInformation']") ?: [] as $service) {
            $type = trim((string) $xpath->evaluate("string(*[local-name()='ServiceTypeIdentifier'])", $service));
            $status = strtolower(basename(trim((string) $xpath->evaluate("string(*[local-name()='ServiceStatus'])", $service))));
            $name = trim((string) $xpath->evaluate("string(*[local-name()='ServiceName']/*[local-name()='Name'][1])", $service));

            if (! in_array($status, self::ActiveStatuses, true)) {
                continue;
            }

            $qualified = str_ends_with($type, '/CA/QC') || str_ends_with($type, '/TSA/QTST') || str_ends_with($type, '/QESValidation/Q');

            foreach ($xpath->query(".//*[local-name()='X509Certificate']", $service) ?: [] as $node) {
                $der = base64_decode(preg_replace('/\s+/', '', (string) $node->textContent) ?? '', true);

                if (! is_string($der) || $der === '') {
                    continue;
                }

                $pem = "-----BEGIN CERTIFICATE-----\n".chunk_split(base64_encode($der), 64, "\n")."-----END CERTIFICATE-----\n";
                $details = $this->cms->describe($pem);

                if ($details === null) {
                    continue;
                }

                $anchors[] = [
                    'country' => $country,
                    'service_name' => $name === '' ? null : mb_substr($name, 0, 300),
                    'service_type' => $type === '' ? null : mb_substr($type, 0, 200),
                    'qualified' => $qualified,
                    'subject_dn' => $details['subject_dn'],
                    'subject_key_id' => $details['subject_key_id'],
                    'fingerprint_sha256' => hash('sha256', $der),
                    'certificate_pem' => $pem,
                    'valid_from' => $details['valid_from'],
                    'valid_to' => $details['valid_to'],
                ];
            }
        }

        return $anchors;
    }

    /**
     * @throws SignatureException
     */
    private function download(string $url): string
    {
        try {
            $response = Http::timeout((int) config('electronic_signature.trust_lists.timeout', 60))->retry(2, 500, throw: false)->get($url);
        } catch (ConnectionException) {
            throw new SignatureException('trust_list_unreachable', 502);
        }

        if (! $response->successful() || strlen($response->body()) > (int) config('electronic_signature.trust_lists.max_bytes', 64 * 1024 * 1024)) {
            throw new SignatureException('trust_list_unreachable', 502);
        }

        return $response->body();
    }

    /**
     * @throws SignatureException
     */
    private function load(string $xml): DOMDocument
    {
        $document = new DOMDocument;
        $previous = libxml_use_internal_errors(true);

        try {
            // No network access and no entity substitution: the lists are untrusted input.
            $loaded = $document->loadXML($xml, LIBXML_NONET | LIBXML_NOBLANKS);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }

        if (! $loaded) {
            throw new SignatureException('trust_list_invalid', 502);
        }

        return $document;
    }
}
