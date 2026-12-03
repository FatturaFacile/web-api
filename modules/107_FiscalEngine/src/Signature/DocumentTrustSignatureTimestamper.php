<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Signature;

use Modules\DocumentTrust\Contracts\TrustedTimestampProvider;
use Modules\DocumentTrust\Exceptions\DocumentTrustException;
use Modules\SDI\Contracts\SignatureTimestamperInterface;
use RuntimeException;

/**
 * Bridges the SDI signature path to the RFC 3161 provider of the document trust module (the Rfc3161Codec request and response
 * checks live there). The SDI module sees only SignatureTimestamperInterface.
 */
final readonly class DocumentTrustSignatureTimestamper implements SignatureTimestamperInterface
{
    public function __construct(private TrustedTimestampProvider $provider) {}

    public function timestamp(string $sha256Binary): string
    {
        try {
            $token = $this->provider->timestamp(bin2hex($sha256Binary));
        } catch (DocumentTrustException $exception) {
            throw new RuntimeException($exception->getMessage(), 0, $exception);
        }

        $der = $token->token === null ? false : base64_decode($token->token, true);

        if ($der === false || $der === '') {
            throw new RuntimeException('The time-stamp authority returned no token.');
        }

        return $der;
    }
}
