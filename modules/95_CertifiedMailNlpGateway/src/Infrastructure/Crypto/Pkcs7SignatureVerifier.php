<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Crypto;

use DateTimeImmutable;
use Modules\CertifiedMailNlpGateway\Domain\Contracts\SignatureVerifier;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\SignatureVerification;
use Throwable;

/**
 * Verifies the S/MIME signature (smime.p7s / PKCS#7) of a certified message with the OpenSSL extension in two steps: the integrity of the signature
 * (the signed content was not altered) and the trust of the chain against the configured CA bundle (`certified_mail.trusted_ca_file`, e.g. the list of the
 * accredited PEC providers or of the Swiss recognized providers). The signer certificate must also have been valid when the message was certified.
 */
final class Pkcs7SignatureVerifier implements SignatureVerifier
{
    public function verifyMessage(string $rawMessage, ?DateTimeImmutable $at = null): SignatureVerification
    {
        $now = now()->toIso8601String();

        if (! extension_loaded('openssl')) {
            return new SignatureVerification(SignatureStatus::Invalid, verifiedAt: $now, error: 'The OpenSSL extension is not available.');
        }

        if (! $this->looksSigned($rawMessage)) {
            return SignatureVerification::missing($now);
        }

        $message = tempnam(sys_get_temp_dir(), 'cmsg');
        $signers = tempnam(sys_get_temp_dir(), 'csig');

        if ($message === false || $signers === false) {
            return new SignatureVerification(SignatureStatus::Invalid, verifiedAt: $now, error: 'No temporary file.');
        }

        try {
            file_put_contents($message, $rawMessage);

            // Step 1: integrity only (signer certificates are taken from the signature, the chain is not checked).
            $integrity = @openssl_pkcs7_verify($message, PKCS7_NOVERIFY, $signers);

            if ($integrity !== true) {
                return new SignatureVerification(SignatureStatus::Invalid, verifiedAt: $now, error: $integrity === false ? 'The signature does not match the message.' : $this->lastError());
            }

            $certificate = $this->firstCertificate((string) file_get_contents($signers));
            $details = $certificate === null ? null : $this->describe($certificate);
            $verdict = static fn (SignatureStatus $status, ?string $error = null): SignatureVerification => new SignatureVerification(
                $status, $details['signer_dn'] ?? null, $details['issuer_dn'] ?? null, $details['serial'] ?? null, $details['valid_from'] ?? null, $details['valid_to'] ?? null, $now, $error,
            );

            if ($details !== null && $this->outsideValidity($details, $at ?? new DateTimeImmutable)) {
                return $verdict(SignatureStatus::ExpiredCert, 'The signer certificate was not valid when the message was certified.');
            }

            // Step 2: trust of the chain.
            $ca = $this->caFile();
            $trusted = $ca === null ? @openssl_pkcs7_verify($message, 0) : @openssl_pkcs7_verify($message, 0, null, [$ca]);

            return $trusted === true ? $verdict(SignatureStatus::Valid) : $verdict(SignatureStatus::UntrustedCa, 'The signer certificate does not chain to a trusted authority.');
        } catch (Throwable $exception) {
            return new SignatureVerification(SignatureStatus::Invalid, verifiedAt: $now, error: $exception->getMessage());
        } finally {
            @unlink($message);
            @unlink($signers);
        }
    }

    private function looksSigned(string $raw): bool
    {
        return preg_match('/content-type:\s*multipart\/signed|application\/(?:x-)?pkcs7-(?:mime|signature)|smime\.p7s/i', $raw) === 1;
    }

    private function lastError(): string
    {
        $error = openssl_error_string();

        return $error === false ? 'The signature could not be verified.' : $error;
    }

    private function caFile(): ?string
    {
        $file = config('certified_mail.trusted_ca_file');

        return is_string($file) && $file !== '' && is_file($file) ? $file : null;
    }

    private function firstCertificate(string $pem): ?string
    {
        return preg_match('/-----BEGIN CERTIFICATE-----.+?-----END CERTIFICATE-----/s', $pem, $match) === 1 ? $match[0] : null;
    }

    /**
     * @return array{signer_dn: string, issuer_dn: string, serial: string, valid_from: string, valid_to: string, from_ts: int, to_ts: int}|null
     */
    private function describe(string $pem): ?array
    {
        $parsed = @openssl_x509_parse($pem);

        if (! is_array($parsed)) {
            return null;
        }

        $dn = static function (array $parts): string {
            $pairs = [];

            foreach ($parts as $key => $value) {
                $pairs[] = $key.'='.(is_array($value) ? implode('+', $value) : (string) $value);
            }

            return implode(',', $pairs);
        };

        return [
            'signer_dn' => $dn((array) ($parsed['subject'] ?? [])),
            'issuer_dn' => $dn((array) ($parsed['issuer'] ?? [])),
            'serial' => (string) ($parsed['serialNumberHex'] ?? $parsed['serialNumber'] ?? ''),
            'valid_from' => (new DateTimeImmutable('@'.(int) ($parsed['validFrom_time_t'] ?? 0)))->format(DATE_ATOM),
            'valid_to' => (new DateTimeImmutable('@'.(int) ($parsed['validTo_time_t'] ?? 0)))->format(DATE_ATOM),
            'from_ts' => (int) ($parsed['validFrom_time_t'] ?? 0),
            'to_ts' => (int) ($parsed['validTo_time_t'] ?? 0),
        ];
    }

    /**
     * @param  array{from_ts: int, to_ts: int}  $details
     */
    private function outsideValidity(array $details, DateTimeImmutable $at): bool
    {
        $moment = $at->getTimestamp();

        return $moment < $details['from_ts'] || $moment > $details['to_ts'];
    }
}
