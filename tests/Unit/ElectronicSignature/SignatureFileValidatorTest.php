<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ElectronicSignature\DTOs\SignatureAppearance;
use Modules\ElectronicSignature\Models\SignatureTrustAnchor;
use Modules\ElectronicSignature\Services\PdfSignatureService;
use Modules\ElectronicSignature\Services\PlatformSealService;
use Modules\ElectronicSignature\Services\SimpleDocumentRenderer;
use Modules\ElectronicSignature\Services\Validation\CmsInspector;
use Modules\ElectronicSignature\Services\Validation\DerReader;
use Modules\ElectronicSignature\Services\Validation\SignatureFileValidatorService;

uses(RefreshDatabase::class);

/**
 * @return array{certificate: string, key: string}
 */
function validatorIdentity(string $commonName = 'Validator Signer'): array
{
    return app(PlatformSealService::class)->generate($commonName);
}

function validatorPdf(): string
{
    return app(SimpleDocumentRenderer::class)->render('Validator agreement', [['Number', 'V-1']], [], ['Body text of the agreement.'], 'Footer');
}

function validatorSignedPdf(array $identity): string
{
    $appearance = new SignatureAppearance('Anna Rossi', new DateTimeImmutable('2027-02-01 10:00:00', new DateTimeZone('UTC')), 'Unit test', 'Lugano', null, ['Signed by Anna Rossi']);

    return app(PdfSignatureService::class)->signWithKey(validatorPdf(), $appearance, $identity['certificate'], $identity['key']);
}

function validatorAnchor(string $certificatePem, string $source, bool $qualified): SignatureTrustAnchor
{
    $details = app(CmsInspector::class)->describe($certificatePem);

    return SignatureTrustAnchor::query()->create([
        'source' => $source,
        'country' => $source === SignatureTrustAnchor::ZertesTsl ? 'CH' : 'IT',
        'service_name' => 'Test QTSP',
        'service_type' => 'http://uri.etsi.org/TrstSvc/Svctype/CA/QC',
        'qualified' => $qualified,
        'subject_dn' => $details['subject_dn'],
        'subject_key_id' => $details['subject_key_id'],
        'fingerprint_sha256' => hash('sha256', app(CmsInspector::class)->certificateDer($certificatePem)),
        'certificate_pem' => $certificatePem,
        'valid_from' => $details['valid_from'],
        'valid_to' => $details['valid_to'],
        'synced_at' => now(),
    ]);
}

/**
 * Builds an enveloped XMLDSig signature (what XAdES-BES carries) over a small invoice document.
 *
 * @param  array{certificate: string, key: string}  $identity
 */
function validatorSignedXml(array $identity): string
{
    $body = '<Invoice xmlns="urn:example:invoice"><Number>INV-1</Number><Total>100.00</Total></Invoice>';
    $certificate = trim((string) preg_replace('/-----[A-Z ]+-----|\s+/', '', $identity['certificate']));
    $ds = 'http://www.w3.org/2000/09/xmldsig#';

    $build = static fn (string $digest, string $value): string => '<Invoice xmlns="urn:example:invoice"><Number>INV-1</Number><Total>100.00</Total>'
        .'<ds:Signature xmlns:ds="'.$ds.'" Id="sig-1"><ds:SignedInfo>'
        .'<ds:CanonicalizationMethod Algorithm="http://www.w3.org/TR/2001/REC-xml-c14n-20010315"/>'
        .'<ds:SignatureMethod Algorithm="http://www.w3.org/2001/04/xmldsig-more#rsa-sha256"/>'
        .'<ds:Reference URI=""><ds:Transforms><ds:Transform Algorithm="'.$ds.'enveloped-signature"/></ds:Transforms>'
        .'<ds:DigestMethod Algorithm="http://www.w3.org/2001/04/xmlenc#sha256"/><ds:DigestValue>'.$digest.'</ds:DigestValue></ds:Reference>'
        .'</ds:SignedInfo><ds:SignatureValue>'.$value.'</ds:SignatureValue>'
        .'<ds:KeyInfo><ds:X509Data><ds:X509Certificate>'.$certificate.'</ds:X509Certificate></ds:X509Data></ds:KeyInfo></ds:Signature></Invoice>';

    $plain = new DOMDocument;
    $plain->loadXML($body);
    $digest = base64_encode(hash('sha256', (string) $plain->C14N(), true));

    $draft = new DOMDocument;
    $draft->loadXML($build($digest, ''));
    $xpath = new DOMXPath($draft);
    $xpath->registerNamespace('ds', $ds);
    $signedInfo = $xpath->query('//ds:SignedInfo')->item(0);
    openssl_sign((string) $signedInfo->C14N(), $signature, $identity['key'], 'sha256');

    return $build($digest, base64_encode($signature));
}

