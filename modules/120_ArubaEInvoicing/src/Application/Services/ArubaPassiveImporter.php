<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use App\Actions\Purchases\ProcessIncomingInvoiceWebhook;
use App\Models\EiInboundLog;
use App\Models\Tenant;
use DOMDocument;
use DOMXPath;
use Illuminate\Validation\ValidationException;
use InvalidArgumentException;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;
use Modules\SDI\Services\P7mExtractor;
use Modules\SDI\Services\SdiInboundProcessor;

/**
 * Passive cycle: turns a FatturaPA received through Aruba into a supplier invoice of the tenant. The original XML or P7M is kept with the ledger row.
 * The import is idempotent: the same file read again (sync, callback, retry) never creates a second supplier invoice.
 */
final class ArubaPassiveImporter
{
    public const string Imported = 'imported';

    public const string Duplicate = 'duplicate';

    public const string Failed = 'failed';

    public function __construct(
        private readonly ProcessIncomingInvoiceWebhook $incoming,
        private readonly P7mExtractor $p7m,
        private readonly ArubaFileStore $files,
    ) {}

    /**
     * @return string one of self::Imported, self::Duplicate, self::Failed
     */
    public function import(Tenant $tenant, ArubaTransmission $transmission, string $content): string
    {
        if ($transmission->xml_path === null || ! $this->files->exists($transmission->xml_path)) {
            $transmission->forceFill(['xml_path' => $this->files->put($tenant->id, 'in', $transmission->filename, $content)])->save();
        }

        $fingerprint = SdiInboundProcessor::invoiceFingerprint('aruba', $transmission->aruba_id ?? $transmission->filename);

        if (EiInboundLog::query()->where('fingerprint', $fingerprint)->exists()) {
            $transmission->forceFill(['imported_at' => $transmission->imported_at ?? now()])->save();

            return self::Duplicate;
        }

        try {
            $xml = $this->p7m->extract($content);
            $this->fillSummary($transmission, $xml);
            $results = $this->incoming->execute($tenant, $xml, $transmission->filename, 'aruba', $fingerprint);
        } catch (InvalidArgumentException|ValidationException $e) {
            $payload = (array) $transmission->payload;
            $payload['import_error'] = mb_substr($e->getMessage(), 0, 500);
            $transmission->forceFill(['payload' => $payload])->save();

            return self::Failed;
        }

        $payload = (array) $transmission->payload;
        unset($payload['import_error']);

        $transmission->forceFill([
            'passive_invoice_id' => isset($results[0]) ? $results[0]['invoice']->id : null,
            'imported_at' => now(),
            'payload' => $payload,
        ])->save();

        return self::Imported;
    }

    /**
     * Data of the list (supplier, number, date, total) for the invoices that arrived by callback, where Aruba sends the file only.
     */
    private function fillSummary(ArubaTransmission $transmission, string $xml): void
    {
        $previous = libxml_use_internal_errors(true);

        try {
            $document = new DOMDocument;

            if (! $document->loadXML($xml, LIBXML_NONET)) {
                return;
            }

            $xpath = new DOMXPath($document);
            $text = static fn (string $query): ?string => ($value = trim((string) $xpath->evaluate("string({$query})"))) === '' ? null : $value;
            $date = $text('(//*[local-name()="DatiGeneraliDocumento"]/*[local-name()="Data"])[1]');

            $transmission->fill([
                'sender_description' => $transmission->sender_description ?? $text('(//*[local-name()="CedentePrestatore"]//*[local-name()="Denominazione"])[1]')
                    ?? trim(($text('(//*[local-name()="CedentePrestatore"]//*[local-name()="Nome"])[1]') ?? '').' '.($text('(//*[local-name()="CedentePrestatore"]//*[local-name()="Cognome"])[1]') ?? '')),
                'sender_vat_code' => $transmission->sender_vat_code ?? $text('(//*[local-name()="CedentePrestatore"]//*[local-name()="IdFiscaleIVA"]/*[local-name()="IdCodice"])[1]'),
                'sender_fiscal_code' => $transmission->sender_fiscal_code ?? $text('(//*[local-name()="CedentePrestatore"]//*[local-name()="CodiceFiscale"])[1]'),
                'invoice_number' => $transmission->invoice_number ?? $text('(//*[local-name()="DatiGeneraliDocumento"]/*[local-name()="Numero"])[1]'),
                'invoice_date' => $transmission->invoice_date ?? ($date !== null && strtotime($date) !== false ? $date : null),
                'total_document' => $transmission->total_document ?? $text('(//*[local-name()="ImportoTotaleDocumento"])[1]'),
                'doc_type' => $transmission->doc_type ?? $text('(//*[local-name()="DatiGeneraliDocumento"]/*[local-name()="TipoDocumento"])[1]'),
            ])->save();
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }
}
