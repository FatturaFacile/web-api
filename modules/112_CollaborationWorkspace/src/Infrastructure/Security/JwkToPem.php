<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Security;

use InvalidArgumentException;

/**
 * Turns a JSON Web Key of an RSA signing key into the PEM public key OpenSSL verifies RS256 signatures with: from the first certificate of the
 * "x5c" chain when the key has one, otherwise from the modulus and the exponent.
 */
final class JwkToPem
{
    /**
     * @param  array<string, mixed>  $jwk
     */
    public function convert(array $jwk): string
    {
        if (($jwk['kty'] ?? null) !== 'RSA') {
            throw new InvalidArgumentException('Only RSA signing keys are supported.');
        }

        $chain = $jwk['x5c'] ?? null;

        if (is_array($chain) && isset($chain[0]) && is_string($chain[0])) {
            return "-----BEGIN CERTIFICATE-----\n".chunk_split($chain[0], 64, "\n")."-----END CERTIFICATE-----\n";
        }

        if (! isset($jwk['n'], $jwk['e']) || ! is_string($jwk['n']) || ! is_string($jwk['e'])) {
            throw new InvalidArgumentException('The key has neither a certificate nor a modulus and an exponent.');
        }

        $modulus = $this->encodeInteger(self::base64UrlDecode($jwk['n']));
        $exponent = $this->encodeInteger(self::base64UrlDecode($jwk['e']));
        $publicKey = $this->encodeSequence($modulus.$exponent);

        // SubjectPublicKeyInfo: AlgorithmIdentifier rsaEncryption (OID 1.2.840.113549.1.1.1, NULL parameters) and the bit string of the key.
        $algorithm = hex2bin('300d06092a864886f70d0101010500');
        $bitString = "\x03".$this->encodeLength(strlen($publicKey) + 1)."\x00".$publicKey;
        $der = $this->encodeSequence((string) $algorithm.$bitString);

        return "-----BEGIN PUBLIC KEY-----\n".chunk_split(base64_encode($der), 64, "\n")."-----END PUBLIC KEY-----\n";
    }

    public static function base64UrlDecode(string $value): string
    {
        $decoded = base64_decode(strtr($value, '-_', '+/').str_repeat('=', (4 - strlen($value) % 4) % 4), true);

        if ($decoded === false) {
            throw new InvalidArgumentException('Invalid base64url value.');
        }

        return $decoded;
    }

    private function encodeInteger(string $bytes): string
    {
        $bytes = ltrim($bytes, "\x00");

        if ($bytes === '' || ord($bytes[0]) > 0x7F) {
            $bytes = "\x00".$bytes;
        }

        return "\x02".$this->encodeLength(strlen($bytes)).$bytes;
    }

    private function encodeSequence(string $content): string
    {
        return "\x30".$this->encodeLength(strlen($content)).$content;
    }

    private function encodeLength(int $length): string
    {
        if ($length < 0x80) {
            return chr($length);
        }

        $bytes = ltrim(pack('N', $length), "\x00");

        return chr(0x80 | strlen($bytes)).$bytes;
    }
}
