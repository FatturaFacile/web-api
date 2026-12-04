<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * An invoice a supplier sent through the portal: links the received invoice to the order or shipment it belongs to.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $passive_invoice_id
 * @property string|null $purchase_order_id
 * @property string|null $asn_id
 * @property string $format
 * @property string|null $notes
 */
final class SupplierInvoiceSubmission extends BaseEnterpriseModel
{
    protected $table = 'sp_invoice_submissions';
}
