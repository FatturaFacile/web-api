<?php

declare(strict_types=1);

use Modules\SDI\Contracts\SignatureTimestamperInterface;
use Modules\SDI\Signature\CmsTimestampEmbedder;
use Modules\SDI\Signature\LocalPkcs12SignatureProvider;

/**
 * A stand-in time-stamp authority: records the digest it was asked to stamp and answers a fixed DER SEQUENCE as the token.
 */
function sigStampingAuthority(): object
{
    return new class implements SignatureTimestamperInterface
    {
        /** @var list<string> */
        public array $digests = [];

        public const string Token = "\x30\x05\x02\x03\x01\x02\x03";

        public function timestamp(string $sha256Binary): string
        {
            $this->digests[] = $sha256Binary;

            return self::Token;
        }
    };
}

function sigProvider(?SignatureTimestamperInterface $timestamper = null): LocalPkcs12SignatureProvider
{
    $p12 = LocalPkcs12SignatureProvider::generateSelfSigned();

    return new LocalPkcs12SignatureProvider($p12['pkcs12'], $p12['password'], $timestamper);
}

test('without a time-stamp authority the signatures stay BES', function (): void {
    $provider = sigProvider();

    expect($provider->signXades('<a><b/></a>', 'IT01234567890_00001.xml')->content)->not->toContain('SignatureTimeStamp')
        ->and($provider->signCades('<a/>', 'IT01234567890_00001.xml')->content)->not->toContain("\x06\x0B\x2A\x86\x48\x86\xF7\x0D\x01\x09\x10\x02\x0E");
});

test('XAdES-T carries the token of the canonical signature value', function (): void {
    $authority = sigStampingAuthority();

    $signed = sigProvider($authority)->signXades('<a><b/></a>', 'IT01234567890_00001.xml')->content;

    $doc = new DOMDocument;
    $doc->loadXML($signed);
    $xpath = new DOMXPath($doc);
    $xpath->registerNamespace('ds', 'http://www.w3.org/2000/09/xmldsig#');
    $xpath->registerNamespace('xades', 'http://uri.etsi.org/01903/v1.3.2#');

    $stamp = $xpath->query('//xades:UnsignedProperties/xades:UnsignedSignatureProperties/xades:SignatureTimeStamp/xades:EncapsulatedTimeStamp')->item(0);
    $signatureValue = $xpath->query('//ds:Signature/ds:SignatureValue')->item(0);

    expect($stamp?->textContent)->toBe(base64_encode($authority::Token))
        ->and($authority->digests)->toHaveCount(1)
        ->and($authority->digests[0])->toBe(hash('sha256', $signatureValue->C14N(), true));
});

test('CAdES-T adds the signature time-stamp attribute to the signer and keeps the signature readable', function (): void {
    $authority = sigStampingAuthority();

    $plain = sigProvider()->signCades('<a/>', 'IT01234567890_00001.xml')->content;
    $signed = sigProvider($authority)->signCades('<a/>', 'IT01234567890_00001.xml')->content;

    $embedder = new CmsTimestampEmbedder;

    expect($signed)->toContain("\x06\x0B\x2A\x86\x48\x86\xF7\x0D\x01\x09\x10\x02\x0E")
        ->and($signed)->toContain($authority::Token)
        ->and($authority->digests)->toBe([hash('sha256', $embedder->signatureValue($signed), true)])
        ->and(strlen($signed))->toBeGreaterThan(strlen($plain));
});

test('the embedder refuses a signer that already carries unsigned attributes', function (): void {
    $embedder = new CmsTimestampEmbedder;
    $signed = sigProvider()->signCades('<a/>', 'f.xml')->content;
    $stamped = $embedder->embed($signed, sigStampingAuthority()::Token);

    $embedder->embed($stamped, "\x30\x00");
})->throws(RuntimeException::class);
