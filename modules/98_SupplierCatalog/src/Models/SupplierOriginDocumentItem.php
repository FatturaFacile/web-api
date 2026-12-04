<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Link between a proof of origin and a catalogue article it covers.
 *
 * @property string $document_id
 * @property string $item_id
 */
final class SupplierOriginDocumentItem extends BaseEnterpriseModel
{
    protected $table = 'supplier_origin_document_items';
}
