<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services\Validation;

use DOMDocument;
use DOMElement;
use DOMNode;
use DOMXPath;

/**
 * Checks the XML signatures (XMLDSig, XAdES-BES / -T) of an XML document: the digest of every reference, the signature value
 * over the canonical SignedInfo with the key of the certificate in KeyInfo, and the signature time stamps. The transforms
 * XAdES profiles use are supported (enveloped signature, the canonicalisations); a signature that needs others is reported as
 * unreadable rather than guessed.
 */
final class XadesVerifier
{
    private const string DsNamespace = 'http://www.w3.org/2000/09/xmldsig#';

    private const array HashAlgorithms = [
        'http://www.w3.org/2000/09/xmldsig#sha1' => 'sha1',
        'http://www.w3.org/2001/04/xmlenc#sha256' => 'sha256',
        'http://www.w3.org/2001/04/xmldsig-more#sha384' => 'sha384',
        'http://www.w3.org/2001/04/xmlenc#sha512' => 'sha512',
    ];

    private const array SignatureAlgorithms = [
        'http://www.w3.org/2000/09/xmldsig#rsa-sha1' => ['sha1', false],
        'http://www.w3.org/2001/04/xmldsig-more#rsa-sha256' => ['sha256', false],
        'http://www.w3.org/2001/04/xmldsig-more#rsa-sha384' => ['sha384', false],
        'http://www.w3.org/2001/04/xmldsig-more#rsa-sha512' => ['sha512', false],
        'http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha256' => ['sha256', true],
        'http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha384' => ['sha384', true],
        'http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha512' => ['sha512', true],
    ];

    private const string EnvelopedTransform = 'http://www.w3.org/2000/09/xmldsig#enveloped-signature';

    public function __construct(private readonly CmsInspector $cms) {}

    /**
     * @return list<array{readable: bool, intact: bool, certificates: list<string>, signing_time: string|null, timestamps: list<array{token: string, covered: string}>}>
     */
    public function inspect(string $xml): array
    {
        $document = new DOMDocument;
        $previous = libxml_use_internal_errors(true);

        try {
            $loaded = $document->loadXML($xml, LIBXML_NONET);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }

        if (! $loaded) {
            return [];
        }

        $xpath = new DOMXPath($document);
        $xpath->registerNamespace('ds', self::DsNamespace);
        $signatures = [];

        foreach ($xpath->query('//ds:Signature') ?: [] as $index => $signature) {
            $signatures[] = $signature instanceof DOMElement ? $this->inspectOne($document, $xpath, $signature, (int) $index + 1) : $this->unreadable();
        }

        return $signatures;
    }

    /**
     * @return array{readable: bool, intact: bool, certificates: list<string>, signing_time: string|null, timestamps: list<array{token: string, covered: string}>}
     */
    private function inspectOne(DOMDocument $document, DOMXPath $xpath, DOMElement $signature, int $position): array
    {
        $signedInfo = $this->first($xpath, 'ds:SignedInfo', $signature);
        $value = $this->first($xpath, 'ds:SignatureValue', $signature);

        if (! $signedInfo instanceof DOMElement || ! $value instanceof DOMElement) {
            return $this->unreadable();
        }

        $certificates = [];

        foreach ($xpath->query('ds:KeyInfo//ds:X509Certificate', $signature) ?: [] as $node) {
            $der = base64_decode(preg_replace('/\s+/', '', (string) $node->textContent) ?? '', true);

            if (is_string($der) && $der !== '') {
                $certificates[] = "-----BEGIN CERTIFICATE-----\n".chunk_split(base64_encode($der), 64, "\n")."-----END CERTIFICATE-----\n";
            }
        }

        $canonicalization = (string) $xpath->evaluate('string(ds:CanonicalizationMethod/@Algorithm)', $signedInfo);
        $algorithm = (string) $xpath->evaluate('string(ds:SignatureMethod/@Algorithm)', $signedInfo);
        $leaf = $this->cms->leaf($certificates);

        if (! isset(self::SignatureAlgorithms[$algorithm]) || $leaf === null || $certificates === []) {
            return ['readable' => false, 'intact' => false, 'certificates' => $certificates, 'signing_time' => null, 'timestamps' => []];
        }

        $referencesIntact = $this->referencesIntact($document, $xpath, $signedInfo, $position);

        if ($referencesIntact === null) {
            return ['readable' => false, 'intact' => false, 'certificates' => $certificates, 'signing_time' => null, 'timestamps' => []];
        }

        [$hash, $isEcdsa] = self::SignatureAlgorithms[$algorithm];
        $signatureBytes = base64_decode(preg_replace('/\s+/', '', (string) $value->textContent) ?? '', true);
        $key = openssl_pkey_get_public($leaf);
        $valueOk = false;

        if (is_string($signatureBytes) && $signatureBytes !== '' && $key !== false) {
            $bytes = $isEcdsa ? $this->ecdsaToDer($signatureBytes) : $signatureBytes;
            $valueOk = openssl_verify($this->canonical($signedInfo, $canonicalization), $bytes, $key, $hash) === 1;
        }

        $time = trim((string) $xpath->evaluate("string(.//*[local-name()='SigningTime'])", $signature));
        $timestamps = [];

        foreach ($xpath->query(".//*[local-name()='SignatureTimeStamp']", $signature) ?: [] as $stamp) {
            $token = base64_decode(preg_replace('/\s+/', '', (string) $xpath->evaluate("string(.//*[local-name()='EncapsulatedTimeStamp'])", $stamp)) ?? '', true);
            $stampCanonicalization = (string) $xpath->evaluate('string(ds:CanonicalizationMethod/@Algorithm)', $stamp);

            if (is_string($token) && $token !== '') {
                $timestamps[] = ['token' => $token, 'covered' => $this->canonical($value, $stampCanonicalization !== '' ? $stampCanonicalization : $canonicalization)];
            }
        }

        return ['readable' => true, 'intact' => $referencesIntact && $valueOk, 'certificates' => $certificates, 'signing_time' => $time !== '' ? $time : null, 'timestamps' => $timestamps];
    }

