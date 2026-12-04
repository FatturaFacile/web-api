<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services\Validation;

/**
 * Reads CMS / PKCS#7 containers (CAdES `.p7m` / `.p7s`, the signature of a PAdES field, an RFC 3161 time stamp token) and
 * X.509 certificates: the certificates they carry, the signer attributes, the qualified-certificate statements of
 * ETSI EN 319 412-5, and the time stamps embedded as unsigned attributes. Cryptographic checks use OpenSSL; the structure is
 * read with {@see DerReader}.
 */
final class CmsInspector
{
    public const string OidSigningTime = '1.2.840.113549.1.9.5';

    public const string OidSignatureTimestamp = '1.2.840.113549.1.9.16.2.14';

    /** Qualified-certificate statement identifiers (ETSI EN 319 412-5) and certificate policies that mark a qualified certificate. */
    private const array QcOids = [
        '0.4.0.1862.1.1' => 'QcCompliance',
        '0.4.0.1862.1.3' => 'QcRetentionPeriod',
        '0.4.0.1862.1.4' => 'QcSSCD',
        '0.4.0.1862.1.5' => 'QcPDS',
        '0.4.0.1862.1.6' => 'QcType',
        '0.4.0.194112.1.2' => 'QCP-n-qscd',
        '0.4.0.194112.1.3' => 'QCP-l-qscd',
        '0.4.0.194112.1.0' => 'QCP-n',
        '0.4.0.194112.1.1' => 'QCP-l',
    ];

    /**
     * The DER of a CMS container given as DER, PEM or bare base64 (the forms `.p7m` files come in).
     */
    public function toDer(string $bytes): ?string
    {
        if ($bytes === '') {
            return null;
        }

        if ($bytes[0] === "\x30" && DerReader::read($bytes) !== null) {
            return $bytes;
        }

        $base64 = preg_replace('/-----[A-Z0-9 ]+-----|\s+/', '', $bytes) ?? '';
        $decoded = base64_decode($base64, true);

        return is_string($decoded) && $decoded !== '' && $decoded[0] === "\x30" && DerReader::read($decoded) !== null ? $decoded : null;
    }

    /**
     * Every certificate a CMS container carries, as PEM.
     *
     * @return list<string>
     */
    public function certificates(string $cmsDer): array
    {
        $pem = "-----BEGIN PKCS7-----\n".chunk_split(base64_encode($cmsDer), 64, "\n")."-----END PKCS7-----\n";
        $certificates = [];

        if (! @openssl_pkcs7_read($pem, $certificates) || ! is_array($certificates)) {
            return [];
        }

        return array_values(array_filter($certificates, 'is_string'));
    }

    /**
     * The end-entity certificates of a set: the ones that no other certificate of the set was issued by (one per signer).
     *
     * @param  list<string>  $pemCertificates
     * @return list<string>
     */
    public function leaves(array $pemCertificates): array
    {
        $described = [];

        foreach ($pemCertificates as $pem) {
            $details = $this->describe($pem);

            if ($details !== null) {
                $described[$pem] = $details;
            }
        }

        $leaves = [];

        foreach ($described as $pem => $details) {
            $issuesAnother = false;

            foreach ($described as $other => $otherDetails) {
                if ($other !== $pem && $otherDetails['issuer_dn'] === $details['subject_dn']) {
                    $issuesAnother = true;
                    break;
                }
            }

            if (! $issuesAnother && ! $details['is_ca']) {
                $leaves[] = (string) $pem;
            }
        }

        return $leaves === [] && $described !== [] ? [(string) array_key_first($described)] : $leaves;
    }

    /**
     * The first end-entity certificate of a set.
     *
     * @param  list<string>  $pemCertificates
     */
    public function leaf(array $pemCertificates): ?string
    {
        return $this->leaves($pemCertificates)[0] ?? null;
    }

    /**
     * The qualified-certificate indicators found in a certificate: QcCompliance, QcSSCD, QcType and the qualified policies.
     *
     * @return list<string> OIDs in dotted form
     */
    public function qualifiedStatements(string $pemCertificate): array
    {
        $der = $this->certificateDer($pemCertificate);
        $found = [];

        foreach (array_keys(self::QcOids) as $oid) {
            if (str_contains($der, $this->encodedOid($oid))) {
                $found[] = $oid;
            }
        }

        return $found;
    }

    /**
     * Whether the certificate carries the QcCompliance statement (or a qualified policy), the marker of a qualified certificate.
     *
     * @param  list<string>  $statements
     */
    public function isQualified(array $statements): bool
    {
        return array_intersect($statements, ['0.4.0.1862.1.1', '0.4.0.194112.1.2', '0.4.0.194112.1.3', '0.4.0.194112.1.0', '0.4.0.194112.1.1']) !== [];
    }

