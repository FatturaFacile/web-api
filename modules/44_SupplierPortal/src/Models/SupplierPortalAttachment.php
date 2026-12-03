<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A file a supplier sent through the portal (invoice PDF or XML, ASN delivery note), kept with its SHA-256 hash.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string $owner_type
 * @property string $owner_id
 * @property string $file_name
 * @property string $mime_type
 * @property int $size_bytes
 * @property string $disk
 * @property string $path
 * @property string $sha256
 */
final class SupplierPortalAttachment extends BaseEnterpriseModel
{
    public const string OwnerInvoice = 'invoice';

    public const string OwnerAsn = 'asn';

    protected $table = 'sp_attachments';

    protected function casts(): array
    {
        return ['size_bytes' => 'integer'];
    }
}
