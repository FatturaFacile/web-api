import json

path = r"C:/Users/david/source/repos/FatturaFacile.Api/FatturaFacile.Infrastructure/Persistence/Seeding/Data/core-translations.json"

keys = {
    "receivables.messages.retrieved": {
        "en": "Receivables data retrieved successfully",
        "it": "Dati dei crediti recuperati con successo",
        "de": "Forderungsdaten erfolgreich abgerufen",
        "fr": "Données des créances récupérées avec succès",
    },
    "receivables.messages.listed": {
        "en": "Receivables retrieved successfully",
        "it": "Crediti recuperati con successo",
        "de": "Forderungen erfolgreich abgerufen",
        "fr": "Créances récupérées avec succès",
    },
    "receivables.messages.created": {
        "en": "Receivable record created",
        "it": "Registrazione del credito creata",
        "de": "Forderungseintrag erstellt",
        "fr": "Enregistrement de créance créé",
    },
    "receivables.messages.updated": {
        "en": "Receivable record updated",
        "it": "Registrazione del credito aggiornata",
        "de": "Forderungseintrag aktualisiert",
        "fr": "Enregistrement de créance mis à jour",
    },
    "receivables.messages.deleted": {
        "en": "Receivable record deleted",
        "it": "Registrazione del credito eliminata",
        "de": "Forderungseintrag gelöscht",
        "fr": "Enregistrement de créance supprimé",
    },
    "receivables.messages.allocated": {
        "en": "Allocations recorded",
        "it": "Allocazioni registrate",
        "de": "Zuordnungen erfasst",
        "fr": "Imputations enregistrées",
    },
    "receivables.messages.reversed": {
        "en": "Allocation reversed",
        "it": "Allocazione stornata",
        "de": "Zuordnung storniert",
        "fr": "Imputation annulée",
    },
    "receivables.messages.disputed": {
        "en": "Dispute updated",
        "it": "Contestazione aggiornata",
        "de": "Reklamation aktualisiert",
        "fr": "Litige mis à jour",
    },
    "receivables.messages.queued": {
        "en": "Statement queued for delivery",
        "it": "Estratto conto messo in coda per l'invio",
        "de": "Kontoauszug zum Versand eingereiht",
        "fr": "Relevé mis en file d'attente pour l'envoi",
    },
    "receivables.messages.provision_saved": {
        "en": "Provision rates saved",
        "it": "Aliquote del fondo salvate",
        "de": "Rückstellungssätze gespeichert",
        "fr": "Taux de provision enregistrés",
    },
    "receivables.messages.provision_posted": {
        "en": "Provision adjustment processed",
        "it": "Adeguamento del fondo elaborato",
        "de": "Rückstellungsanpassung verarbeitet",
        "fr": "Ajustement de la provision traité",
    },
    "receivables.messages.override_granted": {
        "en": "Credit override granted",
        "it": "Deroga di credito concessa",
        "de": "Kreditausnahme gewährt",
        "fr": "Dérogation de crédit accordée",
    },
    "receivables.messages.override_revoked": {
        "en": "Credit override revoked",
        "it": "Deroga di credito revocata",
        "de": "Kreditausnahme widerrufen",
        "fr": "Dérogation de crédit révoquée",
    },
    "receivables.messages.limit_updated": {
        "en": "Credit limit updated",
        "it": "Fido aggiornato",
        "de": "Kreditlimit aktualisiert",
        "fr": "Limite de crédit mise à jour",
    },
    "receivables.messages.hold_released": {
        "en": "Hold released successfully",
        "it": "Blocco rilasciato con successo",
        "de": "Sperre erfolgreich aufgehoben",
        "fr": "Blocage levé avec succès",
    },
    "receivables.messages.credit_checked": {
        "en": "Credit check completed",
        "it": "Verifica del credito completata",
        "de": "Kreditprüfung abgeschlossen",
        "fr": "Vérification du crédit terminée",
    },
}

locale_language = {"it-CH": "it", "de-CH": "de", "fr-CH": "fr", "en": "en", "it-IT": "it"}

data = json.loads(open(path, encoding="utf-8").read())
for locale, language in locale_language.items():
    block = data[locale]
    for key, texts in keys.items():
        block[key] = texts[language]

with open(path, "w", encoding="utf-8", newline="\n") as handle:
    handle.write(json.dumps(data, indent=2, ensure_ascii=False) + "\n")
print("ok")
