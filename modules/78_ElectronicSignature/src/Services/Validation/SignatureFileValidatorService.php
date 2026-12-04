<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services\Validation;

use Modules\ElectronicSignature\Models\SignatureTrustAnchor;
use Modules\ElectronicSignature\Services\PdfSignatureService;

/**
 * The cryptographic validator for signed files received from third parties: PAdES (`.pdf`), CAdES (`.p7m`) and XAdES
 * (`.xml`). For every signature it checks the integrity (the bytes the signature covers), the certificate validity at the time
 * of signing, the chain against the EU List of Trusted Lists and the Swiss ZertES trusted list, the qualified-certificate
 * statements of ETSI EN 319 412-5 and the RFC 3161 time stamps, and answers with a structured report.
 *
 * Levels: a signature is detected as FEQ when its certificate carries the qualified statements and leads to a trusted list
 * service granted for qualified certificates; FEA when the certificate leads to a listed trust service; FES otherwise (the
 * bytes are intact but nobody listed vouches for the certificate).
 */
final class SignatureFileValidatorService
{
    private const array LevelRank = ['FES' => 1, 'FEA' => 2, 'FEQ' => 3];

    public function __construct(
        private readonly PdfSignatureService $pdf,
        private readonly CmsInspector $cms,
        private readonly TimestampVerifier $timestamps,
        private readonly XadesVerifier $xades,
        private readonly TrustListService $trust,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function validate(string $bytes, string $fileName): array
    {
        $format = $this->detectFormat($bytes);
        $raw = match ($format) {
            'PAdES' => $this->pades($bytes),
            'CAdES' => $this->cades($bytes),
            'XAdES' => $this->xadesSignatures($bytes),
            default => ['signers' => [], 'integrity' => false, 'timestamps' => [], 'partial' => false, 'unreadable' => false, 'detached' => false],
        };

        $signers = array_map(fn (array $signer): array => $this->describeSigner($signer, $raw['timestamps']), $raw['signers']);
        $warnings = $this->warnings($format, $signers, $raw);
        $integrity = $signers !== [] && $raw['integrity'];
        $now = now();

        $expired = false;

        foreach ($signers as $signer) {
            $expired = $expired || $signer['certificate_state'] !== 'valid';
        }

        $timestampValid = $raw['timestamps'] === [] ? null : ! in_array(false, array_column($raw['timestamps'], 'valid'), true);
        $level = $this->weakestLevel($signers);

        return [
            'file_name' => $fileName,
            'file_sha256' => hash('sha256', $bytes),
            'is_valid' => $integrity && ! $expired && ! $raw['unreadable'],
            'signature_format' => $format,
            'signature_level_detected' => $level,
            'integrity_intact' => $integrity,
            'timestamp_valid' => $timestampValid,
            'jurisdiction_compliance' => [
                'eidas' => $signers !== [] && ! in_array(false, array_map(static fn (array $signer): bool => in_array(SignatureTrustAnchor::EuLotl, $signer['trust_sources'], true), $signers), true),
                'zertes' => $signers !== [] && ! in_array(false, array_map(static fn (array $signer): bool => in_array(SignatureTrustAnchor::ZertesTsl, $signer['trust_sources'], true), $signers), true),
            ],
            'signers' => array_map(static function (array $signer): array {
                unset($signer['certificate_state']);

                return $signer;
            }, $signers),
            'warnings' => $warnings,
            'validated_at' => $now->toIso8601String(),
        ];
    }

    private function detectFormat(string $bytes): string
    {
        if (str_starts_with($bytes, '%PDF')) {
            return 'PAdES';
        }

        $head = ltrim(substr($bytes, 0, 200), "\xEF\xBB\xBF \t\r\n");

        if (str_starts_with($head, '<?xml') || str_starts_with($head, '<')) {
            return 'XAdES';
        }

        return $this->cms->toDer($bytes) !== null ? 'CAdES' : 'unknown';
    }

    /**
     * @return array{signers: list<array<string, mixed>>, integrity: bool, timestamps: list<array{valid: bool, time: string|null, authority: string|null}>, partial: bool, unreadable: bool, detached: bool}
     */
    private function pades(string $pdf): array
    {
        $signers = [];
        $stamps = [];
        $integrity = true;
        $unreadable = false;
        $partial = false;

        foreach ($this->pdf->signatureContainers($pdf) as $container) {
            if ($container['cms'] === '') {
                $unreadable = true;
                $integrity = false;

                continue;
            }

            if ($container['sub_filter'] === 'ETSI.RFC3161') {
                $stamps[] = $this->timestamps->verify($container['cms'], $container['content']);

                continue;
            }

            $intact = $this->cms->signatureIntact($container['cms'], $container['content']);
            $integrity = $integrity && $intact;
            $partial = $partial || ! $container['covers_whole_document'];
            $info = $this->cms->signerInfos($container['cms'])[0] ?? null;
            $signerStamps = $this->signatureStamps($info);
            $stamps = array_merge($stamps, $signerStamps);

            foreach ($this->cms->leaves($this->cms->certificates($container['cms'])) as $leaf) {
                $signers[] = [
                    'leaf' => $leaf,
                    'chain' => $this->cms->certificates($container['cms']),
                    'signing_time' => $info['signing_time'] ?? $container['signing_time'],
                    'timestamps' => $signerStamps,
                    'intact' => $intact,
                ];
            }
        }

        return ['signers' => $signers, 'integrity' => $integrity, 'timestamps' => $stamps, 'partial' => $partial, 'unreadable' => $unreadable, 'detached' => false];
    }

    /**
     * @return array{signers: list<array<string, mixed>>, integrity: bool, timestamps: list<array{valid: bool, time: string|null, authority: string|null}>, partial: bool, unreadable: bool, detached: bool}
     */
    private function cades(string $bytes): array
    {
        $der = (string) $this->cms->toDer($bytes);
        $content = $this->cms->content($der);
        $detached = $content === null;
        $intact = ! $detached && $this->cms->signatureIntact($der, null);
        $infos = $this->cms->signerInfos($der);
        $chain = $this->cms->certificates($der);
        $signers = [];
        $stamps = [];

        foreach ($this->cms->leaves($chain) as $index => $leaf) {
            $info = $infos[$index] ?? $infos[0] ?? null;
            $signerStamps = $this->signatureStamps($info);
            $stamps = array_merge($stamps, $signerStamps);
            $signers[] = ['leaf' => $leaf, 'chain' => $chain, 'signing_time' => $info['signing_time'] ?? null, 'timestamps' => $signerStamps, 'intact' => $intact];
        }

        return ['signers' => $signers, 'integrity' => $intact, 'timestamps' => $stamps, 'partial' => false, 'unreadable' => $chain === [], 'detached' => $detached];
    }

    /**
     * @return array{signers: list<array<string, mixed>>, integrity: bool, timestamps: list<array{valid: bool, time: string|null, authority: string|null}>, partial: bool, unreadable: bool, detached: bool}
     */
    private function xadesSignatures(string $xml): array
    {
        $signers = [];
        $stamps = [];
        $integrity = true;
        $unreadable = false;

        foreach ($this->xades->inspect($xml) as $signature) {
            $unreadable = $unreadable || ! $signature['readable'];
            $integrity = $integrity && $signature['intact'];
            $signerStamps = array_map(fn (array $stamp): array => $this->timestamps->verify($stamp['token'], $stamp['covered']), $signature['timestamps']);
            $stamps = array_merge($stamps, $signerStamps);
            $leaf = $this->cms->leaf($signature['certificates']);

            if ($leaf !== null) {
                $signers[] = ['leaf' => $leaf, 'chain' => $signature['certificates'], 'signing_time' => $signature['signing_time'], 'timestamps' => $signerStamps, 'intact' => $signature['intact']];
            }
        }

        return ['signers' => $signers, 'integrity' => $integrity && $signers !== [], 'timestamps' => $stamps, 'partial' => false, 'unreadable' => $unreadable, 'detached' => false];
    }

    /**
     * @param  array{signature: string, signing_time: string|null, timestamp_tokens: list<string>}|null  $info
     * @return list<array{valid: bool, time: string|null, authority: string|null}>
     */
    private function signatureStamps(?array $info): array
    {
        if ($info === null) {
            return [];
        }

        return array_map(fn (string $token): array => $this->timestamps->verify($token, $info['signature']), $info['timestamp_tokens']);
    }

    /**
     * @param  array<string, mixed>  $signer
     * @param  list<array{valid: bool, time: string|null, authority: string|null}>  $allTimestamps
     * @return array<string, mixed>
     */
    private function describeSigner(array $signer, array $allTimestamps): array
    {
        /** @var string $leaf */
        $leaf = $signer['leaf'];
        /** @var list<string> $chain */
        $chain = $signer['chain'];
        $details = $this->cms->describe($leaf) ?? ['subject_dn' => '', 'issuer_dn' => '', 'serial_number' => '', 'valid_from' => null, 'valid_to' => null, 'key_usage' => []];
        $statements = $this->cms->qualifiedStatements($leaf);
        $qualified = $this->cms->isQualified($statements);
        $matches = $this->trust->matches($chain);
        $sources = array_keys($matches);
        $qualifiedAnchor = in_array(true, array_column($matches, 'qualified'), true);

        // The time the certificate has to be valid at: the time stamp when there is one (it is not claimed by the signer), else the claimed signing time, else now.
        $stampTime = null;

        foreach ((array) $signer['timestamps'] as $stamp) {
            $stampTime ??= $stamp['time'] ?? null;
        }

        $reference = $stampTime ?? ($signer['signing_time'] !== null ? (string) $signer['signing_time'] : null);
        $at = $reference !== null ? strtotime($reference) : false;
        $at = $at === false ? time() : $at;
        $from = $details['valid_from'] === null ? null : strtotime($details['valid_from']);
        $to = $details['valid_to'] === null ? null : strtotime($details['valid_to']);
        $state = $from !== null && $from !== false && $at < $from ? 'not_yet_valid' : ($to !== null && $to !== false && $at > $to ? 'expired' : 'valid');

        $level = match (true) {
            ! $signer['intact'] => 'FES',
            $qualified && $qualifiedAnchor => 'FEQ',
            $matches !== [] => 'FEA',
            default => 'FES',
        };

        $trustSource = in_array(SignatureTrustAnchor::EuLotl, $sources, true) ? SignatureTrustAnchor::EuLotl : ($sources[0] ?? null);

        return [
            'subject_dn' => $details['subject_dn'],
            'serial_number' => $details['serial_number'],
            'issuer_dn' => $details['issuer_dn'],
            'valid_from' => $details['valid_from'],
            'valid_to' => $details['valid_to'],
            'key_usage' => $details['key_usage'],
            'qualified' => $qualified,
            'qc_statements' => $statements,
            'trust_anchor_match' => $trustSource,
            'trust_sources' => $sources,
            'signing_time' => $signer['signing_time'],
            'level' => $level,
            'chain' => array_values(array_filter(array_map(function (string $pem): ?array {
                $item = $this->cms->describe($pem);

                return $item === null ? null : ['subject_dn' => $item['subject_dn'], 'issuer_dn' => $item['issuer_dn'], 'serial_number' => $item['serial_number']];
            }, $this->orderedChain($leaf, $chain)))),
            'certificate_state' => $state,
            'has_timestamp' => $allTimestamps !== [] && (array) $signer['timestamps'] !== [],
        ];
    }

    /**
     * The chain from the signer certificate up through the issuers that are in the container.
     *
     * @param  list<string>  $chain
     * @return list<string>
     */
    private function orderedChain(string $leaf, array $chain): array
    {
        $ordered = [$leaf];
        $current = $this->cms->describe($leaf);

        for ($depth = 0; $current !== null && $depth < 8; $depth++) {
            $next = null;

            foreach ($chain as $pem) {
                $candidate = $this->cms->describe($pem);

                if ($candidate !== null && ! in_array($pem, $ordered, true) && $candidate['subject_dn'] === $current['issuer_dn']) {
                    $next = $pem;
                    $current = $candidate;
                    break;
                }
            }

            if ($next === null) {
                break;
            }

            $ordered[] = $next;
        }

        return $ordered;
    }

    /**
     * @param  list<array<string, mixed>>  $signers
     */
    private function weakestLevel(array $signers): ?string
    {
        if ($signers === []) {
            return null;
        }

        $lowest = 'FEQ';

        foreach ($signers as $signer) {
            if (self::LevelRank[(string) $signer['level']] < self::LevelRank[$lowest]) {
                $lowest = (string) $signer['level'];
            }
        }

        return $lowest;
    }

    /**
     * @param  list<array<string, mixed>>  $signers
     * @param  array<string, mixed>  $raw
     * @return list<string>
     */
    private function warnings(string $format, array $signers, array $raw): array
    {
        $warnings = [];

        if ($format === 'unknown') {
            return ['unsupported_format'];
        }

        if ($signers === []) {
            $warnings[] = $raw['unreadable'] ? 'unreadable_signature' : 'no_signature_found';
        }

        if ($raw['unreadable'] && $signers !== []) {
            $warnings[] = 'unreadable_signature';
        }

        if ($raw['detached']) {
            $warnings[] = 'unsupported_format';
        }

        if ($signers !== [] && ! $raw['integrity'] && ! $raw['detached']) {
            $warnings[] = 'integrity_broken';
        }

        if ($raw['partial']) {
            $warnings[] = 'partial_coverage';
        }

        foreach ($signers as $signer) {
            if ($signer['certificate_state'] === 'expired') {
                $warnings[] = 'certificate_expired';
            }

            if ($signer['certificate_state'] === 'not_yet_valid') {
                $warnings[] = 'certificate_not_yet_valid';
            }

            if ($signer['trust_sources'] === []) {
                $warnings[] = $this->trust->hasAnchors() ? 'no_trust_anchor' : 'trust_list_empty';
            }

            if (! $signer['qualified']) {
                $warnings[] = 'not_qualified';
            }

            if (! $signer['has_timestamp'] && $raw['timestamps'] === []) {
                $warnings[] = 'no_timestamp';
            }
        }

        return array_values(array_unique($warnings));
    }
}
