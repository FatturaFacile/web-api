<?php

declare(strict_types=1);

namespace Modules\SDI\Contracts;

/**
 * Obtains an RFC 3161 time-stamp token for a signature value, which upgrades a CAdES-BES / XAdES-BES signature to CAdES-T / XAdES-T.
 * The SDI module only knows this contract; the application binds an implementation (see the fiscal engine module) when the
 * signature time-stamp flag (config fiscal_engine.signature_timestamp.enabled) is on.
 */
interface SignatureTimestamperInterface
{
    /**
     * @param  string  $sha256Binary  SHA-256 digest (32 raw bytes) of the data to stamp
     * @return string the DER encoded RFC 3161 TimeStampToken (a CMS ContentInfo)
     *
     * @throws \RuntimeException when the time-stamp authority refuses or cannot be reached
     */
    public function timestamp(string $sha256Binary): string;
}
