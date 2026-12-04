<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use App\Contracts\PdfGenerator;
use DOMDocument;
use DOMElement;
use Illuminate\Support\Collection;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRun;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingRunLine;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingMath;
use Modules\SupplierPortal\SelfBilling\Support\SelfBillingParty;
use Modules\SwissFiscal\Domain\Exceptions\SwissFiscalException;
use Modules\SwissFiscal\Domain\Services\PaymentReference;

/**
 * The human readable side of a self-billed document: a structured representation (stored as JSON next to the files) and
 * the PDF printed from it. The Swiss document carries the wording of the credit procedure (Gutschriftsverfahren) in the
 * language of the supplier; the Italian one is a courtesy copy of the FatturaPA file. All wording comes from
 * lang/{it,de,fr,en}/self_billing.php; the amounts printed are the ones stored on the run, the VAT rates are the ones of
 * the lines (checked against the configured rates before the document is generated).
 */
final readonly class SelfBillingDocumentRenderer
{
    public function __construct(private PdfGenerator $pdf) {}

    /**
     * @param  Collection<int, SelfBillingRunLine>  $lines
     * @return array<string, mixed>
     */
    public function structured(SelfBillingRun $run, SelfBillingAgreement $agreement, Collection $lines, SelfBillingParty $supplier, SelfBillingParty $company, string $language): array
    {
        $isSwiss = $run->fiscal_regime === 'CH';
        $signed = $agreement->acceptance_signed_on ?? $agreement->accepted_at;
        $payment = $isSwiss ? $this->swissPayment($run, $agreement, $supplier) : ['reference_type' => null, 'reference' => null, 'iban' => $supplier->iban, 'qr_iban' => null];

        return [
            'document_kind' => $isSwiss ? 'SELF_BILLING_CREDIT_NOTE' : 'SELF_BILLING_INVOICE',
            'procedure' => $isSwiss ? 'GUTSCHRIFTSVERFAHREN' : 'FATTURAZIONE_PER_CONTO_DEL_FORNITORE',
            'fiscal_regime' => $run->fiscal_regime,
            'document_type' => $run->document_type,
            'number' => $run->document_number,
            'date' => $run->document_date?->toDateString(),
            'currency' => $run->currency,
            'language' => $language,
            'period' => ['from' => $run->period_from->toDateString(), 'to' => $run->period_to->toDateString()],
            'performance_date' => $lines->max(static fn (SelfBillingRunLine $line): ?string => $line->performance_date?->toDateString()),
            'agreement' => ['number' => $agreement->agreement_number, 'signed_on' => $signed?->toDateString()],
            'legal' => [
                'article' => $isSwiss ? (string) config('self_billing.ch.legal_article') : null,
                'statement' => $this->statement($isSwiss, $agreement, $supplier, $company, $signed?->format('d.m.Y') ?? '', (string) config('self_billing.ch.legal_article'), $language),
            ],
            'supplier' => $supplier->toArray(),
            'issuer' => $company->toArray(),
            'lines' => $lines->map(static fn (SelfBillingRunLine $line): array => [
                'line_number' => $line->line_number,
                'reference' => $line->source_reference,
                'description' => $line->description,
                'performance_date' => $line->performance_date?->toDateString(),
                'quantity' => SelfBillingMath::plain($line->quantity, 4),
                'uom' => $line->uom,
                'unit_price' => SelfBillingMath::plain($line->unit_price, 4),
                'net_amount' => SelfBillingMath::amount($line->net_amount),
                'vat_rate' => SelfBillingMath::rate($line->vat_rate),
                'vat_nature' => $line->vat_nature,
            ])->values()->all(),
            'vat_breakdown' => $run->vat_breakdown ?? [],
            'totals' => ['net' => SelfBillingMath::amount($run->total_net), 'tax' => SelfBillingMath::amount($run->total_tax), 'gross' => SelfBillingMath::amount($run->total_gross)],
            'payment' => $payment + ['due_date' => $run->payment_due_date?->toDateString()],
        ];
    }

    /**
     * @param  array<string, mixed>  $document  the structured representation
     */
    public function pdf(array $document): string
    {
        $language = (string) $document['language'];
        $regime = (string) $document['fiscal_regime'];
        $labels = trans('self_billing.document', [], $language);
        $format = fn (string $amount): string => $this->money($amount, $regime, $language);

        return $this->pdf->render('self-billing::credit-document', [
            'doc' => $document,
            'labels' => is_array($labels) ? $labels : [],
            'isSwiss' => $regime === 'CH',
            'title' => trans($regime === 'CH' ? 'self_billing.document.ch_title' : 'self_billing.document.it_title', [], $language),
            'money' => $format,
            'date' => fn (?string $date): string => $date === null ? '' : $this->date($date, $regime),
            'rate' => fn (string $rate): string => Decimal::formatRate($rate).' %',
        ]);
    }

    /**
     * The structured representation as an XML document (root SelfBillingDocument, one element per field, repeated rows as
     * Line and VatRate elements), for systems that exchange the Swiss credit document as XML.
     *
     * @param  array<string, mixed>  $document
     */
    public function structuredXml(array $document): string
    {
        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $root = $dom->createElement('SelfBillingDocument');
        $dom->appendChild($root);
        $this->appendValue($dom, $root, $document);

        return (string) $dom->saveXML();
    }

    /**
     * @param  array<array-key, mixed>  $values
     */
    private function appendValue(DOMDocument $dom, DOMElement $parent, array $values): void
    {
        foreach ($values as $key => $value) {
            if (is_array($value) && array_is_list($value)) {
                $row = $key === 'lines' ? 'Line' : ($key === 'vat_breakdown' ? 'VatRate' : 'Item');
                $container = $dom->createElement($this->elementName((string) $key));
                $parent->appendChild($container);

                foreach ($value as $item) {
                    $child = $dom->createElement($row);
                    $container->appendChild($child);
                    is_array($item) ? $this->appendValue($dom, $child, $item) : $child->appendChild($dom->createTextNode((string) $item));
                }

                continue;
            }

            $element = $dom->createElement($this->elementName((string) $key));
            $parent->appendChild($element);

            if (is_array($value)) {
                $this->appendValue($dom, $element, $value);
            } elseif ($value !== null) {
                $element->appendChild($dom->createTextNode(is_bool($value) ? ($value ? 'true' : 'false') : (string) $value));
            }
        }
    }

    private function elementName(string $key): string
    {
        return str_replace(' ', '', ucwords(str_replace('_', ' ', $key)));
    }

    /**
     * Payment data of the Swiss document: a QR reference when the supplier has a QR-IBAN, else an ISO 11649 creditor
     * reference when it has an IBAN, else no reference. The reference is derived from the agreement and the sequence
     * number, so it is the same every time the document is regenerated.
     *
     * @return array{reference_type: string|null, reference: string|null, iban: string|null, qr_iban: string|null}
     */
    public function swissPayment(SelfBillingRun $run, SelfBillingAgreement $agreement, SelfBillingParty $supplier): array
    {
        $base = str_pad((string) $run->sequence_year, 4, '0', STR_PAD_LEFT)
            .str_pad((string) crc32((string) $agreement->id), 10, '0', STR_PAD_LEFT)
            .str_pad((string) $run->sequence_number, 6, '0', STR_PAD_LEFT);

        try {
            if ($supplier->qrIban !== null) {
                return ['reference_type' => 'QRR', 'reference' => PaymentReference::qrReference($base), 'iban' => $supplier->iban, 'qr_iban' => $this->compact($supplier->qrIban)];
            }

            if ($supplier->iban !== null) {
                return ['reference_type' => 'SCOR', 'reference' => PaymentReference::creditorReference($base), 'iban' => $this->compact($supplier->iban), 'qr_iban' => null];
            }
        } catch (SwissFiscalException) {
            // A reference that cannot be built is left out: the document is still valid, it just carries no reference.
        }

        return ['reference_type' => null, 'reference' => null, 'iban' => $supplier->iban, 'qr_iban' => null];
    }

    private function statement(bool $isSwiss, SelfBillingAgreement $agreement, SelfBillingParty $supplier, SelfBillingParty $company, string $signed, string $article, string $language): string
    {
        return trans($isSwiss ? 'self_billing.document.ch_statement' : 'self_billing.document.it_statement', [
            'article' => $article,
            'issuer' => $company->name,
            'supplier' => $supplier->name,
            'agreement' => $agreement->agreement_number,
            'date' => $signed,
        ], $language);
    }

    private function money(string $amount, string $regime, string $language): string
    {
        $grouped = Decimal::formatGrouped($amount);

        if ($regime === 'CH') {
            return str_replace(',', "'", $grouped);
        }

        return $language === 'en' ? $grouped : strtr($grouped, [',' => '.', '.' => ',']);
    }

    private function date(string $date, string $regime): string
    {
        return $regime === 'CH' ? date('d.m.Y', (int) strtotime($date)) : date('d/m/Y', (int) strtotime($date));
    }

    private function compact(string $value): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', $value));
    }
}
