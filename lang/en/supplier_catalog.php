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
        'etim_mapping_saved' => 'The ETIM class mapping was saved.',
        'etim_mapping_deleted' => 'The ETIM class mapping was deleted.',
        'etim_mappings_applied' => 'The mappings were applied to the promoted products.',
        'origin_status_saved' => 'The origin data was saved.',
        'origin_status_deleted' => 'The origin data was deleted.',
        'origin_document_saved' => 'The proof of origin was saved.',
        'origin_document_deleted' => 'The proof of origin was deleted.',
        'origin_file_missing' => 'No scan is attached to this proof of origin.',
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
    'origin_document_types' => [
        'eur1' => 'EUR.1 certificate',
        'rex_declaration' => 'REX declaration',
        'approved_exporter' => 'Approved exporter authorisation',
    ],
    'notification' => [
        'origin_expiring' => [
            'subject' => 'Proof of origin expiring',
            'body' => 'The :type :number expires on :date (in :days days): after that the preferential duty no longer applies in the landed cost comparison.',
        ],
        'origin_expiry_day' => [
            'subject' => 'Proof of origin expires today',
            'body' => 'The :type :number expires today (:date).',
        ],
        'origin_expired' => [
            'subject' => 'Proof of origin expired',
            'body' => 'The :type :number expired on :date: the standard duty applies in the landed cost comparison until a new proof is recorded.',
        ],
    ],
];
