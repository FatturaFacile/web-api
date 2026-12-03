<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Support;

use App\Services\SwissQrBill\GeneratedQrBill;
use Modules\PrintDesigner\Domain\Enums\DocumentType;

/**
 * The data a template is rendered with: the nested document data the bindings read (`Document.Customer.Name`), the rows of the line-items and VAT tables,
 * the Swiss payment data and the recipient's language and country that decide the formats.
 */
final readonly class RenderDocument
{
    /**
     * @param  array<string, mixed>  $data  nested data (`Document`, `Company`, `Brand`, `Transport`, `Legal`, `Payment`, `Label`, `Payslip`)
     * @param  list<array<string, mixed>>  $lines  one nested row per line (`['Line' => [...]]`)
     * @param  list<array<string, mixed>>  $vatRows  one nested row per VAT rate (`['Vat' => [...]]`)
     */
    public function __construct(
        public DocumentType $documentType,
        public string $language,
        public ?string $country,
        public string $currency,
        public array $data,
        public array $lines = [],
        public array $vatRows = [],
        public ?GeneratedQrBill $qrBill = null,
        public string $title = 'document',
        public ?string $embeddedXml = null,
        public bool $sample = false,
    ) {}

    /** The same document in another language (the data keeps its own formats until rendering). */
    public function withLanguage(string $language): self
    {
        return new self($this->documentType, $language, $this->country, $this->currency, $this->data, $this->lines, $this->vatRows, $this->qrBill, $this->title, $this->embeddedXml, $this->sample);
    }
}
