<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use DOMDocument;
use DOMXPath;
use Modules\SDI\Services\FatturaPaSchemaValidator;
use Modules\SDI\Services\P7mExtractor;
use Throwable;

/**
 * Synchronous checks done before calling Aruba, so a file that Aruba or the SDI would refuse costs no request: size (5 MB), file name, well-formed XML,
 * FatturaPA schema, transmitter data and the document type rules of the self-invoices TD16 to TD28.
 * Each problem is a code (translated by the key ARUBA.PREFLIGHT.<code>) with the technical detail in English.
 */
final class ArubaPreflight
{
    /** Document types of the self-invoices and the integrations (TD16 to TD28). */
    private const array SelfInvoiceTypes = ['TD16', 'TD17', 'TD18', 'TD19', 'TD20', 'TD21', 'TD22', 'TD23', 'TD24', 'TD25', 'TD26', 'TD27', 'TD28'];

    /** Self-invoices where the seller and the buyer are the same taxable person (the invoice is issued by the buyer to himself). */
    private const array SameParty = ['TD21', 'TD22', 'TD23'];

    private const string FileNamePattern = '/^[A-Z]{2}[A-Za-z0-9]{2,28}_[A-Za-z0-9]{1,5}\.xml(\.p7m)?$/';

    public function __construct(
        private readonly FatturaPaSchemaValidator $schema,
        private readonly P7mExtractor $p7m,
    ) {}

    /**
     * @return list<array{code: string, detail: string|null}>
     */
    public function check(string $content, string $filename, bool $signed): array
    {
        $problems = [];
        $maximum = (int) config('aruba_einvoicing.max_file_bytes');

        if ($content === '') {
            return [['code' => 'empty_file', 'detail' => null]];
        }

        if (strlen($content) > $maximum) {
            return [['code' => 'file_too_large', 'detail' => (string) $maximum]];
        }

        if (preg_match(self::FileNamePattern, $filename) !== 1) {
            $problems[] = ['code' => 'invalid_file_name', 'detail' => $filename];
        }

        if ($signed && ! str_ends_with(strtolower($filename), '.p7m') && ! str_contains($content, 'Signature')) {
            $problems[] = ['code' => 'not_signed', 'detail' => null];
        }

        $xml = $this->plainXml($content, $signed);

        if ($xml === null) {
            return [...$problems, ['code' => 'signature_unreadable', 'detail' => null]];
        }

        return [...$problems, ...$this->checkXml($xml)];
    }

    /**
     * @return list<array{code: string, detail: string|null}>
     */
    private function checkXml(string $xml): array
    {
        $previous = libxml_use_internal_errors(true);

        try {
            $document = new DOMDocument;

            if (! $document->loadXML($xml, LIBXML_NONET)) {
                $error = libxml_get_last_error();

                return [['code' => 'not_well_formed', 'detail' => $error === false ? null : trim($error->message)]];
            }
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }

        $problems = [];

        if ($document->documentElement?->localName !== 'FatturaElettronica') {
            return [['code' => 'not_fatturapa', 'detail' => null]];
        }

        foreach (array_slice($this->schema->errors($xml), 0, 10) as $error) {
            $problems[] = ['code' => 'schema', 'detail' => $error];
        }

        $xpath = new DOMXPath($document);
        $value = static fn (string $query): string => trim((string) $xpath->evaluate("string({$query})"));

        foreach ([
            'missing_transmitter_id' => '//*[local-name()="DatiTrasmissione"]/*[local-name()="IdTrasmittente"]/*[local-name()="IdCodice"]',
            'missing_progressive' => '//*[local-name()="DatiTrasmissione"]/*[local-name()="ProgressivoInvio"]',
            'missing_transmission_format' => '//*[local-name()="DatiTrasmissione"]/*[local-name()="FormatoTrasmissione"]',
        ] as $code => $query) {
            if ($value($query) === '') {
                $problems[] = ['code' => $code, 'detail' => null];
            }
        }

        return [...$problems, ...$this->checkSelfInvoice($value)];
    }

    /**
     * @param  callable(string): string  $value
     * @return list<array{code: string, detail: string|null}>
     */
    private function checkSelfInvoice(callable $value): array
    {
        $type = strtoupper($value('//*[local-name()="DatiGeneraliDocumento"]/*[local-name()="TipoDocumento"]'));

        if (! in_array($type, self::SelfInvoiceTypes, true)) {
            return [];
        }

        $buyer = $value('//*[local-name()="CessionarioCommittente"]//*[local-name()="IdFiscaleIVA"]/*[local-name()="IdCodice"]');
        $seller = $value('//*[local-name()="CedentePrestatore"]//*[local-name()="IdFiscaleIVA"]/*[local-name()="IdCodice"]');
        $problems = [];

        if ($buyer === '') {
            $problems[] = ['code' => 'self_invoice_buyer_vat', 'detail' => $type];
        }

        if (in_array($type, self::SameParty, true) && $buyer !== '' && $buyer !== $seller) {
            $problems[] = ['code' => 'self_invoice_same_party', 'detail' => $type];
        }

        return $problems;
    }

    /**
     * The XML to check: a P7M is opened, a plain or XAdES file is used as it is. Null when the envelope cannot be read.
     */
    private function plainXml(string $content, bool $signed): ?string
    {
        try {
            return $this->p7m->extract($content);
        } catch (Throwable) {
            return null;
        }
    }
}
