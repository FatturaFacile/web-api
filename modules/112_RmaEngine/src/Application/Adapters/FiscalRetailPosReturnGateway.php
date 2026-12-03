<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use App\Models\PosSale;
use App\Models\PosSession;
use App\Models\PosTerminal;
use App\Models\RtFiscalReceipt;
use Modules\FiscalRetail\Actions\IssueCommercialDocument;
use Modules\FiscalRetail\Models\CommercialDocument;
use Modules\RmaEngine\Application\Contracts\PosReturnGateway;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Documento Commerciale di Reso of a POS sale: the return document of the fiscal retail module that references the original sale document, with
 * the identifiers of the original RT receipt (z-report, fiscal document number, RT serial number) kept on the result for the workbench.
 */
final readonly class FiscalRetailPosReturnGateway implements PosReturnGateway
{
    public function __construct(private IssueCommercialDocument $documents) {}

    public function issue(RmaAuthorization $rma, array $lines): GatewayResult
    {
        $sale = PosSale::query()->find($rma->original_pos_order_id);

        if ($sale === null) {
            throw RmaError::on('original_pos_order_id', 'settle.pos_sale_required');
        }

        $document = CommercialDocument::query()->with('lines')->where('pos_sale_id', $sale->id)->where('document_type', 'sale')->first();

        if ($document === null) {
            throw RmaError::on('original_pos_order_id', 'settle.pos_document_missing', ['receipt' => (string) $sale->receipt_number]);
        }

        $items = $sale->items()->get()->keyBy('id');
        $consumed = [];
        $returned = [];

        foreach ($lines as $line) {
            $item = $items->get($line['pos_line_id']);
            $match = $item === null ? null : $document->lines->first(static fn ($candidate): bool => ! isset($consumed[$candidate->id])
                && (string) $candidate->description === (string) $item->description
                && bccomp((string) $candidate->unit_price, (string) $item->unit_price, 4) === 0);

            if ($match === null) {
                throw RmaError::on('lines', 'settle.pos_line_unmatched');
            }

            $consumed[$match->id] = true;
            $returned[] = ['line_id' => (string) $match->id, 'quantity' => $line['quantity']];
        }

        $return = $this->documents->return($document, $returned);
        $receipt = RtFiscalReceipt::query()->where('pos_sale_id', $sale->id)->first();
        $session = PosSession::query()->find($sale->pos_session_id);
        $terminal = $session === null ? null : PosTerminal::query()->find($session->pos_terminal_id);

        return new GatewayResult((string) $return->id, (string) $return->document_number, (string) $return->total_gross, [
            'original_receipt_number' => (string) $sale->receipt_number,
            'original_document_number' => (string) $document->document_number,
            'z_report_number' => $receipt?->z_report_number,
            'fiscal_document_number' => $receipt?->fiscal_document_number,
            'rt_serial_number' => $terminal?->rt_serial_number,
        ]);
    }
}
