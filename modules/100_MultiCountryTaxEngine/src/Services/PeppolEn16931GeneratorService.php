<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Services;

use DOMDocument;

final class PeppolEn16931GeneratorService
{
    /**
     * Generates a Peppol BIS Billing 3.0 (UBL 2.1 / EN 16931) compliant XML invoice.
     *
     * @param  array<string, mixed>  $invoiceData
     * @param  array<string, mixed>  $taxResolution
     * @return array{xml: string, sha256_hash: string, profile_id: string}
     */
    public function generate(array $invoiceData, array $taxResolution): array
    {
        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;

        $root = $dom->createElementNS('urn:oasis:names:specification:ubl:schema:xsd:Invoice-2', 'Invoice');
        $root->setAttribute('xmlns:cac', 'urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2');
        $root->setAttribute('xmlns:cbc', 'urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2');
        $dom->appendChild($root);

        $customizationId = 'urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0';
        $profileId = 'urn:fdc:peppol.eu:2017:poacc:billing:01:1.0';

        $root->appendChild($dom->createElement('cbc:CustomizationID', $customizationId));
        $root->appendChild($dom->createElement('cbc:ProfileID', $profileId));
        $root->appendChild($dom->createElement('cbc:ID', (string) ($invoiceData['invoice_number'] ?? 'INV-001')));
        $root->appendChild($dom->createElement('cbc:IssueDate', (string) ($invoiceData['issue_date'] ?? date('Y-m-d'))));
        $root->appendChild($dom->createElement('cbc:InvoiceTypeCode', '380'));

        $currency = (string) ($invoiceData['currency_code'] ?? 'EUR');
        $root->appendChild($dom->createElement('cbc:DocumentCurrencyCode', $currency));

        if (! empty($taxResolution['supply_date'])) {
            $invoicePeriod = $dom->createElement('cac:InvoicePeriod');
            $invoicePeriod->appendChild($dom->createElement('cbc:StartDate', (string) $taxResolution['supply_date']));
            $invoicePeriod->appendChild($dom->createElement('cbc:EndDate', (string) $taxResolution['supply_date']));
            $root->appendChild($invoicePeriod);
        }

        // TaxTotal
        $taxTotal = $dom->createElement('cac:TaxTotal');
        $taxAmountEl = $dom->createElement('cbc:TaxAmount', number_format((float) $taxResolution['tax_amount'], 2, '.', ''));
        $taxAmountEl->setAttribute('currencyID', $currency);
        $taxTotal->appendChild($taxAmountEl);

        $taxSubtotal = $dom->createElement('cac:TaxSubtotal');
        $taxableEl = $dom->createElement('cbc:TaxableAmount', number_format((float) $taxResolution['net_amount'], 2, '.', ''));
        $taxableEl->setAttribute('currencyID', $currency);
        $taxSubtotal->appendChild($taxableEl);

        $subTaxEl = $dom->createElement('cbc:TaxAmount', number_format((float) $taxResolution['tax_amount'], 2, '.', ''));
        $subTaxEl->setAttribute('currencyID', $currency);
        $taxSubtotal->appendChild($subTaxEl);

        $taxCategory = $dom->createElement('cac:TaxCategory');
        $taxCategory->appendChild($dom->createElement('cbc:ID', (string) $taxResolution['uncl5305_category_code']));
        $taxCategory->appendChild($dom->createElement('cbc:Percent', number_format((float) $taxResolution['rate_percentage'], 2, '.', '')));

        if (! empty($taxResolution['vatex_code'])) {
            $taxCategory->appendChild($dom->createElement('cbc:TaxExemptionReasonCode', (string) $taxResolution['vatex_code']));
        }
        if (! empty($taxResolution['legal_reference'])) {
            $taxCategory->appendChild($dom->createElement('cbc:TaxExemptionReason', (string) $taxResolution['legal_reference']));
        }

        $taxScheme = $dom->createElement('cac:TaxScheme');
        $taxScheme->appendChild($dom->createElement('cbc:ID', 'VAT'));
        $taxCategory->appendChild($taxScheme);
        $taxSubtotal->appendChild($taxCategory);
        $taxTotal->appendChild($taxSubtotal);
        $root->appendChild($taxTotal);

        // LegalMonetaryTotal
        $monetaryTotal = $dom->createElement('cac:LegalMonetaryTotal');
        $lineExt = $dom->createElement('cbc:LineExtensionAmount', number_format((float) $taxResolution['net_amount'], 2, '.', ''));
        $lineExt->setAttribute('currencyID', $currency);
        $monetaryTotal->appendChild($lineExt);

        $taxExcl = $dom->createElement('cbc:TaxExclusiveAmount', number_format((float) $taxResolution['net_amount'], 2, '.', ''));
        $taxExcl->setAttribute('currencyID', $currency);
        $monetaryTotal->appendChild($taxExcl);

        $taxIncl = $dom->createElement('cbc:TaxInclusiveAmount', number_format((float) $taxResolution['gross_amount'], 2, '.', ''));
        $taxIncl->setAttribute('currencyID', $currency);
        $monetaryTotal->appendChild($taxIncl);

        $payable = $dom->createElement('cbc:PayableAmount', number_format((float) $taxResolution['gross_amount'], 2, '.', ''));
        $payable->setAttribute('currencyID', $currency);
        $monetaryTotal->appendChild($payable);
        $root->appendChild($monetaryTotal);

        $xml = $dom->saveXML() ?: '';

        return [
            'xml' => $xml,
            'sha256_hash' => hash('sha256', $xml),
            'profile_id' => $profileId,
        ];
    }
}
