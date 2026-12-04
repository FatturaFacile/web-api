<?php

declare(strict_types=1);

return [
    'messages' => [
        'linking_created' => 'Der Sprachassistent wurde verknüpft.',
        'linking_updated' => 'Die Einstellungen des Sprachassistenten wurden gespeichert.',
        'linking_revoked' => 'Der Sprachassistent wurde getrennt.',
        'pin_saved' => 'Die Sprach-PIN wurde gespeichert.',
        'pin_reset' => 'Die Sprach-PIN wurde entfernt. Legen Sie eine neue PIN fest, um die geschützten Befehle zu nutzen.',
        'pairing_created' => 'Kopplungscode erstellt. Er ist zehn Minuten gültig.',
        'pairing_redeemed' => 'Das Gerät wurde gekoppelt.',
        'oauth_authorized' => 'Die Kontoverknüpfung wurde genehmigt.',
    ],
    'errors' => [
        'pin_format' => 'Die Sprach-PIN muss aus :min bis :max Ziffern bestehen.',
        'pin_mismatch' => 'Die beiden PINs stimmen nicht überein.',
        'pin_owner_only' => 'Nur der Inhaber der Verknüpfung kann die Sprach-PIN festlegen.',
        'unknown_intent' => 'Der Sprachbefehl ":intent" existiert nicht.',
        'not_your_linking' => 'Dieser Sprachassistent gehört einem anderen Benutzer.',
        'not_your_log' => 'Dieser Sprachbefehl gehört einem anderen Benutzer.',
        'oauth_client_title' => 'Kontoverknüpfung abgelehnt',
        'oauth_client' => 'Der Client oder die Weiterleitungs-URI ist nicht registriert, oder der Client verlangt PKCE.',
        'oauth_invalid_grant' => 'Der Autorisierungscode oder das Refresh-Token ist ungültig oder abgelaufen.',
        'pairing_title' => 'Kopplung abgelehnt',
        'pairing_invalid' => 'Der Kopplungscode ist ungültig oder abgelaufen.',
        'token_title' => 'Sprach-Token abgelehnt',
        'token_invalid' => 'Das Sprach-Zugriffstoken ist ungültig, abgelaufen oder widerrufen.',
        'stt_title' => 'Spracherkennung fehlgeschlagen',
        'stt_empty' => 'Im Audio wurde keine Sprache erkannt.',
        'stt_not_configured' => 'Es ist kein Anbieter für die Spracherkennung konfiguriert.',
        'stt_rejected' => 'Der Anbieter der Spracherkennung hat das Audio abgelehnt.',
        'stt_unreachable' => 'Der Anbieter der Spracherkennung ist nicht erreichbar.',
    ],
];
