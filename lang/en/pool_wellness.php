<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'List retrieved successfully.',
        'loaded' => 'Data retrieved successfully.',
        'installation_saved' => 'The installation was saved.',
        'installation_deleted' => 'The installation was deleted.',
        'asset_saved' => 'The technical room asset was saved.',
        'asset_deleted' => 'The technical room asset was removed.',
        'contract_saved' => 'The seasonal contract was saved.',
        'rule_saved' => 'The dosing rule was saved.',
        'evaluated' => 'The water sample was evaluated.',
        'log_saved' => 'The water sample was logged.',
        'payload_ingested' => 'The photometer payload was imported as a water log.',
        'campaign_previewed' => 'The campaign preview was calculated.',
        'campaign_created' => 'The campaign visits were scheduled.',
        'visit_updated' => 'The visit was updated.',
        'visit_completed' => 'The visit was completed, the van stock deducted and the billable lines staged.',
        'entry_saved' => 'The register entry was saved.',
    ],
    'errors' => [
        'installation_not_found' => 'Installation not found.',
        'asset_not_found' => 'Technical room asset not found.',
        'contract_not_found' => 'Seasonal contract not found.',
        'rule_not_found' => 'Dosing rule not found.',
        'visit_not_found' => 'Service visit not found.',
        'global_rule_read_only' => 'The global dosing rules cannot be changed: add a company rule with a lower priority number.',
        'installation_has_open_visits' => 'The installation has planned visits: cancel them first.',
        'visit_not_open' => 'The visit is already completed or cancelled.',
        'van_warehouse_required' => 'Choose the van warehouse the chemicals are taken from.',
        'invalid_photo' => 'The photo must be a JPEG, PNG or WebP image within the size limit.',
        'volume_required' => 'The volume of the pool in cubic meters is required.',
        'unrecognized_payload' => 'No known parameter was found in the payload.',
        'invalid_window' => 'The campaign window is not valid: the end date must not precede the start date and the window is limited.',
    ],
];
