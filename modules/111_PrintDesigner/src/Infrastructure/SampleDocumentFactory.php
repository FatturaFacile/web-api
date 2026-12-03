<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Infrastructure;

use App\Services\SwissQrBill\GeneratedQrBill;
use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;
use Sprain\SwissQrBill\DataGroup\Element\AdditionalInformation;
use Sprain\SwissQrBill\DataGroup\Element\CreditorInformation;
use Sprain\SwissQrBill\DataGroup\Element\PaymentAmountInformation;
use Sprain\SwissQrBill\DataGroup\Element\PaymentReference;
use Sprain\SwissQrBill\DataGroup\Element\StructuredAddress;
use Sprain\SwissQrBill\QrBill;
use Sprain\SwissQrBill\QrCode\QrCode;

/**
 * Realistic localised sample data for the designer preview: an Italian, Swiss (German, French) or English speaking recipient with the formats that
 * recipient reads. The sample company has a Swiss QR-IBAN, so the payment part of the sample invoice is a valid Swiss QR-bill.
 */
final class SampleDocumentFactory
{
    private const string QR_IBAN = 'CH4431999123000889012';

    private const string QR_REFERENCE = '210000000003139471430009017';

    /** Recipient country and currency of the sample of each language. */
    private const array RECIPIENTS = [
        'it' => ['IT', 'EUR', 'Rossi Costruzioni S.r.l.', 'Via Roma', '12', '20121', 'Milano', 'IT01234567890', 'RSSMRA80A01H501U', 'ABC1234', 'rossi@pec.example.it'],
        'de' => ['CH', 'CHF', 'Müller Handels AG', 'Bahnhofstrasse', '21', '8001', 'Zürich', 'CHE-123.456.789 MWST', null, null, null],
        'fr' => ['CH', 'CHF', 'Dubois Services SA', 'Rue du Rhône', '8', '1204', 'Genève', 'CHE-987.654.321 TVA', null, null, null],
        'en' => ['IE', 'EUR', 'Murphy Trading Ltd', 'Main Street', '4', 'D02 X285', 'Dublin', 'IE6388047V', null, null, null],
    ];

    public function __construct(private readonly BrandAssets $brands, private readonly DocumentDataBuilder $builder) {}

