<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the external supplier self-service area of the frontend (`/supplier-area`) that are not covered by the
 * SUPPLIER_QUALIFICATION, SUPPLIER_ORDERS, VENDOR_RATING and SELF_BILLING dictionaries: the shell (title, navigation,
 * language selector), shared loading/empty/retry texts, the client-side validation messages, the generic error texts
 * by HTTP status and a few confirmations.
 * Each entry is [it, en, de, fr]. Placeholders use {{name}}.
 */
final class SupplierAreaFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'SUPPLIER_AREA.TITLE' => ['Portale fornitori', 'Supplier portal', 'Lieferantenportal', 'Portail fournisseurs'],
            'SUPPLIER_AREA.LANGUAGE' => ['Lingua', 'Language', 'Sprache', 'Langue'],

            'SUPPLIER_AREA.NAV.DOSSIER' => ['Dossier di conformità', 'Compliance dossier', 'Compliance-Dossier', 'Dossier de conformité'],
            'SUPPLIER_AREA.NAV.RATING' => ['Valutazione', 'Rating', 'Bewertung', 'Évaluation'],
            'SUPPLIER_AREA.NAV.AGREEMENTS' => ['Accordi di autofatturazione', 'Self-billing agreements', 'Gutschriftsvereinbarungen', 'Accords d\'autofacturation'],
            'SUPPLIER_AREA.NAV.DOCUMENTS' => ['Documenti autofatturati', 'Self-billed documents', 'Gutschriftsdokumente', 'Documents autofacturés'],
            'SUPPLIER_AREA.NAV.TEAM' => ['Utenti', 'Users', 'Benutzer', 'Utilisateurs'],
            'SUPPLIER_AREA.NAV.SECURITY' => ['Sicurezza', 'Security', 'Sicherheit', 'Sécurité'],

            'SUPPLIER_AREA.COMMON.LOADING' => ['Caricamento in corso...', 'Loading...', 'Wird geladen...', 'Chargement en cours...'],
            'SUPPLIER_AREA.COMMON.RETRY' => ['Riprova', 'Try again', 'Erneut versuchen', 'Réessayer'],
            'SUPPLIER_AREA.COMMON.EMPTY' => ['Nessun elemento da mostrare.', 'Nothing to show.', 'Keine Einträge vorhanden.', 'Aucun élément à afficher.'],
            'SUPPLIER_AREA.COMMON.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'SUPPLIER_AREA.COMMON.REMOVE' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],

            'SUPPLIER_AREA.LOGIN.VERIFYING' => ['Verifica del link di accesso in corso...', 'Checking your sign-in link...', 'Ihr Anmeldelink wird geprüft...', 'Vérification de votre lien de connexion...'],
            'SUPPLIER_AREA.LOGIN.INTRO' => [
                'Inserisci l\'indirizzo email con cui sei registrato: ti invieremo un codice e un link di accesso. Non serve nessuna password.',
                'Enter the email address you are registered with: we will send you a code and a sign-in link. No password is needed.',
                'Geben Sie die registrierte E-Mail-Adresse ein: Wir senden Ihnen einen Code und einen Anmeldelink. Ein Passwort ist nicht nötig.',
                'Saisissez l\'adresse e-mail avec laquelle vous êtes enregistré : nous vous enverrons un code et un lien de connexion. Aucun mot de passe n\'est nécessaire.',
            ],
            'SUPPLIER_AREA.LOGIN.CHANGE_EMAIL' => ['Usa un altro indirizzo', 'Use another address', 'Andere Adresse verwenden', 'Utiliser une autre adresse'],

            'SUPPLIER_AREA.DOSSIER.UPLOADED' => ['Documento caricato.', 'Document uploaded.', 'Dokument hochgeladen.', 'Document téléversé.'],
            'SUPPLIER_AREA.DOSSIER.NO_HISTORY' => ['Nessuna versione precedente.', 'No earlier versions.', 'Keine früheren Versionen.', 'Aucune version précédente.'],

            'SUPPLIER_AREA.TEAM.INVITED' => ['Invito inviato.', 'Invitation sent.', 'Einladung gesendet.', 'Invitation envoyée.'],

            'SUPPLIER_AREA.VALIDATION.REQUIRED' => ['Campo obbligatorio.', 'This field is required.', 'Pflichtfeld.', 'Champ obligatoire.'],
            'SUPPLIER_AREA.VALIDATION.EMAIL' => ['Inserisci un indirizzo email valido.', 'Enter a valid email address.', 'Geben Sie eine gültige E-Mail-Adresse ein.', 'Saisissez une adresse e-mail valide.'],
            'SUPPLIER_AREA.VALIDATION.CODE' => ['Il codice è di 6 cifre.', 'The code has 6 digits.', 'Der Code besteht aus 6 Ziffern.', 'Le code comporte 6 chiffres.'],
            'SUPPLIER_AREA.VALIDATION.FILE_TYPE' => ['Formato non ammesso: usa PDF, JPG o PNG.', 'File type not allowed: use PDF, JPG or PNG.', 'Dateityp nicht zulässig: PDF, JPG oder PNG verwenden.', 'Format non autorisé : utilisez PDF, JPG ou PNG.'],
            'SUPPLIER_AREA.VALIDATION.FILE_SIZE' => ['Il file supera i 10 MB.', 'The file is larger than 10 MB.', 'Die Datei ist grösser als 10 MB.', 'Le fichier dépasse 10 Mo.'],
            'SUPPLIER_AREA.VALIDATION.EXPIRY_BEFORE_ISSUE' => ['La scadenza non può precedere la data di emissione.', 'The expiry date cannot be before the issue date.', 'Das Ablaufdatum darf nicht vor dem Ausstellungsdatum liegen.', 'La date d\'expiration ne peut pas précéder la date d\'émission.'],
            'SUPPLIER_AREA.VALIDATION.WEIGHT' => ['Il peso ammette al massimo 3 decimali.', 'The weight allows at most 3 decimals.', 'Das Gewicht erlaubt höchstens 3 Dezimalstellen.', 'Le poids admet au maximum 3 décimales.'],
            'SUPPLIER_AREA.VALIDATION.UNIT_LINE' => ['Scegli una riga della spedizione per ogni riga dell\'unità logistica.', 'Pick a shipment line for every line of the logistic unit.', 'Wählen Sie für jede Zeile der Logistikeinheit eine Sendungszeile.', 'Choisissez une ligne d\'expédition pour chaque ligne de l\'unité logistique.'],
            'SUPPLIER_AREA.VALIDATION.QUANTITY_BELOW_RECEIVED' => ['La quantità non può essere inferiore a quella già ricevuta ({{received}}).', 'The quantity cannot be lower than the quantity already received ({{received}}).', 'Die Menge darf nicht unter der bereits erhaltenen Menge ({{received}}) liegen.', 'La quantité ne peut pas être inférieure à celle déjà reçue ({{received}}).'],

            'SUPPLIER_AREA.ERROR.NETWORK' => ['Impossibile raggiungere il server. Controlla la connessione e riprova.', 'The server cannot be reached. Check your connection and try again.', 'Der Server ist nicht erreichbar. Prüfen Sie die Verbindung und versuchen Sie es erneut.', 'Impossible de joindre le serveur. Vérifiez votre connexion et réessayez.'],
            'SUPPLIER_AREA.ERROR.FORBIDDEN' => ['Non hai i permessi per questa operazione.', 'You are not allowed to do this.', 'Dazu fehlt Ihnen die Berechtigung.', 'Vous n\'avez pas l\'autorisation d\'effectuer cette opération.'],
            'SUPPLIER_AREA.ERROR.NOT_FOUND' => ['Elemento non trovato.', 'Item not found.', 'Eintrag nicht gefunden.', 'Élément introuvable.'],
            'SUPPLIER_AREA.ERROR.RATE_LIMITED' => ['Troppe richieste. Attendi qualche istante e riprova.', 'Too many requests. Wait a moment and try again.', 'Zu viele Anfragen. Warten Sie einen Moment und versuchen Sie es erneut.', 'Trop de requêtes. Patientez un instant et réessayez.'],
            'SUPPLIER_AREA.ERROR.GENERIC' => ['Qualcosa è andato storto. Riprova tra poco.', 'Something went wrong. Please try again shortly.', 'Etwas ist schiefgelaufen. Bitte versuchen Sie es gleich noch einmal.', 'Une erreur s\'est produite. Réessayez dans un instant.'],
            'SUPPLIER_AREA.ERROR.DOWNLOAD_FAILED' => ['Download non riuscito.', 'The download failed.', 'Der Download ist fehlgeschlagen.', 'Le téléchargement a échoué.'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}
