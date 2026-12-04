<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the carrier connections: the settings screen of the carrier accounts (Swiss Post, DHL, UPS, FedEx, BRT, GLS, SDA, DPD Switzerland),
 * the connection test, the rate quote, and the label, rate and cancel actions of the outbound shipping screen (RES.* keys not defined elsewhere).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Carrier names and technical acronyms (ZPL, PDF, PNG, API, URL) stay untranslated. The texts of the API (errors) come from the carrier drivers themselves.
 */
final class CarrierConnectionsFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::screen(),
            self::drivers(),
            self::values(),
            self::credentials(),
            self::sender(),
            self::rates(),
            self::resourceKeys(),
        );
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

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CARRIER_CONNECTIONS' => ['Connessioni vettori', 'Carrier connections', 'Frachtführer-Anbindungen', 'Connexions transporteurs'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screen(): array
    {
        return [
            'CARRIER_CONN.UI.hint' => ['Account dei vettori con cui spedisci: le credenziali sono cifrate e non vengono mai mostrate di nuovo.', 'The carrier accounts you ship with: the credentials are stored encrypted and never shown again.', 'Die Frachtführer-Konten, mit denen Sie versenden: Die Zugangsdaten werden verschlüsselt gespeichert und nie wieder angezeigt.', 'Les comptes des transporteurs avec lesquels vous expédiez : les identifiants sont chiffrés et ne sont jamais affichés à nouveau.'],
            'CARRIER_CONN.UI.new_carrier' => ['Nuovo vettore', 'New carrier', 'Neuer Frachtführer', 'Nouveau transporteur'],
            'CARRIER_CONN.UI.edit_carrier' => ['Modifica vettore', 'Edit carrier', 'Frachtführer bearbeiten', 'Modifier le transporteur'],
            'CARRIER_CONN.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'CARRIER_CONN.UI.no_carriers' => ['Nessun vettore configurato', 'No carrier configured', 'Kein Frachtführer eingerichtet', 'Aucun transporteur configuré'],
            'CARRIER_CONN.UI.code' => ['Codice', 'Code', 'Code', 'Code'],
            'CARRIER_CONN.UI.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'CARRIER_CONN.UI.driver' => ['Vettore', 'Carrier', 'Frachtführer', 'Transporteur'],
            'CARRIER_CONN.UI.contract_number' => ['Numero cliente / account', 'Customer / account number', 'Kunden- / Kontonummer', 'Numéro client / compte'],
            'CARRIER_CONN.UI.invoicing_number' => ['Numero di fatturazione', 'Invoicing number', 'Rechnungsnummer', 'Numéro de facturation'],
            'CARRIER_CONN.UI.capabilities' => ['Funzioni', 'Capabilities', 'Funktionen', 'Fonctions'],
            'CARRIER_CONN.UI.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'CARRIER_CONN.UI.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'CARRIER_CONN.UI.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'CARRIER_CONN.UI.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'CARRIER_CONN.UI.cap_rates' => ['Tariffe', 'Rates', 'Tarife', 'Tarifs'],
            'CARRIER_CONN.UI.cap_cancel' => ['Annullo presso il vettore', 'Cancel with carrier', 'Stornierung beim Frachtführer', 'Annulation chez le transporteur'],
            'CARRIER_CONN.UI.test_connection' => ['Prova connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'CARRIER_CONN.UI.quote_rates' => ['Calcola tariffe', 'Quote rates', 'Tarife berechnen', 'Calculer les tarifs'],
            'CARRIER_CONN.UI.tracking_url_template' => ['Modello URL di tracking ({tracking_number})', 'Tracking URL template ({tracking_number})', 'Tracking-URL-Vorlage ({tracking_number})', 'Modèle d\'URL de suivi ({tracking_number})'],
            'CARRIER_CONN.UI.credentials' => ['Credenziali di accesso', 'Access credentials', 'Zugangsdaten', 'Identifiants d\'accès'],
            'CARRIER_CONN.UI.credentials_hint' => ['Lascia vuoto un campo per mantenere il valore già salvato.', 'Leave a field empty to keep the value already stored.', 'Lassen Sie ein Feld leer, um den gespeicherten Wert beizubehalten.', 'Laissez un champ vide pour conserver la valeur déjà enregistrée.'],
            'CARRIER_CONN.UI.sender' => ['Indirizzo del mittente', 'Sender address', 'Absenderadresse', 'Adresse de l\'expéditeur'],
            'CARRIER_CONN.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'CARRIER_CONN.UI.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'CARRIER_CONN.UI.saved' => ['Vettore salvato', 'Carrier saved', 'Frachtführer gespeichert', 'Transporteur enregistré'],
            'CARRIER_CONN.UI.save_error' => ['Salvataggio non riuscito', 'The carrier could not be saved', 'Speichern fehlgeschlagen', 'L\'enregistrement a échoué'],
            'CARRIER_CONN.UI.test_ok' => ['Connessione riuscita: il vettore ha accettato le credenziali', 'Connection successful: the carrier accepted the credentials', 'Verbindung erfolgreich: Der Frachtführer hat die Zugangsdaten akzeptiert', 'Connexion réussie : le transporteur a accepté les identifiants'],
            'CARRIER_CONN.UI.test_failed' => ['Connessione non riuscita', 'Connection failed', 'Verbindung fehlgeschlagen', 'La connexion a échoué'],
            'CARRIER_CONN.UI.load_error' => ['Impossibile caricare i vettori', 'The carriers could not be loaded', 'Die Frachtführer konnten nicht geladen werden', 'Impossible de charger les transporteurs'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drivers(): array
    {
        return [
            'CARRIER_CONN.DRIVER.local' => ['Trasporto proprio', 'Own transport', 'Eigener Transport', 'Transport propre'],
            'CARRIER_CONN.DRIVER.dpd_ch' => ['DPD Svizzera', 'DPD Switzerland', 'DPD Schweiz', 'DPD Suisse'],
            'CARRIER_CONN.DRIVER.swiss_post' => ['La Posta Svizzera', 'Swiss Post', 'Die Schweizerische Post', 'La Poste Suisse'],
            'CARRIER_CONN.DRIVER.dhl' => ['DHL Express', 'DHL Express', 'DHL Express', 'DHL Express'],
            'CARRIER_CONN.DRIVER.ups' => ['UPS', 'UPS', 'UPS', 'UPS'],
            'CARRIER_CONN.DRIVER.fedex' => ['FedEx', 'FedEx', 'FedEx', 'FedEx'],
            'CARRIER_CONN.DRIVER.brt' => ['BRT', 'BRT', 'BRT', 'BRT'],
            'CARRIER_CONN.DRIVER.gls' => ['GLS', 'GLS', 'GLS', 'GLS'],
            'CARRIER_CONN.DRIVER.sda' => ['SDA', 'SDA', 'SDA', 'SDA'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'CARRIER_CONN.VALUE.pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'CARRIER_CONN.VALUE.zpl' => ['ZPL', 'ZPL', 'ZPL', 'ZPL'],
            'CARRIER_CONN.VALUE.png' => ['PNG', 'PNG', 'PNG', 'PNG'],
            'CARRIER_CONN.VALUE.html' => ['HTML', 'HTML', 'HTML', 'HTML'],
            'CARRIER_CONN.VALUE.DE' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'CARRIER_CONN.VALUE.FR' => ['Francese', 'French', 'Französisch', 'Français'],
            'CARRIER_CONN.VALUE.IT' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'CARRIER_CONN.VALUE.EN' => ['Inglese', 'English', 'Englisch', 'Anglais'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function credentials(): array
    {
        return [
            'CARRIER_CONN.FIELD.api_key' => ['Chiave API', 'API key', 'API-Schlüssel', 'Clé API'],
            'CARRIER_CONN.FIELD.api_secret' => ['Segreto API', 'API secret', 'API-Geheimnis', 'Secret API'],
            'CARRIER_CONN.FIELD.client_id' => ['Client ID', 'Client ID', 'Client-ID', 'Client ID'],
            'CARRIER_CONN.FIELD.client_secret' => ['Client secret', 'Client secret', 'Client-Geheimnis', 'Client secret'],
            'CARRIER_CONN.FIELD.username' => ['Nome utente', 'Username', 'Benutzername', 'Nom d\'utilisateur'],
            'CARRIER_CONN.FIELD.password' => ['Password', 'Password', 'Passwort', 'Mot de passe'],
            'CARRIER_CONN.FIELD.user_id' => ['ID utente', 'User ID', 'Benutzer-ID', 'ID utilisateur'],
            'CARRIER_CONN.FIELD.departure_depot' => ['Filiale di partenza', 'Departure depot', 'Abgangsdepot', 'Dépôt de départ'],
            'CARRIER_CONN.FIELD.domicile_post_office' => ['Ufficio postale di domicilio', 'Domicile post office', 'Domizilpostamt', 'Office de poste de domicile'],
            'CARRIER_CONN.FIELD.language' => ['Lingua dell\'etichetta', 'Label language', 'Sprache des Etiketts', 'Langue de l\'étiquette'],
            'CARRIER_CONN.FIELD.base_url' => ['URL del servizio (solo https, ad esempio ambiente di test)', 'Service URL (https only, for example the test environment)', 'Dienst-URL (nur https, zum Beispiel Testumgebung)', 'URL du service (https uniquement, par exemple l\'environnement de test)'],
            'CARRIER_CONN.FIELD.service_code' => ['Codice servizio predefinito', 'Default service code', 'Standard-Servicecode', 'Code de service par défaut'],
            'CARRIER_CONN.FIELD.label_format' => ['Formato etichetta predefinito', 'Default label format', 'Standard-Etikettenformat', 'Format d\'étiquette par défaut'],
            'CARRIER_CONN.FIELD.content_description' => ['Descrizione del contenuto', 'Content description', 'Inhaltsbeschreibung', 'Description du contenu'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sender(): array
    {
        return [
            'CARRIER_CONN.SENDER.name' => ['Ragione sociale', 'Company name', 'Firma', 'Raison sociale'],
            'CARRIER_CONN.SENDER.street' => ['Via e numero', 'Street and number', 'Strasse und Nummer', 'Rue et numéro'],
            'CARRIER_CONN.SENDER.zip_code' => ['CAP', 'Postal code', 'Postleitzahl', 'Code postal'],
            'CARRIER_CONN.SENDER.city' => ['Località', 'City', 'Ort', 'Localité'],
            'CARRIER_CONN.SENDER.country_code' => ['Paese (codice ISO a 2 lettere)', 'Country (2-letter ISO code)', 'Land (ISO-Code, 2 Buchstaben)', 'Pays (code ISO à 2 lettres)'],
            'CARRIER_CONN.SENDER.phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'CARRIER_CONN.SENDER.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rates(): array
    {
        return [
            'CARRIER_CONN.RATE.name' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'CARRIER_CONN.RATE.address' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'CARRIER_CONN.RATE.postal_code' => ['CAP', 'Postal code', 'Postleitzahl', 'Code postal'],
            'CARRIER_CONN.RATE.city' => ['Località', 'City', 'Ort', 'Localité'],
            'CARRIER_CONN.RATE.country' => ['Paese (codice ISO a 2 lettere)', 'Country (2-letter ISO code)', 'Land (ISO-Code, 2 Buchstaben)', 'Pays (code ISO à 2 lettres)'],
            'CARRIER_CONN.RATE.packages_count' => ['Numero di colli', 'Number of packages', 'Anzahl Packstücke', 'Nombre de colis'],
            'CARRIER_CONN.RATE.gross_weight_kg' => ['Peso lordo (kg)', 'Gross weight (kg)', 'Bruttogewicht (kg)', 'Poids brut (kg)'],
            'CARRIER_CONN.RATE.service' => ['Servizio', 'Service', 'Service', 'Service'],
            'CARRIER_CONN.RATE.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'CARRIER_CONN.RATE.transit_days' => ['Giorni di transito', 'Transit days', 'Transittage', 'Jours de transit'],
            'CARRIER_CONN.RATE.none' => ['Il vettore non offre servizi per questa spedizione', 'The carrier offers no service for this shipment', 'Der Frachtführer bietet für diese Sendung keinen Service an', 'Le transporteur n\'offre aucun service pour cet envoi'],
            'CARRIER_CONN.RATE.error' => ['Impossibile calcolare le tariffe', 'The rates could not be quoted', 'Die Tarife konnten nicht berechnet werden', 'Les tarifs n\'ont pas pu être calculés'],
        ];
    }

    /**
     * Labels the declarative outbound shipping screen reads (RES.F field labels, RES.A actions, RES.V enumeration values).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function resourceKeys(): array
    {
        return [
            'RES.F.label_format' => ['Formato etichetta', 'Label format', 'Etikettenformat', 'Format d\'étiquette'],
            'RES.F.service_code' => ['Codice servizio del vettore', 'Carrier service code', 'Servicecode des Frachtführers', 'Code de service du transporteur'],
            'RES.A.quote_rates' => ['Calcola tariffe vettore', 'Quote carrier rates', 'Frachtführer-Tarife berechnen', 'Calculer les tarifs du transporteur'],
            'RES.A.cancel_shipment' => ['Annulla spedizione', 'Cancel shipment', 'Sendung stornieren', 'Annuler l\'expédition'],
            'RES.V.pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'RES.V.zpl' => ['ZPL (stampante termica)', 'ZPL (thermal printer)', 'ZPL (Thermodrucker)', 'ZPL (imprimante thermique)'],
            'RES.V.swiss_post' => ['La Posta Svizzera', 'Swiss Post', 'Die Schweizerische Post', 'La Poste Suisse'],
            'RES.V.dhl' => ['DHL Express', 'DHL Express', 'DHL Express', 'DHL Express'],
            'RES.V.ups' => ['UPS', 'UPS', 'UPS', 'UPS'],
            'RES.V.fedex' => ['FedEx', 'FedEx', 'FedEx', 'FedEx'],
            'RES.V.brt' => ['BRT', 'BRT', 'BRT', 'BRT'],
            'RES.V.gls' => ['GLS', 'GLS', 'GLS', 'GLS'],
            'RES.V.sda' => ['SDA', 'SDA', 'SDA', 'SDA'],
        ];
    }
}