it('validates an intact PAdES signature and names the signer', function (): void {
    $report = app(SignatureFileValidatorService::class)->validate(validatorSignedPdf(validatorIdentity('Anna Rossi')), 'contract.pdf');

    expect($report['signature_format'])->toBe('PAdES')
        ->and($report['is_valid'])->toBeTrue()
        ->and($report['integrity_intact'])->toBeTrue()
        ->and($report['file_name'])->toBe('contract.pdf')
        ->and($report['file_sha256'])->toHaveLength(64)
        ->and($report['signers'])->toHaveCount(1)
        ->and($report['signers'][0]['subject_dn'])->toContain('Anna Rossi')
        ->and($report['signers'][0]['qualified'])->toBeFalse()
        ->and($report['timestamp_valid'])->toBeNull()
        // No trusted list was synchronised: the answer says why nothing is trusted instead of claiming the issuer is unknown.
        ->and($report['warnings'])->toContain('trust_list_empty', 'no_timestamp', 'not_qualified')
        ->and($report['signature_level_detected'])->toBe('FES')
        ->and($report['jurisdiction_compliance'])->toBe(['eidas' => false, 'zertes' => false]);
});

it('reports a PDF changed after it was signed', function (): void {
    $signed = validatorSignedPdf(validatorIdentity());
    // One byte inside the signed range is enough: the stream content is compressed, so flip a byte of the header comment.
    $tampered = $signed;
    $tampered[10] = $tampered[10] === 'A' ? 'B' : 'A';

    $report = app(SignatureFileValidatorService::class)->validate($tampered, 'contract.pdf');

    expect($report['integrity_intact'])->toBeFalse()
        ->and($report['is_valid'])->toBeFalse()
        ->and($report['warnings'])->toContain('integrity_broken');
});

it('matches the signer certificate to the trusted lists and derives the level and the jurisdiction', function (): void {
    $identity = validatorIdentity('Trusted Signer');
    validatorAnchor($identity['certificate'], SignatureTrustAnchor::EuLotl, qualified: false);

    $report = app(SignatureFileValidatorService::class)->validate(validatorSignedPdf($identity), 'contract.pdf');

    expect($report['signers'][0]['trust_anchor_match'])->toBe('eu_lotl')
        ->and($report['signature_level_detected'])->toBe('FEA')
        ->and($report['jurisdiction_compliance'])->toBe(['eidas' => true, 'zertes' => false])
        ->and($report['warnings'])->not->toContain('no_trust_anchor', 'trust_list_empty');
});

it('does not call a signature qualified without the qualified statements even when the service is a qualified one', function (): void {
    $identity = validatorIdentity('Plain Signer');
    validatorAnchor($identity['certificate'], SignatureTrustAnchor::ZertesTsl, qualified: true);

    $report = app(SignatureFileValidatorService::class)->validate(validatorSignedPdf($identity), 'contract.pdf');

    expect($report['signature_level_detected'])->toBe('FEA')
        ->and($report['jurisdiction_compliance']['zertes'])->toBeTrue()
        ->and($report['warnings'])->toContain('not_qualified');
});

it('warns about an issuer that is on no trusted list once lists are loaded', function (): void {
    validatorAnchor(validatorIdentity('Some other CA')['certificate'], SignatureTrustAnchor::EuLotl, qualified: true);

    $report = app(SignatureFileValidatorService::class)->validate(validatorSignedPdf(validatorIdentity('Unlisted Signer')), 'contract.pdf');

    expect($report['warnings'])->toContain('no_trust_anchor')->not->toContain('trust_list_empty')
        ->and($report['signers'][0]['trust_anchor_match'])->toBeNull();
});

it('validates an enveloping CAdES signature and detects a changed document', function (): void {
    $identity = validatorIdentity('Cades Signer');
    $input = tempnam(sys_get_temp_dir(), 'cin');
    $output = tempnam(sys_get_temp_dir(), 'cout');
    file_put_contents($input, 'Contract text to sign, version 1');
    openssl_cms_sign($input, $output, $identity['certificate'], $identity['key'], [], OPENSSL_CMS_BINARY, OPENSSL_ENCODING_DER);
    $p7m = (string) file_get_contents($output);
    @unlink($input);
    @unlink($output);

    $service = app(SignatureFileValidatorService::class);
    $report = $service->validate($p7m, 'contract.pdf.p7m');

    expect($report['signature_format'])->toBe('CAdES')
        ->and($report['integrity_intact'])->toBeTrue()
        ->and($report['signers'][0]['subject_dn'])->toContain('Cades Signer');

    $position = strpos($p7m, 'version 1');
    $tampered = substr_replace($p7m, '2', (int) $position + 8, 1);
    $broken = $service->validate($tampered, 'contract.pdf.p7m');

    expect($broken['integrity_intact'])->toBeFalse()
        ->and($broken['is_valid'])->toBeFalse()
        ->and($broken['warnings'])->toContain('integrity_broken');
});

