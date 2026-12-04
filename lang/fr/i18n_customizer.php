<?php

declare(strict_types=1);

return [
    'messages' => [
        'bundle' => 'Bundle de traductions chargé.',
        'entries' => 'Entrées du dictionnaire chargées.',
        'saved' => 'Traductions enregistrées.',
        'reset' => 'Traductions rétablies à la valeur du système.',
        'import_preview' => 'Aperçu de l’importation : rien n’a été enregistré.',
        'import_committed' => 'Traductions importées.',
        'presets' => 'Préréglages terminologiques chargés.',
        'preset_preview' => 'Aperçu du préréglage chargé.',
        'preset_applied' => 'Préréglage terminologique appliqué.',
        'preset_rolled_back' => 'Préréglage terminologique annulé.',
    ],
    'validation' => [
        'reset_scope' => 'Choisissez les clés, un périmètre de module ou toutes les personnalisations à rétablir.',
    ],
    'errors' => [
        'unknown_locale_title' => 'Langue inconnue',
        'unknown_locale' => 'La langue :locale n’est pas prise en charge. Utilisez it-CH, it-IT, de-CH, fr-CH ou en-US.',
        'metadata_forbidden_title' => 'Métadonnées indisponibles',
        'metadata_forbidden' => 'Seuls les administrateurs de l’entreprise peuvent lire les métadonnées des traductions.',
        'invalid_override_title' => 'Traduction non valide',
        'unsupported_locale' => 'La langue :locale ne peut pas être personnalisée.',
        'import_invalid_title' => 'Fichier d’importation non valide',
        'import_unreadable' => 'Le fichier téléversé n’a pas pu être lu.',
        'import_invalid' => 'Le fichier ne peut pas être importé (:reason).',
        'fiscal_protected_title' => 'Texte légal',
        'fiscal_protected' => 'Un texte légal des documents officiels ne peut pas être personnalisé.',
        'fiscal_acknowledgement_required' => 'Le texte :key est un libellé fiscal : confirmez l’avertissement fiscal pour le personnaliser.',
        'rejected_title' => 'Traductions refusées',
        'rejected' => ':count traduction(s) ont été refusées et rien n’a été enregistré.',
        'preset_not_found_title' => 'Préréglage introuvable',
    ],
];
