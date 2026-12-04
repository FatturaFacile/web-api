<?php

declare(strict_types=1);

/**
 * Meldungen der API für Sandbox- und Demo-Bereitstellung der Mandanten (Mod 105). Die Texte der Demo-Bildschirme sind Zeilen von demo_ui_contents, nicht dieser Datei.
 *
 * @return array<string, mixed>
 */
return [
    'errors' => [
        'title' => 'Sandbox-Anfrage abgelehnt',
        'production_tenant' => 'Diese Aktion ist auf einem Produktiv-Mandanten nicht erlaubt.',
        'not_a_sandbox' => 'Der aktive Mandant ist keine Sandbox- oder Demo-Umgebung.',
        'unknown_blueprint' => 'Das Demo-Profil ":code" existiert nicht.',
        'cannot_reset' => 'Die Sandbox kann jetzt nicht zurückgesetzt werden: Sie wird noch vorbereitet, ist abgelaufen oder wurde gelöscht.',
        'not_ready' => 'Die Umgebung ist noch nicht bereit.',
        'invalid_access_token' => 'Das Zugriffstoken dieser Demo-Umgebung fehlt oder ist falsch.',
        'unknown_persona' => 'Die Rolle ":persona" ist in dieser Umgebung nicht verfügbar.',
        'not_a_member' => 'Sie sind kein Mitglied dieser Sandbox.',
        'source_not_cloneable' => 'Dieser Mandant kann nicht geklont werden: Er existiert nicht oder ist selbst eine Sandbox.',
        'snapshot_missing' => 'Der Demo-Snapshot ":code" ist nicht verfügbar.',
    ],
    'messages' => [
        'launched' => 'Die Demo-Umgebung wird vorbereitet.',
        'clone_opened' => 'Die Test-Sandbox wird vorbereitet.',
        'reset' => 'Die Sandbox wurde in den Ausgangszustand zurückversetzt.',
        'purged' => 'Die Sandbox wurde gelöscht.',
    ],
];
