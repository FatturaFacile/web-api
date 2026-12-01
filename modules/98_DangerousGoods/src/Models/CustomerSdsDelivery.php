<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use LogicException;
use Modules\DangerousGoods\Domain\Enums\DeliveryStatus;
use Modules\DangerousGoods\Domain\Enums\DispatchChannel;
use Modules\DangerousGoods\Domain\Enums\SdsTrigger;

/**
 * Evidentiary ledger row (REACH art. 31, OPChim art. 53-55): which revision of which sheet went to which customer, when, in which language and with which
 * fingerprint. The evidentiary payload is immutable and a row is never deleted; only the delivery tracking (status, provider message, error, timestamps) moves.
 *
 * @property string $customer_id
 * @property string $product_id
 * @property string $sds_document_revision_id
 * @property SdsTrigger $trigger_type
 * @property string|null $source_document_type
 * @property string|null $source_document_id
 * @property string|null $recipient_email
 * @property string|null $recipient_pec
 * @property DispatchChannel $dispatch_channel
 * @property string $language_sent
 * @property string $sds_sha256_snapshot
 * @property DeliveryStatus $delivery_status
 * @property string|null $provider_message_id
 * @property string|null $error_message
 * @property CarbonInterface|null $sent_at
 * @property CarbonInterface|null $delivered_at
 */
final class CustomerSdsDelivery extends BaseEnterpriseModel
{
    /** The only columns that change after the row is written: the tracking of the dispatch. */
    public const array MUTABLE = ['delivery_status', 'provider_message_id', 'error_message', 'sent_at', 'delivered_at', 'updated_at'];

    protected $table = 'customer_sds_deliveries';

    protected static function booted(): void
    {
        self::updating(static function (self $delivery): void {
            $frozen = array_diff(array_keys($delivery->getDirty()), self::MUTABLE);

            if ($frozen !== []) {
                throw new LogicException('The evidentiary fields of an SDS delivery are immutable: '.implode(', ', $frozen).'.');
            }
        });

        self::deleting(static function (): void {
            throw new LogicException('An SDS delivery is part of the evidentiary ledger and is never deleted.');
        });
    }

    protected function casts(): array
    {
        return [
            'trigger_type' => SdsTrigger::class,
            'dispatch_channel' => DispatchChannel::class,
            'delivery_status' => DeliveryStatus::class,
            'sent_at' => 'datetime',
            'delivered_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<SdsDocumentRevision, $this> */
    public function revision(): BelongsTo
    {
        return $this->belongsTo(SdsDocumentRevision::class, 'sds_document_revision_id');
    }
}
