<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'import_queued' => 'The price list was uploaded and the import is running in the background.',
        'import_deleted' => 'The import and its uploaded file were deleted.',
        'rule_saved' => 'The discount rule was saved and the supplier articles are being priced again.',
        'rule_deleted' => 'The discount rule was deleted and the supplier articles are being priced again.',
        'item_promoted' => 'The article was promoted to a new product.',
        'item_linked' => 'The article was linked to an existing product.',
        'comparison_ready' => 'The price comparison is ready.',
        'purchase_orders_created' => 'The draft purchase orders were created.',
        'margins_recalculated' => 'The sale prices were recalculated.',
    ],
    'errors' => [
        'file_unreadable' => 'The uploaded price list cannot be read.',
        'supplier_not_found' => 'The supplier does not exist in the active company.',
        'import_in_progress' => 'The import is still running and cannot be deleted.',
        'format_not_resolved' => 'The format of the price list could not be determined.',
        'invalid_xml' => 'The XML price list is malformed: :detail',
        'missing_sku_column' => 'The price list has no column for the supplier article number.',
        'missing_price_column' => 'The price list has no price column.',
        'item_not_found' => 'A catalogue article does not exist in the active company.',
        'source_not_found' => 'The source document of the material lines was not found.',
        'no_material_lines' => 'Add at least one material line or choose a source document.',
        'exchange_rate_missing' => 'There is no exchange rate for the currency :currency.',
    ],
];