    /**
     * Whether every reference digest matches; null when a reference needs a transform that is not supported.
     */
    private function referencesIntact(DOMDocument $document, DOMXPath $xpath, DOMElement $signedInfo, int $position): ?bool
    {
        $intact = true;

        foreach ($xpath->query('ds:Reference', $signedInfo) ?: [] as $reference) {
            if (! $reference instanceof DOMElement) {
                return null;
            }

            $uri = $reference->getAttribute('URI');
            $digestAlgorithm = (string) $xpath->evaluate('string(ds:DigestMethod/@Algorithm)', $reference);
            $expected = base64_decode(preg_replace('/\s+/', '', (string) $xpath->evaluate('string(ds:DigestValue)', $reference)) ?? '', true);
            $canonicalization = 'http://www.w3.org/TR/2001/REC-xml-c14n-20010315';
            $enveloped = false;

            foreach ($xpath->query('ds:Transforms/ds:Transform', $reference) ?: [] as $transform) {
                $name = $transform instanceof DOMElement ? $transform->getAttribute('Algorithm') : '';

                if ($name === self::EnvelopedTransform) {
                    $enveloped = true;
                } elseif (str_contains($name, 'c14n')) {
                    $canonicalization = $name;
                } else {
                    return null;
                }
            }

            $target = $this->target($document, $xpath, $uri);

            if ($target === null || ! isset(self::HashAlgorithms[$digestAlgorithm]) || ! is_string($expected)) {
                return null;
            }

            $bytes = $this->canonical($target, $canonicalization, $enveloped ? $position : null);
            $intact = $intact && hash_equals($expected, hash(self::HashAlgorithms[$digestAlgorithm], $bytes, true));
        }

        return $intact;
    }

    private function target(DOMDocument $document, DOMXPath $xpath, string $uri): ?DOMNode
    {
        if ($uri === '') {
            return $document;
        }

        if (! str_starts_with($uri, '#') || preg_match('/^#[A-Za-z0-9_.\-:]+$/', $uri) !== 1) {
            return null;
        }

        $id = substr($uri, 1);
        $node = $this->first($xpath, "//*[@Id='{$id}' or @ID='{$id}' or @id='{$id}']");

        return $node;
    }

    /**
     * The first node an XPath query finds, null when it finds none or the expression is invalid.
     */
    private function first(DOMXPath $xpath, string $expression, ?DOMNode $context = null): ?DOMNode
    {
        $nodes = $context === null ? $xpath->query($expression) : $xpath->query($expression, $context);

        return $nodes === false ? null : $nodes->item(0);
    }

    /**
     * Canonical form of a node. `$excludeSignature` is the 1-based position of the signature to leave out (enveloped transform).
     */
    private function canonical(DOMNode $node, string $algorithm, ?int $excludeSignature = null): string
    {
        $exclusive = str_contains($algorithm, 'xml-exc-c14n');
        $comments = str_contains($algorithm, 'WithComments');

        if ($excludeSignature !== null && $node instanceof DOMDocument) {
            $filter = ['query' => "(//. | //@* | //namespace::*)[not(ancestor-or-self::node()[count(. | (//ds:Signature)[{$excludeSignature}]) = 1])]", 'namespaces' => ['ds' => self::DsNamespace]];

            return (string) $node->C14N($exclusive, $comments, $filter);
        }

        return (string) $node->C14N($exclusive, $comments);
    }

    /**
     * XMLDSig carries an ECDSA signature as the raw concatenation r || s; OpenSSL wants the DER SEQUENCE of two INTEGERs.
     */
    private function ecdsaToDer(string $raw): string
    {
        $half = intdiv(strlen($raw), 2);
        $encode = static function (string $integer): string {
            $integer = ltrim($integer, "\x00");
            $integer = $integer === '' ? "\x00" : $integer;

            if (ord($integer[0]) >= 0x80) {
                $integer = "\x00".$integer;
            }

            return "\x02".chr(strlen($integer)).$integer;
        };

        $body = $encode(substr($raw, 0, $half)).$encode(substr($raw, $half));
        $length = strlen($body) < 0x80 ? chr(strlen($body)) : "\x81".chr(strlen($body));

        return "\x30".$length.$body;
    }

    /**
     * @return array{readable: bool, intact: bool, certificates: list<string>, signing_time: string|null, timestamps: list<array{token: string, covered: string}>}
     */
    private function unreadable(): array
    {
        return ['readable' => false, 'intact' => false, 'certificates' => [], 'signing_time' => null, 'timestamps' => []];
    }
}
