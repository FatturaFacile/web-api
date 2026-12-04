<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ReceiptType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;

/**
 * Legal proof receipt of a certified message: a PEC receipt (daticert.xml + .p7s) or a receipt of a Swiss recognized platform (platform proof token).
 *
 * @property string $certified_message_id
 * @property ReceiptType $receipt_type
 * @property ProviderType $provider_type
 * @property CarbonInterface|null $issued_at
 * @property string|null $identifier
 * @property string|null $receipt_message_id
 * @property string|null $error_code
 * @property string|null $delivery_mode
 * @property string|null $issuer
 * @property string|null $proof_token
 * @property array<string, mixed>|null $daticert
 * @property string|null $raw_path
 * @property string|null $raw_sha256
 * @property SignatureStatus $signature_status
 * @property array<string, mixed>|null $signature_details
 */
final class CertifiedReceipt extends BaseEnterpriseModel
{
    protected $table = 'certified_receipts';

    protected function casts(): array
    {
        return [
            'receipt_type' => ReceiptType::class,
            'provider_type' => ProviderType::class,
            'signature_status' => SignatureStatus::class,
            'daticert' => 'array',
            'signature_details' => 'array',
            'issued_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<CertifiedMessage, $this> */
    public function message(): BelongsTo
    {
        return $this->belongsTo(CertifiedMessage::class, 'certified_message_id');
    }
}
