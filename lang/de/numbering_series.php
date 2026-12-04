<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Nummernkreise erfolgreich abgerufen.',
        'types_listed' => 'Dokumenttypen erfolgreich abgerufen.',
        'created' => 'Der Nummernkreis wurde eröffnet.',
        'updated' => 'Der Nummernkreis wurde aktualisiert.',
    ],
    'errors' => [
        'exists' => 'Für diesen Dokumenttyp und dieses Geschäftsjahr besteht bereits ein Nummernkreis.',
        'in_use' => 'Dieser Nummernkreis hat bereits Nummern vergeben: Präfix und nächste Nummer können nicht geändert werden, damit die Nummerierung fortlaufend und lückenlos bleibt.',
        'padding_shrinks' => 'Die Breite der Nummer kann wachsen, aber nicht kleiner werden.',
    ],
];
