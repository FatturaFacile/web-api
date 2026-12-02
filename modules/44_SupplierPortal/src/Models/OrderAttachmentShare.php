<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use App\Models\Attachment;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A file attached to a purchase order (platform attachments) that the buyer shares with the supplier: a drawing, a
 * specification, a certificate. Only shared files are visible on the portal, never the other attachments of the order.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $attachment_id
 * @property string $purchase_order_id
 * @property string|null $purchase_order_line_id
 * @property string $kind
 * @property string|null $title
 * @property string|null $shared_by
 * @property Attachment|null $attachment
 */
final class OrderAttachmentShare extends BaseEnterpriseModel
{
    protected $table = 'sp_order_attachment_shares';

    /**
     * @return BelongsTo<Attachment, $this>
     */
    public function attachment(): BelongsTo
    {
        return $this->belongsTo(Attachment::class, 'attachment_id');
    }
}
