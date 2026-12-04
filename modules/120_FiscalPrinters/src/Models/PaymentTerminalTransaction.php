<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Models;

use App\Models\PosSale;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;

/**
 * One payment sent to an EFT/POS terminal (ep2 / OPI / cloud) or a TWINT QR code, with the outcome the terminal reported. The PAN is kept masked.
 *
 * @property string|null $pos_order_id
 * @property string $fiscal_device_id
 * @property TerminalProvider $provider
 * @property string $amount
 * @property string $currency
 * @property TerminalTransactionStatus $status
 * @property string|null $terminal_reference_id
 * @property string|null $authorization_code
 * @property string|null $masked_pan
 * @property string|null $card_brand
 * @property string|null $qr_payload
 * @property string|null $raw_request
 * @property string|null $raw_response
 * @property CarbonInterface|null $completed_at
 */
final class PaymentTerminalTransaction extends BaseEnterpriseModel
{
    protected $table = 'payment_terminal_transactions';

    protected function casts(): array
    {
        return [
            'provider' => TerminalProvider::class,
            'status' => TerminalTransactionStatus::class,
            'amount' => 'decimal:2',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<FiscalPrinterDevice, $this>
     */
    public function device(): BelongsTo
    {
        return $this->belongsTo(FiscalPrinterDevice::class, 'fiscal_device_id');
    }

    /**
     * @return BelongsTo<PosSale, $this>
     */
    public function posOrder(): BelongsTo
    {
        return $this->belongsTo(PosSale::class, 'pos_order_id');
    }
}
