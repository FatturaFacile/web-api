<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Numbering series retrieved successfully.',
        'types_listed' => 'Document types retrieved successfully.',
        'created' => 'The numbering series was opened.',
        'updated' => 'The numbering series was updated.',
    ],
    'errors' => [
        'exists' => 'A series already exists for this document type and fiscal year.',
        'in_use' => 'This series has already issued numbers: its prefix and next number cannot change, so the numbering stays progressive without gaps.',
        'padding_shrinks' => 'The width of the number can grow but not shrink.',
    ],
];
