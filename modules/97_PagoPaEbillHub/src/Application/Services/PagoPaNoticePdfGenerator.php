<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use App\Contracts\PdfGenerator;
use App\Enums\BarcodeType;
use App\Exceptions\BarcodeGenerationException;
use App\Services\Inventory\BarcodeService;
use Illuminate\Support\Facades\Storage;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Domain\Services\SanpCodes;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaInstallment;

/**
 * The standard pagoPA payment notice ("avviso di pagamento") as a PDF: creditor and debtor data, the notice number, the CBILL code, the QR code with the
 * official payload `PAGOPA|002|<notice>|<creditor fiscal code>|<amount in cents>`, the GS1-128 barcode of the codeline, a stub for every installment and
 * the payment instructions. The PDF is stored on the private disk and its path is kept on the debt position, so the same bytes are attached to the
 * invoice courtesy PDF (SDI), sent by e-mail or PEC and referenced by the App IO message.
 */
final class PagoPaNoticePdfGenerator
{
    public function __construct(private readonly PdfGenerator $pdf, private readonly BarcodeService $barcodes) {}

    /**
     * @throws HubException notice_render_failed
     */
    public function render(PagoPaDebtPosition $position): string
    {
        $position->loadMissing(['installments', 'config']);
        $config = $position->config;

        if ($config === null) {
            throw HubException::because('notice_render_failed');
        }

        try {
            $stubs = $position->installments->isEmpty()
                ? [$this->stub($position->notice_number, $position->amount_cents, $position->due_date->format('d/m/Y'), $config->creditor_fiscal_code, null)]
                : $position->installments->map(fn (PagoPaInstallment $installment): array => $this->stub($installment->notice_number, $installment->amount_cents, $installment->due_date->format('d/m/Y'), $config->creditor_fiscal_code, $installment->installment_number))->all();
        } catch (BarcodeGenerationException) {
            throw HubException::because('notice_render_failed');
        }

        return $this->pdf->render('pagopa_hub::notice', [
            'position' => $position,
            'config' => $config,
            'amount' => number_format($position->amount_cents / 100, 2, ',', '.'),
            'dueDate' => $position->due_date->format('d/m/Y'),
            'notice' => SanpCodes::formatNotice($position->notice_number),
            'stubs' => $stubs,
            'isPlan' => $position->installments->isNotEmpty(),
        ]);
    }

    /**
     * Renders the notice and keeps it on the private disk (idempotent: the path is stable per debt position).
     *
     * @throws HubException notice_render_failed
     */
    public function store(PagoPaDebtPosition $position): string
    {
        $path = 'pagopa/notices/'.($position->tenant_id ?? 'global').'/'.$position->id.'.pdf';
        Storage::disk((string) config('pagopa_ebill.disk', 'local'))->put($path, $this->render($position));
        $position->forceFill(['notice_pdf_path' => $path])->save();

        return $path;
    }

    /**
     * The stored notice, rendered on demand when it was never stored.
     *
     * @throws HubException notice_render_failed
     */
    public function bytes(PagoPaDebtPosition $position): string
    {
        $disk = Storage::disk((string) config('pagopa_ebill.disk', 'local'));

        if ($position->notice_pdf_path !== null && $disk->exists($position->notice_pdf_path)) {
            return (string) $disk->get($position->notice_pdf_path);
        }

        return $this->render($position);
    }

    /**
     * @return array{notice: string, amount: string, due_date: string, number: int|null, qr: string, barcode: string, codeline: string}
     *
     * @throws BarcodeGenerationException
     */
    private function stub(string $notice, int $amountCents, string $dueDate, string $creditorFiscalCode, ?int $number): array
    {
        $codeline = SanpCodes::codeline($notice, $creditorFiscalCode, $amountCents);

        return [
            'notice' => SanpCodes::formatNotice($notice),
            'amount' => number_format($amountCents / 100, 2, ',', '.'),
            'due_date' => $dueDate,
            'number' => $number,
            'qr' => $this->barcodes->pngDataUri(BarcodeType::QrCode, SanpCodes::qrPayload($notice, $creditorFiscalCode, $amountCents)),
            'barcode' => $this->barcodes->pngDataUri(BarcodeType::Code128, $codeline, 1, 40),
            'codeline' => $codeline,
        ];
    }
}