    /**
     * @param  list<string>  $statements
     */
    public function onQscd(array $statements): bool
    {
        return array_intersect($statements, ['0.4.0.1862.1.4', '0.4.0.194112.1.2', '0.4.0.194112.1.3']) !== [];
    }

    /**
     * What the platform shows about a certificate.
     *
     * @return array{subject_dn: string, issuer_dn: string, serial_number: string, valid_from: string|null, valid_to: string|null, key_usage: list<string>, subject_key_id: string|null, authority_key_id: string|null, is_ca: bool}|null
     */
    public function describe(string $pemCertificate): ?array
    {
        $parsed = openssl_x509_parse($pemCertificate);

        if (! is_array($parsed)) {
            return null;
        }

        $extensions = (array) ($parsed['extensions'] ?? []);
        $usage = array_values(array_filter(array_map('trim', explode(',', (string) ($extensions['keyUsage'] ?? ''))), static fn (string $item): bool => $item !== ''));

        return [
            'subject_dn' => $this->distinguishedName((array) ($parsed['subject'] ?? [])),
            'issuer_dn' => $this->distinguishedName((array) ($parsed['issuer'] ?? [])),
            'serial_number' => strtoupper((string) ($parsed['serialNumberHex'] ?? $parsed['serialNumber'] ?? '')),
            'valid_from' => isset($parsed['validFrom_time_t']) ? gmdate('c', (int) $parsed['validFrom_time_t']) : null,
            'valid_to' => isset($parsed['validTo_time_t']) ? gmdate('c', (int) $parsed['validTo_time_t']) : null,
            'key_usage' => $usage,
            'subject_key_id' => isset($extensions['subjectKeyIdentifier']) ? strtoupper(str_replace(':', '', trim((string) $extensions['subjectKeyIdentifier']))) : null,
            'authority_key_id' => isset($extensions['authorityKeyIdentifier']) && preg_match('/keyid:([0-9A-Fa-f:]+)/', (string) $extensions['authorityKeyIdentifier'], $match) === 1 ? strtoupper(str_replace(':', '', $match[1])) : null,
            'is_ca' => str_contains((string) ($extensions['basicConstraints'] ?? ''), 'CA:TRUE'),
        ];
    }

    /**
     * The SignerInfos of a SignedData: the signature bytes, the claimed signing time and the time stamp tokens of the
     * signature (unsigned attribute `id-aa-signatureTimeStampToken`).
     *
     * @return list<array{signature: string, signing_time: string|null, timestamp_tokens: list<string>}>
     */
    public function signerInfos(string $cmsDer): array
    {
        $signedData = $this->signedData($cmsDer);

        if ($signedData === null) {
            return [];
        }

        $children = DerReader::children($cmsDer, $signedData);
        $signerInfos = end($children);

        if ($signerInfos === false || $signerInfos['tag'] !== 0x31) {
            return [];
        }

        $result = [];

        foreach (DerReader::children($cmsDer, $signerInfos) as $info) {
            $signature = '';
            $signingTime = null;
            $tokens = [];

            foreach (DerReader::children($cmsDer, $info) as $field) {
                if ($field['tag'] === 0x04) {
                    $signature = DerReader::content($cmsDer, $field);
                } elseif ($field['tag'] === 0xA0) {
                    $signingTime = $this->attributeTime($cmsDer, $field);
                } elseif ($field['tag'] === 0xA1) {
                    $tokens = $this->attributeValues($cmsDer, $field, self::OidSignatureTimestamp);
                }
            }

            $result[] = ['signature' => $signature, 'signing_time' => $signingTime, 'timestamp_tokens' => $tokens];
        }

        return $result;
    }

    /**
     * The embedded content of an enveloping signature (the document inside a `.p7m`), null when the signature is detached.
     */
    public function content(string $cmsDer): ?string
    {
        $signedData = $this->signedData($cmsDer);

        if ($signedData === null) {
            return null;
        }

        $encapsulated = DerReader::children($cmsDer, $signedData)[2] ?? null;

        if ($encapsulated === null) {
            return null;
        }

        $wrapper = DerReader::children($cmsDer, $encapsulated)[1] ?? null;
        $octets = $wrapper === null ? null : (DerReader::children($cmsDer, $wrapper)[0] ?? null);

        if ($octets === null) {
            return null;
        }

        if (($octets['tag'] & 0x20) === 0) {
            return DerReader::content($cmsDer, $octets);
        }

        // BER constructed octet string: concatenate the segments.
        $content = '';

        foreach (DerReader::children($cmsDer, $octets) as $segment) {
            $content .= DerReader::content($cmsDer, $segment);
        }

        return $content;
    }

