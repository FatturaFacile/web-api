<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Services\Validation;

/**
 * Checks an RFC 3161 time stamp token: the signature of the time stamping authority over the TSTInfo and that the message
 * imprint is the digest of the bytes the time stamp is supposed to cover.
 */
final class TimestampVerifier
{
    private const array DigestAlgorithms = [
        '1.3.14.3.2.26' => 'sha1',
        '2.16.840.1.101.3.4.2.1' => 'sha256',
        '2.16.840.1.101.3.4.2.2' => 'sha384',
        '2.16.840.1.101.3.4.2.3' => 'sha512',
    ];

    public function __construct(private readonly CmsInspector $cms) {}

    /**
     * @param  string  $coveredBytes  what the imprint has to be the digest of (the signature value for a signature time stamp, the ByteRange content for a document time stamp)
     * @return array{valid: bool, time: string|null, authority: string|null}
     */
    public function verify(string $tokenDer, string $coveredBytes): array
    {
        $info = $this->tstInfo($tokenDer);
        $leaf = $this->cms->leaf($this->cms->certificates($tokenDer));
        $details = $leaf === null ? null : $this->cms->describe($leaf);
        $authority = $details['subject_dn'] ?? null;

        if ($info === null) {
            return ['valid' => false, 'time' => null, 'authority' => $authority];
        }

        $algorithm = self::DigestAlgorithms[$info['algorithm']] ?? null;
        $matches = $algorithm !== null && hash_equals($info['imprint'], hash($algorithm, $coveredBytes, true));

        return ['valid' => $matches && $this->cms->signatureIntact($tokenDer, null), 'time' => $info['time'], 'authority' => $authority];
    }

    /**
     * @return array{algorithm: string, imprint: string, time: string|null}|null
     */
    public function tstInfo(string $tokenDer): ?array
    {
        $tst = $this->cms->content($tokenDer);
        $root = $tst === null ? null : DerReader::read($tst);

        if ($tst === null || $root === null || $root['tag'] !== 0x30) {
            return null;
        }

        $fields = DerReader::children($tst, $root);
        $imprint = $fields[2] ?? null;

        if ($imprint === null || ! isset($fields[4])) {
            return null;
        }

        $parts = DerReader::children($tst, $imprint);
        $algorithmSequence = $parts[0] ?? null;
        $oid = $algorithmSequence === null ? null : (DerReader::children($tst, $algorithmSequence)[0] ?? null);

        if ($oid === null || ! isset($parts[1])) {
            return null;
        }

        return [
            'algorithm' => DerReader::oid($tst, $oid),
            'imprint' => DerReader::content($tst, $parts[1]),
            'time' => $this->cms->timeValue(DerReader::content($tst, $fields[4]), $fields[4]['tag']),
        ];
    }
}