it('reads a CAdES file given as PEM or base64', function (): void {
    $identity = validatorIdentity('Pem Signer');
    $input = tempnam(sys_get_temp_dir(), 'cin');
    $output = tempnam(sys_get_temp_dir(), 'cout');
    file_put_contents($input, 'Text in a PEM wrapped signature');
    openssl_cms_sign($input, $output, $identity['certificate'], $identity['key'], [], OPENSSL_CMS_BINARY, OPENSSL_ENCODING_DER);
    $der = (string) file_get_contents($output);
    @unlink($input);
    @unlink($output);

    $pem = "-----BEGIN PKCS7-----\n".chunk_split(base64_encode($der), 64, "\n")."-----END PKCS7-----\n";
    $report = app(SignatureFileValidatorService::class)->validate($pem, 'signature.p7m');

    expect($report['signature_format'])->toBe('CAdES')
        ->and($report['integrity_intact'])->toBeTrue();
});

it('validates an XAdES (XMLDSig) signature and detects a changed element', function (): void {
    $xml = validatorSignedXml(validatorIdentity('Xml Signer'));
    $service = app(SignatureFileValidatorService::class);
    $report = $service->validate($xml, 'invoice.xml');

    expect($report['signature_format'])->toBe('XAdES')
        ->and($report['integrity_intact'])->toBeTrue()
        ->and($report['is_valid'])->toBeTrue()
        ->and($report['signers'][0]['subject_dn'])->toContain('Xml Signer');

    $broken = $service->validate(str_replace('<Total>100.00</Total>', '<Total>900.00</Total>', $xml), 'invoice.xml');

    expect($broken['integrity_intact'])->toBeFalse()
        ->and($broken['is_valid'])->toBeFalse()
        ->and($broken['warnings'])->toContain('integrity_broken');
});

it('answers that a file it cannot read is not a supported signature format', function (): void {
    $report = app(SignatureFileValidatorService::class)->validate('plain text, no signature', 'notes.txt');

    expect($report['signature_format'])->toBe('unknown')
        ->and($report['is_valid'])->toBeFalse()
        ->and($report['signature_level_detected'])->toBeNull()
        ->and($report['warnings'])->toBe(['unsupported_format']);
});

it('reports a PDF with no signature', function (): void {
    $report = app(SignatureFileValidatorService::class)->validate(validatorPdf(), 'plain.pdf');

    expect($report['signature_format'])->toBe('PAdES')
        ->and($report['signers'])->toBe([])
        ->and($report['is_valid'])->toBeFalse()
        ->and($report['warnings'])->toContain('no_signature_found');
});

it('finds the qualified-certificate statements of ETSI EN 319 412-5 in a certificate', function (): void {
    // Only the bytes of the extension matter to the reader: a certificate-shaped blob that carries QcCompliance and QcSSCD.
    $blob = "\x30\x82\x00\x20".'xx'."\x06\x06\x04\x00\x8E\x46\x01\x01".'yy'."\x06\x06\x04\x00\x8E\x46\x01\x04";
    $pem = "-----BEGIN CERTIFICATE-----\n".chunk_split(base64_encode($blob), 64, "\n")."-----END CERTIFICATE-----\n";
    $cms = app(CmsInspector::class);
    $statements = $cms->qualifiedStatements($pem);

    expect($statements)->toBe(['0.4.0.1862.1.1', '0.4.0.1862.1.4'])
        ->and($cms->isQualified($statements))->toBeTrue()
        ->and($cms->onQscd($statements))->toBeTrue()
        ->and($cms->isQualified([]))->toBeFalse();
});

it('reads DER lengths and object identifiers', function (): void {
    // SEQUENCE { OID 1.2.840.113549.1.9.5, OCTET STRING 'ab' }
    $der = "\x30\x0F\x06\x09\x2A\x86\x48\x86\xF7\x0D\x01\x09\x05\x04\x02ab";
    $root = DerReader::read($der);
    $children = DerReader::children($der, $root);

    expect($root['tag'])->toBe(0x30)
        ->and($children)->toHaveCount(2)
        ->and(DerReader::oid($der, $children[0]))->toBe('1.2.840.113549.1.9.5')
        ->and(DerReader::content($der, $children[1]))->toBe('ab')
        ->and(DerReader::read("\x30\x05\x01"))->toBeNull();
});
