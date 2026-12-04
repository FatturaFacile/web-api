<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use DOMDocument;
use DOMElement;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Models\OssReturn;
use Modules\InternationalTaxEngine\Models\OssReturnLine;

/**
 * Builds the XML of an OSS / IOSS return (schema oss-ioss-return-v1.xsd) and validates it against that schema.
 */
final class OssXmlBuilder
{
    public const string XML_NAMESPACE = 'urn:fatturafacile:oss:return:v1';

    public const string SCHEMA_VERSION = 'oss-ioss-return-v1';

    public function build(OssReturn $return, string $identificationNumber): string
    {
        $return->loadMissing('lines');

        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;

        $root = $document->createElementNS(self::XML_NAMESPACE, 'OssReturn');
        $root->setAttribute('version', '1.0');
        $document->appendChild($root);

        $header = $this->child($document, $root, 'Header');
        $this->text($document, $header, 'Scheme', $return->regime_type->value);
        $this->text($document, $header, 'IdentificationNumber', $identificationNumber);
        $this->text($document, $header, 'MemberStateOfIdentification', $return->member_state_of_identification);
        $period = $this->child($document, $header, 'Period');
        $this->text($document, $period, 'Year', substr($return->quarter_period, 0, 4));
        $this->text($document, $period, 'Quarter', substr($return->quarter_period, -1));
        $this->text($document, $period, 'StartDate', $return->period_start_date->toDateString());
        $this->text($document, $period, 'EndDate', $return->period_end_date->toDateString());
        $this->text($document, $header, 'Currency', 'EUR');
        $this->text($document, $header, 'GeneratedAt', now()->utc()->format('Y-m-d\TH:i:s\Z'));

        $supplies = $this->child($document, $root, 'Supplies');

        /** @var OssReturnLine $line */
        foreach ($return->lines as $line) {
            $supply = $this->child($document, $supplies, 'Supply');
            $this->text($document, $supply, 'ConsumptionMemberState', $line->country_iso2);
            $this->text($document, $supply, 'TaxCategory', $line->tax_category);
            $this->text($document, $supply, 'VatRate', number_format((float) $line->vat_rate_applied, 3, '.', ''));
            $this->text($document, $supply, 'TaxableAmount', number_format((float) $line->taxable_base_eur, 2, '.', ''));
            $this->text($document, $supply, 'VatAmount', number_format((float) $line->vat_amount_eur, 2, '.', ''));
            $this->text($document, $supply, 'DocumentCount', (string) $line->invoice_count);
        }

        $totals = $this->child($document, $root, 'Totals');
        $this->text($document, $totals, 'TaxableAmount', number_format((float) $return->total_taxable_base_eur, 2, '.', ''));
        $this->text($document, $totals, 'VatPayable', number_format((float) $return->total_oss_vat_payable_eur, 2, '.', ''));

        return (string) $document->saveXML();
    }

    /**
     * Schema errors of an XML document; empty when it is valid.
     *
     * @return list<string>
     */
    public function validate(string $xml): array
    {
        $schema = dirname(__DIR__, 3).'/resources/xsd/oss-ioss-return-v1.xsd';

        if (! is_file($schema)) {
            throw TaxEngineException::because('xsd_missing', [], 500);
        }

        $previous = libxml_use_internal_errors(true);
        libxml_clear_errors();

        $document = new DOMDocument;
        $loaded = $document->loadXML($xml);
        $valid = $loaded && $document->schemaValidate($schema);

        $errors = [];

        if (! $valid) {
            foreach (libxml_get_errors() as $error) {
                $errors[] = trim($error->message).' (line '.$error->line.')';
            }

            $errors = $errors === [] ? ['XML is not valid'] : $errors;
        }

        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        return $errors;
    }

    public function fileName(OssReturn $return): string
    {
        return sprintf('%s_%s_%s.xml', strtolower($return->regime_type->value), $return->member_state_of_identification, str_replace('-', '', $return->quarter_period));
    }

    private function child(DOMDocument $document, DOMElement $parent, string $name): DOMElement
    {
        $element = $document->createElementNS(self::XML_NAMESPACE, $name);
        $parent->appendChild($element);

        return $element;
    }

    private function text(DOMDocument $document, DOMElement $parent, string $name, string $value): void
    {
        $element = $document->createElementNS(self::XML_NAMESPACE, $name);
        $element->appendChild($document->createTextNode($value));
        $parent->appendChild($element);
    }
}