    public function make(DocumentType $type, string $language, ?TenantLetterheadProfile $brand = null, int $lineCount = 4): RenderDocument
    {
        $language = array_key_exists($language, self::RECIPIENTS) ? $language : 'it';
        [$country, $currency, $name, $street, $number, $zip, $city, $vat, $taxCode, $sdi, $pec] = self::RECIPIENTS[$language];

        $lines = $this->lines($type, max(1, $lineCount));
        $net = round(array_sum(array_map(static fn (array $row): float => (float) ($row['Line']['Total'] ?? 0), $lines)), 2);
        $tax = round($net * 0.22, 2);
        $gross = round($net + $tax, 2);
        $qrBill = $this->qrBill($currency, $gross, $name, $street, $number, $zip, $city, $country);
        $company = [
            'Name' => 'Muster AG', 'VatNumber' => 'CHE-100.200.300 MWST', 'Address' => 'Via Nassa 5', 'Zip' => '6900', 'City' => 'Lugano', 'Country' => 'CH',
            'Phone' => '+41 91 000 00 00', 'Email' => 'info@muster.example',
        ];

        $data = [
            'Document' => [
                'Number' => '2026-0042', 'Date' => '2026-12-01', 'DueDate' => '2026-12-31', 'Type' => $type->value, 'Currency' => $currency, 'Language' => $language,
                'Notes' => null, 'Reference' => '2026-0042', 'SplitPayment' => false, 'StampDuty' => false, 'ReverseCharge' => false,
                'Customer' => [
                    'Name' => $name, 'VatNumber' => $vat, 'TaxCode' => $taxCode, 'SdiCode' => $sdi, 'Pec' => $pec, 'Address' => $street.' '.$number, 'Zip' => $zip,
                    'City' => $city, 'Country' => $country, 'Email' => 'info@customer.example',
                ],
                'Totals' => [
                    'Net' => $net, 'Discount' => 0.0, 'Tax' => $tax, 'GrandTotal' => $gross, 'StampDutyAmount' => 0.0, 'WithholdingAmount' => 0.0, 'AmountDue' => $gross,
                ],
                'Payment' => ['Method' => 'Bank transfer', 'Terms' => '30', 'Iban' => 'CH9300762011623852957', 'Reference' => '2026-0042'],
            ],
            'Company' => $company,
            'Brand' => $this->brands->data($brand, 'Muster AG') + ['IbanChf' => 'CH9300762011623852957', 'QrIban' => self::QR_IBAN],
            'Legal' => $this->builder->legal($language),
            'Payment' => ['QrBill' => $qrBill->payload, 'Qr' => $qrBill->payload],
            'Transport' => [
                'Reason' => 'Vendita', 'GoodsAppearance' => 'Scatole di cartone', 'PackagesCount' => 6, 'GrossWeight' => 128.5, 'NetWeight' => 120.0,
                'StartDateTime' => '2026-12-01 09:30:00', 'Port' => 'Franco', 'Carrier' => 'Trasporti Veloci S.r.l.', 'LicensePlate' => 'AB123CD',
                'DestinationAddress' => $street.' '.$number.', '.$zip.' '.$city,
            ],
            'Label' => [
                'Sku' => 'SKU-48213', 'Description' => 'Pallet Euro EPAL 1200x800', 'Barcode' => '0123456789012', 'Quantity' => 24, 'ShipToName' => $name,
                'ShipToAddress' => $street.' '.$number.', '.$zip.' '.$city, 'TrackingCode' => 'TRK0042000123',
            ],
            'Payslip' => [
                'EmployeeName' => 'Giulia Bianchi', 'EmployeeCode' => 'E-0173', 'Period' => '2026-11', 'Gross' => 3250.0, 'Deductions' => 842.35, 'Net' => 2407.65,
                'PaymentDate' => '2026-12-10',
            ],
        ];

        return new RenderDocument($type, $language, $country, $currency, $data, $lines, $this->vatRows($net, $tax), $qrBill, 'sample-'.$type->value, null, true);
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function lines(DocumentType $type, int $count): array
    {
        $catalog = [
            ['Servizio di consulenza / Consulting service', 'h', 8.0, 95.0],
            ['Licenza software annuale / Annual software licence', 'pz', 1.0, 1200.0],
            ['Installazione e configurazione / Setup', 'h', 4.0, 85.0],
            ['Materiale di consumo / Consumables', 'pz', 25.0, 3.4],
            ['Trasporto / Transport', 'pz', 1.0, 45.0],
            ['Assistenza tecnica / Technical support', 'h', 2.5, 70.0],
        ];
        $rows = [];

        for ($i = 0; $i < $count; $i++) {
            [$description, $unit, $quantity, $price] = $catalog[$i % count($catalog)];
            $rows[] = ['Line' => [
                'Position' => $i + 1, 'Description' => $description.($i >= count($catalog) ? ' #'.($i + 1) : ''), 'Quantity' => $quantity, 'Unit' => $unit,
                'UnitPrice' => $type === DocumentType::DELIVERY_NOTE_DDT ? null : $price, 'TaxRate' => 22.0, 'Discount' => 0.0,
                'Total' => round($quantity * $price, 2), 'Natura' => null, 'Batch' => 'L'.str_pad((string) (1000 + $i), 5, '0', STR_PAD_LEFT),
            ]];
        }

        return $rows;
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function vatRows(float $net, float $tax): array
    {
        return [['Vat' => ['Description' => '22%', 'Rate' => 22.0, 'Taxable' => $net, 'Tax' => $tax, 'Natura' => null]]];
    }

    private function qrBill(string $currency, float $amount, string $name, string $street, string $number, string $zip, string $city, string $country): GeneratedQrBill
    {
        $bill = QrBill::create();
        $bill->setCreditor(StructuredAddress::createWithStreet('Muster AG', 'Via Nassa', '5', '6900', 'Lugano', 'CH'));
        $bill->setCreditorInformation(CreditorInformation::create(self::QR_IBAN));
        $bill->setPaymentAmountInformation(PaymentAmountInformation::create($currency, $amount));
        $debtor = $country === 'CH' || $country === 'IT' || $country === 'IE'
            ? StructuredAddress::createWithStreet($this->ascii($name), $this->ascii($street), $number, preg_replace('/\s+/', '', $zip) ?? $zip, $this->ascii($city), $country)
            : null;

        if ($debtor !== null) {
            $bill->setUltimateDebtor($debtor);
        }

        $bill->setPaymentReference(PaymentReference::create(PaymentReference::TYPE_QR, self::QR_REFERENCE));
        $bill->setAdditionalInformation(AdditionalInformation::create('Invoice 2026-0042'));

        $code = $bill->getQrCode();

        return new GeneratedQrBill(
            payload: $code->getText(),
            svg: $code->getAsString(QrCode::FILE_FORMAT_SVG),
            pngDataUri: $code->getDataUri(QrCode::FILE_FORMAT_PNG),
            referenceType: 'QRR',
            reference: self::QR_REFERENCE,
            formattedReference: trim(strrev(chunk_split(strrev(self::QR_REFERENCE), 5, ' '))),
            iban: self::QR_IBAN,
            formattedIban: trim(chunk_split(self::QR_IBAN, 4, ' ')),
            currency: $currency,
            amount: $amount,
            formattedAmount: number_format($amount, 2, '.', ' '),
            creditorLines: ['Muster AG', 'Via Nassa 5', '6900 Lugano'],
            debtorLines: $debtor === null ? null : [$this->ascii($name), $this->ascii($street).' '.$number, $zip.' '.$this->ascii($city)],
            message: 'Invoice 2026-0042',
        );
    }

    /** The Swiss QR code accepts a limited character set: the sample names stay inside it. */
    private function ascii(string $value): string
    {
        return strtr($value, ['ü' => 'ue', 'Ü' => 'Ue', 'é' => 'e', 'è' => 'e', 'ô' => 'o']);
    }
}