    /**
     * Checks the signature of a CMS container against the content it covers; the chain to a trust anchor is checked separately.
     *
     * @param  string|null  $detachedContent  the signed bytes of a detached signature, null for an enveloping one
     */
    public function signatureIntact(string $cmsDer, ?string $detachedContent): bool
    {
        $cmsFile = $this->temporaryFile($cmsDer);
        $contentFile = $detachedContent === null ? null : $this->temporaryFile($detachedContent);

        try {
            if ($contentFile !== null) {
                return (bool) @openssl_cms_verify($contentFile, OPENSSL_CMS_NOVERIFY | OPENSSL_CMS_BINARY | OPENSSL_CMS_DETACHED, null, [], null, null, null, $cmsFile, OPENSSL_ENCODING_DER);
            }

            return (bool) @openssl_cms_verify($cmsFile, OPENSSL_CMS_NOVERIFY | OPENSSL_CMS_BINARY, null, [], null, null, null, null, OPENSSL_ENCODING_DER);
        } finally {
            @unlink($cmsFile);

            if ($contentFile !== null) {
                @unlink($contentFile);
            }
        }
    }

    public function certificateDer(string $pemCertificate): string
    {
        $body = preg_replace('/-----[A-Z ]+-----|\s+/', '', $pemCertificate) ?? '';

        return (string) base64_decode($body, true);
    }

    /**
     * @param  array<string, mixed>  $name
     */
    public function distinguishedName(array $name): string
    {
        $parts = [];

        foreach ($name as $key => $value) {
            foreach ((array) $value as $item) {
                $parts[] = $key.'='.str_replace(',', '\\,', (string) $item);
            }
        }

        return implode(', ', $parts);
    }

    /**
     * The SignedData element of a ContentInfo.
     *
     * @return array{tag: int, header: int, length: int, start: int, end: int}|null
     */
    private function signedData(string $cmsDer): ?array
    {
        $root = DerReader::read($cmsDer);

        if ($root === null) {
            return null;
        }

        $explicit = DerReader::children($cmsDer, $root)[1] ?? null;

        return $explicit === null ? null : (DerReader::children($cmsDer, $explicit)[0] ?? null);
    }

    /**
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $attributes
     */
    private function attributeTime(string $der, array $attributes): ?string
    {
        foreach ($this->attributeSets($der, $attributes) as [$oid, $values]) {
            if ($oid !== self::OidSigningTime || $values === []) {
                continue;
            }

            return $this->timeValue(DerReader::content($der, $values[0]), $values[0]['tag']);
        }

        return null;
    }

    /**
     * The values of the attributes with an identifier, each as the DER of the value.
     *
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $attributes
     * @return list<string>
     */
    private function attributeValues(string $der, array $attributes, string $wanted): array
    {
        $values = [];

        foreach ($this->attributeSets($der, $attributes) as [$oid, $items]) {
            if ($oid !== $wanted) {
                continue;
            }

            foreach ($items as $item) {
                $values[] = DerReader::raw($der, $item);
            }
        }

        return $values;
    }

    /**
     * @param  array{tag: int, header: int, length: int, start: int, end: int}  $attributes
     * @return list<array{0: string, 1: list<array{tag: int, header: int, length: int, start: int, end: int}>}>
     */
    private function attributeSets(string $der, array $attributes): array
    {
        $result = [];

        foreach (DerReader::children($der, $attributes) as $attribute) {
            $parts = DerReader::children($der, $attribute);

            if (count($parts) < 2 || $parts[0]['tag'] !== 0x06) {
                continue;
            }

            $result[] = [DerReader::oid($der, $parts[0]), DerReader::children($der, $parts[1])];
        }

        return $result;
    }

    public function timeValue(string $text, int $tag): ?string
    {
        $format = $tag === 0x17 ? 'ymdHis' : 'YmdHis';
        $digits = substr($text, 0, $tag === 0x17 ? 12 : 14);
        $date = \DateTimeImmutable::createFromFormat($format, $digits, new \DateTimeZone('UTC'));

        return $date === false ? null : $date->format('c');
    }

    private function encodedOid(string $oid): string
    {
        $arcs = array_map('intval', explode('.', $oid));
        $bytes = chr($arcs[0] * 40 + $arcs[1]);

        foreach (array_slice($arcs, 2) as $arc) {
            $chunk = chr($arc & 0x7F);

            while (($arc >>= 7) > 0) {
                $chunk = chr(0x80 | ($arc & 0x7F)).$chunk;
            }

            $bytes .= $chunk;
        }

        return "\x06".chr(strlen($bytes)).$bytes;
    }

    private function temporaryFile(string $content): string
    {
        $path = tempnam(sys_get_temp_dir(), 'esig');
        file_put_contents($path, $content);

        return $path;
    }
}
