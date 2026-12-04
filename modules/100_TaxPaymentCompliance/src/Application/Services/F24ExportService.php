<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\TaxPaymentCompliance\Domain\Enums\F24Status;
use Modules\TaxPaymentCompliance\Domain\Enums\TransmissionChannel;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Infrastructure\F24TelematicFlowBuilder;
use Modules\TaxPaymentCompliance\Models\ItalianF24TaxDelegation;

/**
 * Export package of a validated F24 (ministerial layout PDF and the CBI or Agenzia delle Entrate / Entratel telematic flow) and registration of the
 * quietanza: the receipt (PDF, text or XML) is stored, its protocol number and payment date are taken from the form or read from the receipt, the delegation
 * becomes paid reconciled and the bank settlement is posted.
 */
final readonly class F24ExportService
{
    public function __construct(
        private F24DelegationService $f24,
        private F24TelematicFlowBuilder $flows,
        private PdfGenerator $pdf,
        private TaxPaymentDictionary $dictionary,
        private TaxLedgerPoster $poster,
        private TaxpayerProfileService $profiles,
        private TenantContext $tenantContext,
    ) {}

    public function export(string $id, ?string $locale): ItalianF24TaxDelegation
    {
        $f24 = $this->f24->find($id);

        if ($f24->status === F24Status::Draft) {
            throw TaxPaymentRuleViolation::because('F24_NOT_VALIDATED', [], 409);
        }

        if ($f24->status === F24Status::PaidReconciled) {
            throw TaxPaymentRuleViolation::because('F24_ALREADY_RECONCILED', [], 409);
        }

        $issues = $this->f24->issues($f24);

        if ($issues !== []) {
            throw TaxPaymentRuleViolation::because('F24_VALIDATION_FAILED', ['count' => count($issues), 'issues' => $issues]);
        }

        $snapshot = $this->f24->snapshot($f24);
        $now = CarbonImmutable::now();
        $isEntratel = $f24->transmission_channel === TransmissionChannel::AdeF24Entratel;
        $content = $isEntratel
            ? $this->flows->entratel($snapshot, $now, (string) ($this->profiles->current()->fiscal_code ?? $f24->taxpayer_fiscal_code))
            : $this->flows->cbi($snapshot, $now);
        $pdfPath = $this->directory().'/'.$f24->id.'.pdf';

        Storage::disk('local')->put($pdfPath, $this->pdf->render('tax-payments::f24', $this->view($f24, $snapshot, $locale)));

        $f24->update([
            'pdf_path' => $pdfPath,
            'telematic_file_name' => sprintf('%s_%s.%s', $f24->reference, $isEntratel ? 'ENTRATEL' : 'CBI', $isEntratel ? 'F24' : 'CBI'),
            'telematic_file_content' => $content,
            'telematic_file_hash' => hash('sha256', $content),
            'status' => F24Status::Exported,
            'exported_at' => $now,
        ]);

        return $f24->refresh()->load('lines');
    }

    /**
     * @return array{content: string, file_name: string, mime: string}
     */
    public function download(string $id, string $kind): array
    {
        $f24 = $this->f24->find($id);

        if ($kind === 'pdf') {
            if ($f24->pdf_path === null || ! Storage::disk('local')->exists($f24->pdf_path)) {
                throw TaxPaymentRuleViolation::because('PDF_UNAVAILABLE', [], 404);
            }

            return ['content' => (string) Storage::disk('local')->get($f24->pdf_path), 'file_name' => $f24->reference.'.pdf', 'mime' => 'application/pdf'];
        }

        if ($kind === 'quietanza') {
            if ($f24->quietanza_pdf_path === null || ! Storage::disk('local')->exists($f24->quietanza_pdf_path)) {
                throw TaxPaymentRuleViolation::because('PDF_UNAVAILABLE', [], 404);
            }

            return ['content' => (string) Storage::disk('local')->get($f24->quietanza_pdf_path), 'file_name' => $f24->reference.'-quietanza.pdf', 'mime' => 'application/pdf'];
        }

        if ($f24->telematic_file_content === null) {
            throw TaxPaymentRuleViolation::because('F24_NOT_EXPORTED', [], 409);
        }

        return ['content' => (string) $f24->telematic_file_content, 'file_name' => (string) $f24->telematic_file_name, 'mime' => 'text/plain'];
    }

    /**
     * @param  array{protocol_number?: string|null, paid_on?: string|null}  $data
     */
    public function reconcile(string $id, array $data, ?UploadedFile $receipt, ?string $locale): ItalianF24TaxDelegation
    {
        $f24 = $this->f24->find($id);

        if ($f24->status === F24Status::PaidReconciled) {
            throw TaxPaymentRuleViolation::because('F24_ALREADY_RECONCILED', [], 409);
        }

        if ($f24->status !== F24Status::Exported) {
            throw TaxPaymentRuleViolation::because('F24_NOT_EXPORTED', [], 409);
        }

        $parsed = $receipt === null ? [] : $this->parseReceipt((string) file_get_contents($receipt->getRealPath()));
        $protocol = (string) ($data['protocol_number'] ?? $parsed['protocol'] ?? '');
        $paidOn = (string) ($data['paid_on'] ?? $parsed['paid_on'] ?? '');

        if ($protocol === '' || $paidOn === '') {
            throw TaxPaymentRuleViolation::because('QUIETANZA_INCOMPLETE');
        }

        return DB::transaction(function () use ($f24, $receipt, $protocol, $paidOn, $locale): ItalianF24TaxDelegation {
            $path = null;

            if ($receipt !== null) {
                $path = $this->directory().'/'.$f24->id.'-quietanza.'.($receipt->getClientOriginalExtension() ?: 'pdf');
                Storage::disk('local')->put($path, (string) file_get_contents($receipt->getRealPath()));
            }

            $entry = $this->poster->postPayment($f24, $paidOn, $locale);
            $f24->update(['quietanza_pdf_path' => $path, 'quietanza_protocol_number' => $protocol, 'quietanza_paid_on' => $paidOn, 'payment_journal_entry_id' => $entry->id, 'status' => F24Status::PaidReconciled]);

            return $f24->refresh()->load('lines');
        });
    }

    /**
     * Reads the protocol number and payment date out of a text or XML receipt; a binary PDF yields nothing and the values are keyed in by the user.
     *
     * @return array{protocol?: string, paid_on?: string}
     */
    public function parseReceipt(string $content): array
    {
        $text = (string) preg_replace('/\s+/', ' ', strip_tags($content));
        $result = [];

        if (preg_match('/protocollo(?: telematico)?\s*[:=\-]?\s*([0-9]{10,}(?:\/[0-9]+)?)/i', $text, $match) === 1) {
            $result['protocol'] = $match[1];
        }

        if (preg_match('/(\d{2})[\/.\-](\d{2})[\/.\-](\d{4})/', $text, $match) === 1 && checkdate((int) $match[2], (int) $match[1], (int) $match[3])) {
            $result['paid_on'] = sprintf('%s-%s-%s', $match[3], $match[2], $match[1]);
        } elseif (preg_match('/(\d{4})-(\d{2})-(\d{2})/', $text, $match) === 1 && checkdate((int) $match[2], (int) $match[3], (int) $match[1])) {
            $result['paid_on'] = $match[0];
        }

        return $result;
    }

    /**
     * @param  array<string, mixed>  $snapshot
     * @return array<string, mixed>
     */
    private function view(ItalianF24TaxDelegation $f24, array $snapshot, ?string $locale): array
    {
        $sections = [];

        foreach ($snapshot['lines'] as $line) {
            $key = (string) $line['section'];
            $sections[$key] ??= ['key' => $key, 'lines' => [], 'debit' => 0, 'credit' => 0];
            $sections[$key]['lines'][] = [
                'entity_code' => $line['entity_code'], 'tax_code' => $line['tax_code'], 'installment' => $line['installment'], 'reference_number' => $line['reference_number'], 'year' => $line['year'],
                'debit' => $line['debit_cents'] > 0 ? Cents::format($line['debit_cents']) : '', 'credit' => $line['credit_cents'] > 0 ? Cents::format($line['credit_cents']) : '',
            ];
            $sections[$key]['debit'] += $line['debit_cents'];
            $sections[$key]['credit'] += $line['credit_cents'];
        }

        foreach ($sections as &$section) {
            $section['debit'] = Cents::format($section['debit']);
            $section['credit'] = Cents::format($section['credit']);
        }

        return [
            'text' => $this->dictionary->phrases($locale, ''),
            'f24' => $snapshot,
            'channel' => $this->dictionary->text($locale, 'TAXPAY.V.channel.'.$f24->transmission_channel->value),
            'sections' => array_values($sections),
            'totals' => ['debit' => Cents::format($snapshot['total_debit']), 'credit' => Cents::format($snapshot['total_credit']), 'net' => Cents::format($snapshot['total_debit'] - $snapshot['total_credit'])],
        ];
    }

    private function directory(): string
    {
        return 'tax-payments/'.$this->tenantContext->getTenantId();
    }
}
